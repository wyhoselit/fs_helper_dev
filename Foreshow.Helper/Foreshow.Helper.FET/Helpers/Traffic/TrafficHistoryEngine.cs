using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Foreshow.Helper.FET.Model;
using Foreshow.Helper.Model;
using Foreshow.Helper.Windows;
using log4net;

namespace Foreshow.Helper.FET.Helpers
{
    public class TrafficHistoryEngine
    {
        public delegate void Func();

        #region HistoryData

        public async Task<OperationStatus> SaveTrafficHistoryTask(TrafficNodes nodeData, string file, bool async = true)
        {
            //Todo: Not True Async???
            return await Task.Run(()=>
                SaveTrafficHistory(nodeData, file)
                ) ;
        }

        public OperationStatus SaveTrafficHistory(TrafficNodes nodeData, string file)
        {
            Logger.Debug("SaveTrafficHistory: save to File {0}".FormatString(file));
            //Func saveTraffic = () =>
            //{
            OperationStatus opStatus = new OperationStatus{Status = true};
                if (!nodeData.Any())
                {
                    Logger.Warn("SaveTrafficHistory: no Data in this nodeData.{1}{0}\n{1}".FormatString(
                        nodeData.ToJson(),
                        " ========== ".Repeat(3) + "\n"
                        ));
                    return opStatus;
                }
                var engine = new TrafficEngine(_configuration);

                OperationStatus opSave = engine.SaveCacheHistoryFile(nodeData);
                if (opSave.Status)
                {
                    // move to backup.
                        var savedFile = _configuration.LogFileProcess(file, LogProcessState.Saved);
                        //new History, Clean Older Files.
                       _configuration.CleanHistory();
                    
                }
                else
                {
                    var reSavedIt = _configuration.LogFileProcess(file, LogProcessState.Add);

                    Logger.Error("SaveTrafficHistory: Error {0}\n {1}".FormatString(
                        opStatus.Message
                        ,opStatus.ExceptionMessage));
                }
            return opStatus;

            //};
            //if (async)
            //{
            //    AsyncCallback callbackFunction = ar =>
            //    {
            //        //Excuted when update  complete.
            //        Logger.Debug("SaveTrafficHistory: SaveTrafficHistory Async Complete.");
            //    };
            //    saveTraffic.BeginInvoke(callbackFunction, null);
            //}
            //else
            //{
            //    saveTraffic();
            //}
        }

        public TrafficNodeHistory GetCacheFile(string fileName)
        {
            var trafficNodeHistory = new TrafficNodeHistory();
            try
            {
                if (File.Exists(fileName))
                {
                    trafficNodeHistory = ObjectExtensions.ReadFromBinaryFile<TrafficNodeHistory>(fileName);
                    //fileName.ReadBinaryFile<TrafficNodeHistory>();
                    Logger.Info("GetCacheFile: {0} cache Info:\n {1} ".FormatString(
                        fileName,
                        trafficNodeHistory.Information
                        ));
                }
                else
                {
                    Logger.Warn("GetCacheFile: cache File: {0} not found".FormatString(fileName));
                }
            }
            catch (Exception exp)
            {
                Logger.Error("GetCacheFile: {0} Error.".FormatString(fileName), exp);
            }
            return trafficNodeHistory;
        }

        public TrafficNodes GetLastNodesData(string fileFolder)
        {
            var trafficNodes = new TrafficNodes();
            TrafficNodeHistory trafficNodesHistory = GetLastHistoryData(fileFolder);
            if (trafficNodesHistory.TrafficNodes.Any())
            {
                Logger.Debug("GetLastNodesData: Return Last CacheData.");
                trafficNodes = trafficNodesHistory.TrafficNodes;
            }
            else
            {
                Logger.Warn("GetLastNodesData: No Log file and cache file.");
            }
            return trafficNodes;
        }

        public TrafficNodeHistory GetLastHistoryData(string fileFolder)
        {
            IFileHelper fileHelper = new FileHelper();
            Logger.Debug("GetLastHistoryData: Calling getLastHistoryData.");

            try
            {
                IEnumerable<FileInfo> historyFiles = fileHelper.GetFilesInfo(fileFolder,".bin").ToList();
                if (!historyFiles.Any())
                {
                    Logger.Info("GetLastHistoryData: No Cache File in {0}.".FormatString(
                        fileFolder
                        ));
                    return new TrafficNodeHistory();
                }
                Logger.Debug("GetLastHistoryData: There are {0} cache Files in {1}".FormatString(
                    historyFiles.Count(),
                    fileFolder
                    ));
                IEnumerable<string> lastHistory = historyFiles
                    .OrderByDescending(o => o.CreationTime)
                    .Select(s => s.FullName);
                
                foreach (string lastFile in lastHistory)
                {
                    TrafficNodeHistory nodeHistroy = GetCacheFile(lastFile);

                    if (nodeHistroy.TrafficNodes.Count > 0)
                    {
                        //engine.SaveCacheTrafficNotes(nodeHistroy);
                        return nodeHistroy;
                    }
                }
            }
            catch (Exception exp)
            {
                Logger.Error("GetLastHistoryData: getLastHistoryData Error", exp);
                return new TrafficNodeHistory();
            }
            return new TrafficNodeHistory();
        }

        #endregion HistoryData

        #region InitialTrafficHistoryEngine

        public TrafficHistoryEngine()
            : this(new LogFileConfiguration
            {
                LogFolder = "Traffic",
                LogFormatType = LogFormatType.Traffic
            })
        {
        }

        public TrafficHistoryEngine(LogFileConfiguration configuration)
        {
            if (configuration.IsNull())
            {
                Logger.Error("TrafficHistoryEngine: configuration is null?");
                throw new ArgumentNullException("configuration");
            }
            _configuration = configuration;
        }

        public virtual LogFileConfiguration Configuration
        {
            get { return _configuration; }
        }

        #endregion InitialTrafficHistoryEngine

        private readonly ILog Logger = LogManager.GetLogger(typeof (TrafficHistoryEngine));
        private readonly LogFileConfiguration _configuration;
    }
}