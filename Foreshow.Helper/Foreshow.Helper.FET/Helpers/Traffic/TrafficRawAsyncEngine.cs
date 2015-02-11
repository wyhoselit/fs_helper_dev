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
using log4net.Repository.Hierarchy;

namespace Foreshow.Helper.FET.Helpers
{
    public class TrafficRawAsyncEngine
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(TrafficEngine));
        private readonly LogFileConfiguration _configuration;

        
        public async Task<TrafficNodes> UpdateTrafficLogsAsync()
        {
            //http://channel9.msdn.com/Events/TechEd/Europe/2013/DEV-B318#fbid=
            //http://www.infoq.com/articles/Async-API-Design
            //http://stackoverflow.com/questions/14870478/write-a-well-designed-async-non-async-api
            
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
                var trafficNodesHistory = historyEngine.GetLastHistoryData(_configuration.CacheFolder);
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

            foreach (var currentLog in currentLogs)
            {
                 tasksNodes.Add(ParseTrafficLogAsync(currentLog));
            }
            Logger.Debug("UpdateTrafficLogsAsync: Waiting for task complete.");
            //Wait all task done.
            await Task.WhenAll(tasksNodes);
            Logger.Debug("UpdateTrafficLogsAsync: All Task complete.");
            
            var trafficNodeList = tasksNodes.Select(task => task.Result).ToList();
            if (trafficNodeList.Any())
            {
                Logger.Debug("UpdateTrafficLogsAsync: There are #{0} Traffic Logs files.".FormatString(
                    trafficNodeList.Count
                    ));
            
                trafficNodes = trafficNodeList.ToGroupByNodeId();
                Logger.Info("UpdateTrafficLogsAsync: There are #{0} Traffic Nodes in Grouping.".FormatString(
                    trafficNodes.Count
                    ));

                var trafficEngine = new TrafficEngine(_configuration);
                Logger.Info("UpdateTrafficLogsAsync:Call SaveCacheFile");
                trafficEngine.SaveCacheFile(trafficNodes.ToTrafficNodeHistory());
            }
            thisTimer.Stop();

            return trafficNodes;
        }

        
        public async Task<TrafficNodes> ParseTrafficLogAsync(string logFile)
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
                else
                {
                    var lockFile = logFile.Add(".lock");
                    //Rename lockfile
                    var opLockStatus = fileHelper.MoveFile(logFile, lockFile, 10);
                    if (!opLockStatus.Status)
                    {
                        Logger.Warn("ParseTrafficLogAsync: Cannot Lock File as {0}".FormatString(
                            lockFile
                            ));
                        lockFile = logFile;
                    }
                    trafficNode = await GetLogRawDataAsync(lockFile);
                    if (trafficNode.Any())
                    {
                        Logger.Debug("ParseTrafficLogAsync: {0} File Info \n {1}".FormatString(
                            lockFile,
                            trafficNode.Information
                            ));
                        string successFileName = (opLockStatus.Status) ?
                            lockFile.GetFileName().Replace(".lock", ".success") :
                            lockFile.GetFileName().Add(".success")
                            ;

                        string successFile = Path.Combine(_configuration.LogFolder, successFileName);
                        
                        var moveStatus =  fileHelper.MoveFile(lockFile, successFile, 10);
                        if (!moveStatus.Status)
                        {
                            Logger.Warn("ParseTrafficLogAsync: Move Lock File {0} to Success File{1}  Error: {2}".FormatString(
                                   lockFile,
                                   successFile,
                                   moveStatus.Message

                               ));
                            successFile = lockFile;
                        }
                        var opStatus = await SaveTrafficHistoryAsync(trafficNode, successFile);
                        if (!opStatus.Status)
                        {
                            Logger.Warn("ParseTrafficLogAsync: Save Traffic History: {0}".FormatString(
                                opStatus.Message
                                ));
                        }
                    }
                }
            }
            catch (Exception exp)
            {
                Logger.Error("ParseTrafficLogAsync: Exception occur", exp);
            }
            

            return trafficNode;
        }

        private async Task<OperationStatus> SaveTrafficHistoryAsync(TrafficNodes trafficNode, string fileName)
        {
            OperationStatus opStatus = new OperationStatus{Status = true};
            var historyEngine = new TrafficHistoryEngine(_configuration);
            //Todo need to change Async?
            opStatus = historyEngine.SaveTrafficHistory(trafficNode, fileName);

            return opStatus;
        }

        private async Task<string> ReadFileAsync(string fileName)
        {
            UnicodeEncoding uniencoding = new UnicodeEncoding();
            byte[] result;

            using (FileStream sourceStream = File.Open(fileName, FileMode.Open, FileAccess.Read))
            {
                result = new byte[sourceStream.Length];
                await sourceStream.ReadAsync(result, 0, (int)sourceStream.Length);
            }
            return uniencoding.GetString(result);
        }

        private async Task<TrafficNodes> GetLogRawDataAsync(string fileName)
        {
            //https://msdn.microsoft.com/en-us/library/hh137813(v=vs.110).aspx
            Logger.Debug("GetLogRawDataAsync: {0}".FormatString(fileName));
            
            var trafficNodes = TrafficRawEngine.GetTrafficNodesById(fileName);
            return trafficNodes;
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
