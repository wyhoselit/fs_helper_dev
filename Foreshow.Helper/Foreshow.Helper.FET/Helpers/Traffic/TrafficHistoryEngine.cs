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

        public async Task SaveTrafficHistoryAsync(TrafficNodes nodeData, string file)
        {
            var save = await SaveTrafficHistoryTask(nodeData, file);
        }

        public async Task<OperationStatus> SaveTrafficHistoryTask(TrafficNodes nodeData, string file, bool async = true)
        {
            return SaveTrafficHistory(nodeData, file);
        }

        public OperationStatus SaveTrafficHistory(TrafficNodes nodeData, string file)
        {
            Logger.Debug("SaveTrafficHistory: save to File {0}".FormatString(file));
            //Func saveTraffic = () =>
            //{
            OperationStatus opStatus = new OperationStatus{Status = true};
                if (nodeData.Count == 0)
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
                    var fileHelper = new FileHelper();
                    try
                    {
                        // move to backup.
                        var backupFile = Path.Combine(_configuration.BackupFolder,
                            file.GetFileName().Replace(".success", ".saved"));
                        var mvStatus = fileHelper.MoveFile(file,backupFile);
                        if (!mvStatus.Status)
                        {
                            Logger.Warn("SaveTrafficHistory: Move {0} to {1} Error: {2}".FormatString(
                             file,
                             backupFile,
                             mvStatus.Message
                             ));

                            _configuration.AddOrUpdateCurrentFile(file, "", LogProcessState.Error,
                                "SaveTrafficHistory: Move {0} to {1} Error: {2}".FormatString(
                             file,
                             backupFile,
                             mvStatus.Message
                             ));
                        }
                        _configuration.AddOrUpdateCurrentFile(file, backupFile, LogProcessState.Backup);
                    
                        Logger.Info("SaveTrafficHistory: Move {0} to {1} ".FormatString(
                            file,
                            backupFile
                            ));
                        CleanTrafficHistory();
                    }
                    catch (Exception exp)
                    {
                        
                        var resaveFile = Path.Combine(_configuration.LogFolder,
                            file.GetFileName().Replace(".success", ""));
                        fileHelper.MoveFile(file,resaveFile);
                        Logger.Info("SaveTrafficHistory: move {0} to {1}".FormatString(
                            file,resaveFile
                            ));
                        Logger.Error("SaveTrafficHistory: Cannot move to backup File",exp);
                        return OperationStatus.CreateFromException("SaveTrafficHistory: Error in Save to backup.", exp);

                    }
                    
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

        public void CleanTrafficHistory()
        {
            //http://stackoverflow.com/questions/8964561/timespan-between-now-and-past-datetime
            IFileHelper fileHelper = new FileHelper();
            //get all history files if creation time is greater delete it.
            var historyFileName = new List<string> {".bin"};
            try
            {
                List<FileInfo> historyFiles =
                    fileHelper.GetFilesInfo(_configuration.HistoryFolder, historyFileName).ToList();

                long totalSize = historyFiles.Select(s => s.Length).Sum();
                Logger.Info("CleanTrafficHistory: There are {0} Files with Total {1} sizes in {2}".FormatString(
                    historyFiles.Count(),
                    totalSize.ToDisplayBandwidth("Bytes"),
                    _configuration.HistoryFolder
                    ));

                List<string> cleanLists = historyFiles
                    .Where(c => DateTime.Now.Subtract(c.CreationTime) > _configuration.HistorySavePeriod)
                    .Select(s => s.FullName)
                    .ToList();
                Logger.Debug("CleanTrafficHistory: There are {0} history files to delete.".FormatString(
                    cleanLists.Count
                    ));
                foreach (string cleanList in cleanLists)
                {
                    File.Delete(cleanList);
                    Logger.Info("CleanTrafficHistory: Older History Files: {0} deleted.".FormatString(
                        cleanList
                        ));
                }
            }
            catch (Exception exp)
            {
                Logger.Error("CleanTrafficHistory: Clean TrafficHistory Error", exp);
            }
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
                var engine = new TrafficEngine(_configuration);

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