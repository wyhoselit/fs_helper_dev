using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CsvHelper;
using Foreshow.Helper.FET.Model;
using Foreshow.Helper.Model;
using Foreshow.Helper.Windows;
using log4net;

namespace Foreshow.Helper.FET.Helpers
{
    public class TrafficRawAsyncEngine
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof (TrafficRawAsyncEngine));
        private readonly LogFileConfiguration _configuration;

        public async Task<TrafficNodes> UpdateTrafficLogsAsync()
        {
            //http://channel9.msdn.com/Events/TechEd/Europe/2013/DEV-B318#fbid=
            //http://www.infoq.com/articles/Async-API-Design
            //http://stackoverflow.com/questions/14870478/write-a-well-designed-async-non-async-api

            //TrafficNodes trafficNodes = await TrafficNodesFromRawSaveHistory();

            return await TrafficNodesFromRawSaveHistory();
        }

        public async Task<TrafficNodes> TrafficNodesFromRawSaveHistory()
        {
            Stopwatch thisTimer = Stopwatch.StartNew();

            var trafficNodes = new TrafficNodes();
            List<LogFileIndex> indexList = _configuration.GetIndexFileToUpdate();

            if (!indexList.Any()) // No New Log File
            {
                Logger.Debug("UpdateTrafficLogsAsync: No New log File in Folder [{0}] to update.".FormatString(
                    _configuration.LogFolder
                    ));
                //return current cache.
                var historyEngine = new TrafficHistoryEngine(_configuration);
                trafficNodes = historyEngine.GetLastNodesData(_configuration.CacheFolder);
                if (!trafficNodes.Any())
                {
                    trafficNodes = historyEngine.GetLastNodesData(_configuration.HistoryFolder);
                }
                thisTimer.Stop();
                Logger.Info("UpdateTrafficLogsAsync: span {0}".FormatString(
                    thisTimer.Elapsed.ToFriendlyDisplay()
                    ));
                return trafficNodes;
            }

            // Have Log Files in Log
            Logger.Info("UpdateTrafficLogsAsync: There are #{0} in {1}".FormatString(
                indexList.Count,
                _configuration.LogFolder
                ));
            var tasksNodes = new List<Task<TrafficNodes>>();

            foreach (string currentLog in indexList.Select(s => s.CurrentFileName))
            {
                tasksNodes.Add(ParseTrafficLogSaveHistoryAsync(currentLog));
            }

            Logger.Debug("UpdateTrafficLogsAsync: Waiting for task complete.");
            //Wait all task done.
            await Task.WhenAll(tasksNodes);
            Logger.Debug("UpdateTrafficLogsAsync: All Task complete.");

            List<TrafficNodes> trafficNodeList = tasksNodes.Select(task => task.Result).ToList();
            if (trafficNodeList.Any())
            {
                Logger.Debug("UpdateTrafficLogsAsync: There are #{0} Traffic Logs files.".FormatString(
                    trafficNodeList.Count
                    ));

                trafficNodes = trafficNodeList.ToGroupByNodeId();
                Logger.Info("UpdateTrafficLogsAsync: There are #{0} Traffic Nodes in Grouping.".FormatString(
                    trafficNodes.Count
                    ));

                SaveTrafficCache(trafficNodes);
            }
            thisTimer.Stop();
            Logger.Info("UpdateTrafficLogsAsync: Update span {0}".FormatString(
                thisTimer.Elapsed.GetReadableTimespan()
                ));


            return trafficNodes;
        }

        private OperationStatus SaveTrafficCache(TrafficNodes trafficNodes)
        {
            if (!trafficNodes.Any()) return new OperationStatus {Status = false, Message = "No TrafficNodes Data."};
            var trafficEngine = new TrafficEngine(_configuration);
            //Logger.Info("UpdateTrafficLogsAsync:Call SaveCacheFile");
            return trafficEngine.SaveCacheTrafficNotes(trafficNodes.ToTrafficNodeHistory());
        }


        public async Task<TrafficNodes> ParseTrafficLogSaveHistoryAsync(string logFile)
        {
            IFileHelper fileHelper = new FileHelper();
            var trafficNode = new TrafficNodes();

            try
            {
                if (!File.Exists(logFile))
                {
                    Logger.Warn("ParseTrafficLogAsync: Raw Log File: {0} not Exists. "
                        .FormatString(logFile));

                    return trafficNode;
                }
                string lockFile = _configuration.LogFileProcess(logFile, LogProcessState.Lock);

                // Call Get Raw Data to trafficNode.
                trafficNode = await GetLogRawDataAsync(lockFile);


                if (trafficNode.Any())
                {
                    Logger.Debug("ParseTrafficLogAsync: {0} File Info \n {1}".FormatString(
                        lockFile,
                        trafficNode.Information
                        ));

                    string successFile = _configuration.LogFileProcess(lockFile, LogProcessState.Success);


                    // Call save cache
                    OperationStatus opStatus = await SaveTrafficHistoryAsync(trafficNode, successFile);
                    if (!opStatus.Status)
                    {
                        Logger.Warn("ParseTrafficLogAsync: Save Traffic History: {0}".FormatString(
                            opStatus.Message
                            ));
                    }
                }
            }
            catch (Exception exp)
            {
                _configuration.AddOrUpdateCurrentFile(logFile,
                    "",
                    LogProcessState.Error,
                    "ParseTrafficLogAsync Exception: {0}".FormatString(
                        exp.Message));
                Logger.Error("ParseTrafficLogAsync: Exception occur", exp);
            }


            return trafficNode;
        }

        private async Task<OperationStatus> SaveTrafficHistoryAsync(TrafficNodes trafficNode, string fileName)
        {
            var opStatus = new OperationStatus {Status = true};
            var historyEngine = new TrafficHistoryEngine(_configuration);
            //Todo need to change Async?
            //opStatus = historyEngine.SaveTrafficHistory(trafficNode, fileName);
            opStatus = await historyEngine.SaveTrafficHistoryTask(trafficNode, fileName);

            return opStatus;
        }

        private async Task<string> ReadFileAsync(string fileName)
        {
            var uniencoding = new UnicodeEncoding();
            byte[] result;

            using (FileStream sourceStream = File.Open(fileName, FileMode.Open, FileAccess.Read))
            {
                result = new byte[sourceStream.Length];
                await sourceStream.ReadAsync(result, 0, (int) sourceStream.Length);
            }
            return uniencoding.GetString(result);
        }


        public async Task<TrafficNodes> GetLogRawDataAsync(string fileName)
        {
            //https://msdn.microsoft.com/en-us/library/hh137813(v=vs.110).aspx
            Logger.Debug("GetLogRawDataAsync: {0}".FormatString(fileName));

            //TrafficNodes trafficNodes =
            return await ParseLogRawDataAsync(fileName);
            //return trafficNodes;
        }


        public static async Task<TrafficNodes> ParseLogRawDataAsync(string fileName)
        {
            //TODO: Not True Async???
            return await Task.Run(() =>
            {
                var opStatus = new OperationStatus {Status = true};
                opStatus.Stopwatch.Start();
                Logger.Debug("ParseLogRawDataAsync: {0}".FormatString(fileName));

                var logRawDataList = new List<TrafficLogRawFormat>();

                try
                {
                    using (FileStream stream = File.OpenRead(fileName))
                    using (var reader = new CsvReader(new StreamReader(stream)))
                    {
                        reader.Configuration.RegisterClassMap<TrafficRawDataMap>();
                        IEnumerable<TrafficLogRawFormat> records = reader.GetRecords<TrafficLogRawFormat>().ToList();
                        logRawDataList.AddRange(records);
                    }
                }
                catch (Exception exp)
                {
                    Logger.Error("ParseLogRawDataAsync: Exception in Read {0} file.".FormatString(
                        fileName
                        ), exp);
                }
                opStatus.Stopwatch.Stop();
                Logger.Info("ParseLogRawDataAsync: {0} files have {1} rows. Span: {2}".FormatString(fileName,
                    logRawDataList.Count
                    , opStatus.Stopwatch.Elapsed.ToFriendlyDisplay()
                    )
                    );
                return logRawDataList.ToTrafficNodeById();
            }
                );
        }

        #region InitialTrafficRawAsyncEngine

        public TrafficRawAsyncEngine()
            : this(new LogFileConfiguration
            {
                LogFolder = "Traffic",
                LogFormatType = LogFormatType.Traffic
            })
        {
            //AutoMapperConfiguration.Configuration();
        }

        public TrafficRawAsyncEngine(LogFileConfiguration configuration)
        {
            if (configuration.IsNull())
            {
                Logger.Error("configuration is null?");
                throw new ArgumentNullException("configuration");
            }
            _configuration = configuration;
            //AutoMapperConfiguration.Configuration();
        }

        public virtual LogFileConfiguration Configuration
        {
            get { return _configuration; }
        }

        #endregion TrafficTrafficRawAsyncEngine
    }
}