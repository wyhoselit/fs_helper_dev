using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Mime;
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
        private static readonly ILog Logger = LogManager.GetLogger(typeof (TrafficEngine));
        private readonly LogFileConfiguration _configuration;
           
        public async Task<TrafficNodes> UpdateTrafficLogsAsync()
        {
            //http://channel9.msdn.com/Events/TechEd/Europe/2013/DEV-B318#fbid=
            //http://www.infoq.com/articles/Async-API-Design
            //http://stackoverflow.com/questions/14870478/write-a-well-designed-async-non-async-api

            TrafficNodes trafficNodes = await TrafficNodesFromRawSaveHistory();

            return trafficNodes;
        }

        private async Task<TrafficNodes> TrafficNodesFromRawSaveHistory()
        {
            Stopwatch thisTimer = Stopwatch.StartNew();

            var trafficNodes = new TrafficNodes();

            //_tasks.Add();
            IFileHelper fileHelper = new FileHelper();
            List<string> currentLogs = fileHelper.GetAllFiles(_configuration.LogFolder,
             _configuration.LogFileFilter);   
            if (!currentLogs.Any()) // No New Log File
            {
                Logger.Debug("UpdateTrafficLogsAsync: No New log File in Folder [{0}] to update.".FormatString(
                    _configuration.LogFolder
                    ));
                //return current cache.
                var historyEngine = new TrafficHistoryEngine(_configuration);
                TrafficNodeHistory trafficNodesHistory = historyEngine.GetLastHistoryData(_configuration.CacheFolder);
                if (trafficNodesHistory.TrafficNodes.Any())
                {
                    Logger.Debug("UpdateTrafficLogsAsync: Return Last CacheData.");
                    trafficNodes = trafficNodesHistory.TrafficNodes;
                }
                else
                {
                    Logger.Warn("UpdateTrafficLogsAsync: No Log file and cache file.");
                }
                thisTimer.Stop();
                return trafficNodes;
            }

            // Have Log Files in Log
            Logger.Info("UpdateTrafficLogsAsync: There are #{0} in {1}".FormatString(
                currentLogs.Count,
                _configuration.LogFolder
                ));
            var tasksNodes = new List<Task<TrafficNodes>>();

            foreach (string currentLog in currentLogs)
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
            }
            thisTimer.Stop();
            Logger.Info("UpdateTrafficLogsAsync: Update span {0}".FormatString(
                thisTimer.Elapsed.GetReadableTimespan()
                ));

            SaveTrafficCache(trafficNodes);

            return trafficNodes;
        }

        private OperationStatus SaveTrafficCache(TrafficNodes trafficNodes)
        {
            var trafficEngine = new TrafficEngine(_configuration);
            Logger.Info("UpdateTrafficLogsAsync:Call SaveCacheFile");
            return trafficEngine.SaveCacheFile(trafficNodes.ToTrafficNodeHistory());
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
                string lockFile = logFile.AddString(".lock");
                //Rename lockfile
                //var updateLogIndex = _configuration.GetIndexFile()
                //        .FirstOrDefault(s => s.FileName == logFile) 
                //        ;
                OperationStatus opLockStatus = fileHelper.MoveFile(logFile, lockFile, 10);

                if (!opLockStatus.Status)
                {
                    Logger.Warn("ParseTrafficLogAsync: Cannot Lock File as {0}".FormatString(
                        lockFile
                        ));
                    _configuration.AddOrUpdateCurrentFile(logFile, logFile, LogProcessState.Error,"Cannot Lock File.");
                
                    lockFile = logFile;
                }
                _configuration.AddOrUpdateCurrentFile(logFile, lockFile, LogProcessState.Lock);
                
                //updateLogIndex = updateLogIndex.IsNull() ? new LogFileIndex() : updateLogIndex;
                //updateLogIndex.CurrentFileName = lockFile;
                //updateLogIndex.State = LogProcessState.Lock;
                //updateLogIndex.HistoryList.Add(DateTime.Now,updateLogIndex.State);
                
                

                trafficNode = await GetLogRawDataAsync(lockFile);
                if (trafficNode.Any())
                {
                    Logger.Debug("ParseTrafficLogAsync: {0} File Info \n {1}".FormatString(
                        lockFile,
                        trafficNode.Information
                        ));
                    string successFileName = (opLockStatus.Status)
                        ? lockFile.GetFileName().Replace(".lock", ".success")
                        : lockFile.GetFileName().AddString(".success")
                        ;

                    string successFile = Path.Combine(_configuration.LogFolder, successFileName);

                    OperationStatus moveStatus = fileHelper.MoveFile(lockFile, successFile, 10);
                    if (!moveStatus.Status)
                    {
                        Logger.Warn("ParseTrafficLogAsync: Move Lock File {0} to Success File{1}  Error: {2}"
                            .FormatString(
                                lockFile,
                                successFile,
                                moveStatus.Message
                            ));
                        successFile = lockFile;
                    }
                    _configuration.AddOrUpdateCurrentFile(lockFile, successFile, LogProcessState.Success);
                    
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
                    "ParseTrafficLogAsync Execption: {0}".FormatString(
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
            opStatus = historyEngine.SaveTrafficHistory(trafficNode, fileName);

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
            var opStatus = new OperationStatus { Status = true };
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


        #region InitialTrafficRawAsyncEngine

        public TrafficRawAsyncEngine()
            : this(new LogFileConfiguration
            {
                LogFolder = "Traffic",
                LogFormatType = LogFormatType.Traffic
            })
        {
            
        }

        public TrafficRawAsyncEngine(LogFileConfiguration configuration)
        {
            if (configuration.IsNull())
            {
                Logger.Error("configuration is null?");
                throw new ArgumentNullException("configuration");
            }
            _configuration = configuration;
        }

        public virtual LogFileConfiguration Configuration
        {
            get { return _configuration; }
        }

        #endregion TrafficTrafficRawAsyncEngine
    }
}