#region

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Remoting;
using System.Threading.Tasks;
using Foreshow.Helper.FET.Model;
using Foreshow.Helper.Model;
using Foreshow.Helper.Status.Model;
using Foreshow.Helper.Status.Repository;
using Foreshow.Helper.Status.Repository.Helper;
using Foreshow.Helper.Windows;
using log4net;

#endregion

namespace Foreshow.Helper.FET.Helpers
{
    public class RawAsyncEngine
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof (RawAsyncEngine));
        private readonly LogFileConfiguration _configuration;

        #region InitialRawAsyncEngine

        public RawAsyncEngine()
            : this(new LogFileConfiguration
            {
                LogFolder = "Traffic"
            })
        {
        }

        public RawAsyncEngine(LogFileConfiguration configuration)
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

        #endregion RawAsyncEngine

        public LogHistory GetNodes<T>()
        {
            Logger.Debug("GetNodes: GetNodes From Cache.");
            var nodesData = GetLastHistoryData();
            if (nodesData.IsNull())
            {
                Logger.Debug("GetNodes: Nodes From Raw.");
                nodesData = GetRawData<T>();
            }
            return nodesData;
        }

        private LogHistory GetRawData<T>()
        {
            return UpdateAllRawHistory<T>();
//            UpdateAllRawHistory<T>();
            //Logger.Debug("GetRawData: Get From Raw Data");
            //var tasks = new List<Task<LogHistory>>
            //{
            //    UpdateAllRawHistoryAsync<T>()
            //};
            //Logger.Debug("GetRawData: Waiting UpdateAllRawHistory");
            //Task.WhenAll(tasks).Wait();
            //return tasks.First().Result;
        }


        private LogHistory GetLastHistoryData() //class can return null
        {
            //http://stackoverflow.com/questions/302096/how-can-i-return-null-from-a-generic-method-in-c
            var logHistory = GetLastHistory(_configuration.CacheFolder);
            if (logHistory.IsNotNull())
            {
                return logHistory;
            }
            logHistory = GetLastHistory(_configuration.HistoryFolder);
            if (logHistory.IsNotNull())
            {
                Logger.Warn("GetLastHistoryData: May be Read Cache Data Problem, save last history ");
                SaveCacheFile(logHistory.Data, _configuration.CacheFolder);
                return logHistory;
            }
            var message = "GetLastHistoryData: No Traffic History Data in Folder:\n [{0}].\n Please check Log Folder: [{0}]."
                .FormatString(
                    _configuration.HistoryFolder,
                    _configuration.LogFolderInformation()
                );
            Logger.Info(message);
            return null;
        }

        public List<LogHistory> GetAllLogHistory()
        {
            IFileHelper fileHelper = new FileHelper();
            var logHistoryList = new List<LogHistory>();
            try
            {
                //No file Folder return null
                if (!Directory.Exists(_configuration.HistoryFolder)) return logHistoryList;

                IEnumerable<FileInfo> historyFiles =
                    fileHelper.GetFilesInfo(_configuration.HistoryFolder, ".bin").ToList();
                if (!historyFiles.Any())
                {
                    Logger.Info("GetAllLogHistory: No Cache File in {0}.".FormatString(
                        _configuration.HistoryFolder
                        ));
                    return logHistoryList;
                }
                Logger.Debug("GetAllLogHistory: There are {0} cache Files in {1}".FormatString(
                    historyFiles.Count(),
                    _configuration.HistoryFolder
                    ));

                return historyFiles
                    .Select(s => s.FullName)
                    .Select(GetLogHistory)
                    .Where(nodeHistroy => nodeHistroy.Data.IsNotNull()).ToList();
            }
            catch (Exception exp)
            {
                Logger.Error("GetAllLogHistory: GetAllLogHistory Error", exp);
            }
            return null;
        }

        private LogHistory GetLastHistory(string fileFolder)
        {
            IFileHelper fileHelper = new FileHelper();
            try
            {
                //No file Folder return null
                if (fileFolder.IsEmpty()) return null;

                IEnumerable<FileInfo> historyFiles = fileHelper.GetFilesInfo(fileFolder, ".bin").ToList();
                if (!historyFiles.Any())
                {
                    Logger.Info("GetLastHistoryData: No Cache File in {0}.".FormatString(
                        fileFolder
                        ));
                    return null;
                }
                Logger.Debug("GetLastHistoryData: There are {0} cache Files in {1}".FormatString(
                    historyFiles.Count(),
                    fileFolder
                    ));
                var lastHistory = historyFiles
                    .OrderByDescending(o => o.CreationTime)
                    .Select(s => s.FullName);

                foreach (var nodeHistroy in lastHistory
                    .Select(GetLogHistory)
                    .Where(nodeHistroy => nodeHistroy.Data.IsNotNull()))
                {
                    return nodeHistroy;
                }
            }
            catch (Exception exp)
            {
                Logger.Error("GetLastHistoryData: getLastHistoryData Error", exp);
            }
            return null;
        }

        public LogHistory GetLogHistory(string fileName)
        {
            var logHistory = new LogHistory();
            if (!File.Exists(fileName)) return logHistory;
            try
            {
                logHistory = fileName.ReadBinaryFile<LogHistory>();
            }
            catch (Exception exp)
            {
                Logger.Error("GetLogHistory: {0} Error.".FormatString(fileName), exp);
            }
            return logHistory;
        }

        public void UnLockIndex()
        {
            //reset memory log
            _configuration.LogIndex = null;
            _configuration.CurrentLogs = null;

            try
            {
                if (File.Exists(_configuration.IndexFileLock))
                    File.Delete(_configuration.IndexFileLock);
                Logger.Debug("UnLockIndex: Clean Memory & delete IndexLock");
            }
            catch (Exception exp)
            {
                Logger.Error("UnLockIndex: IndexLock delete error", exp);
            }
        }

        public LogHistory UpdateAllRawHistory<T>()
        {
            var indexList = _configuration.GetIndexFileToUpdate();
            if (!indexList.Any())
            {
                UnLockIndex();
                return new LogHistory();
            }
            Logger.Info("UpdateAllRawHistory: There are #{0} in {1}".FormatString(
                indexList.Count,
                _configuration.LogFolder
                ));
            var logHistoryList = new List<LogHistory>();
//            http://stackoverflow.com/questions/12981490/task-waitall-hanging-with-multiple-awaitable-tasks-in-asp-net
            foreach (var logFileIndex in indexList)
            {
                logHistoryList.Add(ParseLogSaveHistory<T>(logFileIndex.CurrentFileName));
            }
//        http://stackoverflow.com/questions/12981490/task-waitall-hanging-with-multiple-awaitable-tasks-in-asp-net
            if (!logHistoryList.Any()) return new LogHistory();
            var logHistory = LogHistoryListToHistory<T>(logHistoryList);
            Logger.Debug("UpdateAllRawHistory: Log Folder:");
            Logger.Debug(_configuration.LogFolderInformation());
            UnLockIndex();
            return logHistory;
        }


        [Obsolete]
        //Todo: async have problem
        public async Task<LogHistory> UpdateAllRawHistoryAsync<T>()
        {
            var indexList = _configuration.GetIndexFileToUpdate();
            if (!indexList.Any()) return new LogHistory();
            Logger.Info("UpdateAllRawHistory: There are #{0} in {1}".FormatString(
                indexList.Count,
                _configuration.LogFolder
                ));
            var tasksNodes = new List<Task<LogHistory>>();
            foreach (var task in 
                indexList.Select(s => s.CurrentFileName)
                    .Select(ParseLogSaveHistoryAsync<T>))
                tasksNodes.Add(task);

            Logger.Debug("UpdateAllRawHistory: Waiting for task complete.");
            //Wait all task done.
            await Task.WhenAll(tasksNodes);
            var logHistoryList = tasksNodes.Select(task => task.Result).ToList();
            if (!logHistoryList.Any()) return new LogHistory();
            var logHistory = LogHistoryListToHistory<T>(logHistoryList);

            return logHistory;
        }

        private LogHistory LogHistoryListToHistory<T>(IEnumerable<LogHistory> logHistoryList)
        {
            var logHistory = new LogHistory();

            switch (typeof (T).Name)
            {
                case "TrafficNode":
                case "TrafficNodes":
                    var trafficNodes = new List<TrafficNode>();
//                    only get last file, dont combile it.

                    var lastData = (TrafficNodes)
                        logHistoryList
                            .OrderBy(o => o.TimeRange.End)
                            .Last()
                            .Data;

                    trafficNodes.AddRange(
                        lastData
                        );
                    logHistory = trafficNodes.ToGroupByNodeId().ToLogHistory();
                    break;
                case "LogStatusNode":
                case "LogStatusNodes":
                    var logStatusNodes = new List<LogStatusNode>();
                    foreach (var history in logHistoryList)
                    {
                        var nodes = (LogStatusNodes) history.Data;
                        logStatusNodes.AddRange(nodes);
                    }
                    logHistory = logStatusNodes.ToLogStatusNodes().ToLogHistory();
                    break;
                case "FetSocketTrap":
                case "FetSocketTraps":
                    var fetSocketTraps = new List<FetSocketTrap>();

                    foreach (var history in logHistoryList)
                    {
                        var traps = (FetSocketTraps) history.Data;

                        fetSocketTraps.AddRange(traps);
                    }

                    logHistory = fetSocketTraps
                        .ToFetSocketTraps().ToLogHistory();
                    break;

                case "FetSocketCount":
                case "FetSocketCounts":
                    var fetSocketCounts = new List<FetSocketCount>();

                    foreach (var history in logHistoryList)
                    {
                        var traps = (FetSocketCounts) history.Data;

                        fetSocketCounts.AddRange(traps);
                    }

                    logHistory = fetSocketCounts
                        .ToFetSocketCounts().ToLogHistory();

                    break;
            }
            return logHistory;
        }

        public async Task<IEnumerable<T>> ParseRawLogDataAsync<T>(string fileName)
        {
            Logger.Debug("ParseRawLogDataAsync : Type {0} File:{1}".FormatString(
                typeof (T).Name,
                fileName
                ));
            //http://stackoverflow.com/questions/557340/how-to-get-the-type-of-t-from-a-generic-listt
            return await Task.Run(() => this.ParseCsvRawData<T>(fileName));
        }


        public LogHistory ParseLogSaveHistory<T>(string logFile)
        {
            var currentFile = _configuration.LogFileProcess(logFile, LogProcessState.Lock);
            if (!currentFile.Any())
            {
                Logger.Error("ParseLogSaveHistory: Empty currentFileName: "+ logFile);
                return new LogHistory();
            }

            switch (typeof (T).Name)
            {
                case "TrafficNode":
                case "TrafficNodes":


                    var trafficNodes = this.ParseCsvRawData<TrafficNode>(currentFile);
                    var rawTrafficNodes = trafficNodes.ToList().ToGroupByNodeId();
                    if (!rawTrafficNodes.Any())
                    {
                        Logger.Error("ParseLogSaveHistory: Nothing in " + logFile);
                        return new LogHistory();
                    }
                    rawTrafficNodes = rawTrafficNodes.ToGroupByNodeId();
                    SaveInCompleteList<T>(logFile, rawTrafficNodes);
                    //todo: save to db.
                    var saveDbState = SaveToStatusDb(rawTrafficNodes);
                    //todo: change index for db status

                    SaveCacheProcess(rawTrafficNodes, rawTrafficNodes, currentFile);
                    return rawTrafficNodes.ToLogHistory();

                    //                    break;
                case "LogStatusNode":
                case "LogStatusNodes":
                    var logStatusNode = this.ParseCsvRawData<LogStatusNode>(currentFile);
                    //await ParseRawLogDataAsync<LogStatusNode>(currentFile);
                    var logStatusNodes = logStatusNode.ToList().ToLogStatusNodes();

                    SaveCacheProcess(logStatusNodes, logStatusNodes, currentFile);
                    return logStatusNodes.ToLogHistory();
                    //                    break;
                case "FetSocketTrap":
                case "FetSocketTraps":
                    var fetSocketTrap = this.ParseCsvRawData<FetSocketTrap>(currentFile).ToList();
                    var cacheData = GetLastHistory(_configuration.CacheFolder);
                    var socketTraps = new FetSocketTraps();
                    if (cacheData.IsNotNull())
                    {
                        var traps = (FetSocketTraps) cacheData.Data;
                        socketTraps.AddRange(traps);
                    }
                    socketTraps.AddRange(fetSocketTrap);
                    if (_configuration.CachePeriod.IsNull())
                    {
                        //Default 10 mins
                        _configuration.CachePeriod = TimeSpan.FromMinutes(10);
                    }
                    var lastTime = socketTraps
                        .OrderBy(o => o.TimeStamp)
                        .Last()
                        .TimeStamp
                        ;
                    var fetSocketTraps = socketTraps
                        .Where(l => lastTime.Subtract(l.TimeStamp) <=
                                    _configuration.CachePeriod)
                        .ToFetSocketTraps();
                    SaveCacheProcess(fetSocketTrap.ToFetSocketTraps(), fetSocketTraps, currentFile);
                    return fetSocketTraps.ToLogHistory();

                case "FetSocketCount":
                case "FetSocketCounts":
                    var fetSocketCount = this.ParseCsvRawData<FetSocketCount>(currentFile).ToList();
                    var cacheCountData = GetLastHistory(_configuration.CacheFolder);
                    var socketCounts = new FetSocketCounts();
                    if (cacheCountData.IsNotNull())
                    {
                        var counts = (FetSocketCounts) cacheCountData.Data;
                        socketCounts.AddRange(counts);
                    }
                    socketCounts.AddRange(fetSocketCount);
                    if (_configuration.CachePeriod.IsNull())
                    {
                        //Default 10 mins
                        _configuration.CachePeriod = TimeSpan.FromMinutes(10);
                    }
                    var lastCountTime = socketCounts
                        .OrderBy(o => o.TimeStamp)
                        .Last()
                        .TimeStamp
                        ;
                    var fetSocketCounts = socketCounts
                        .Where(l => lastCountTime.Subtract(l.TimeStamp) <=
                                    _configuration.CachePeriod)
                        .ToFetSocketCounts();
                    SaveCacheProcess(socketCounts.ToFetSocketCounts()
                        , fetSocketCounts, currentFile);
                    return fetSocketCounts.ToLogHistory();

                default:

                    var parseNodes = this.ParseCsvRawData<T>(currentFile);
                    //await ParseRawLogDataAsync<T>(currentFile);
                    var rawNodes = parseNodes.ToList();
                    SaveCacheProcess(rawNodes, rawNodes, currentFile);
                    return rawNodes.ToLogHistory();
            }
        }

        private OperationStatus SaveToStatusDb(TrafficNodes trafficNodes)
        {
            var optStatus = new OperationStatus {Status = true};
            if (_configuration.StatusDbServer.IsEmpty()
                || _configuration.StatusCalcProfilePath.IsEmpty()
                ) return optStatus;
            var filter = new DataEntryItemInfo
            {
                MethodName = "AddParams"
            };
            IStatusRepository statusRepo = new StatusRepository(GetStatusServerConfiguration());
            var dataEntryInfos = statusRepo.StatusServerConfiguration
                .ProfileDefinitions
                .ToDataEntryItemInfo()
                .Filter(filter);
            var dataEntryValues = ToDataEntryItemValues(dataEntryInfos, trafficNodes);
            if (!dataEntryValues.Any())
            {
                optStatus.Status = false;
                optStatus.Message = "Convert to DataEntryValues have problem. # of Info {0} return nothing."
                    .FormatString(dataEntryInfos.Count);
                Logger.Error("SaveToStatusDb: " +optStatus.Message);
                return optStatus;
            }
               optStatus = statusRepo.DataEntryInsert(dataEntryValues.ToDataEntryList());
            return optStatus;

        }

        private List<DataEntryItemValue> ToDataEntryItemValues(
            IList<DataEntryItemInfo> dataEntryInfos,
            TrafficNodes trafficNodes)
        {
            var filter = new TrafficFilter
            {
                NetworkNodeIds = dataEntryInfos.GetAllNodeIds()
            };
            // filter out other 
            var trafficNodesFilter = trafficNodes.Filter(filter);

            if (!trafficNodesFilter.Any())
            {
                Logger.Error("ToDataEntryItemValues: TrafficNodes Filter empty??");
                
            }
            var dataValues = new List<DataEntryItemValue>();

            foreach (var dataInfo in dataEntryInfos)
            {
                var dataValue = new DataEntryItemValue(dataInfo);
                var nodeData = trafficNodesFilter.GetTrafficNodeByNodeId(dataValue.GetNodeId);

                if (nodeData.NetworkNodeId != dataValue.GetNodeId)
                {
                    
                    dataValue.TimeStamp = trafficNodesFilter.Max(m => m.Time);
                    Logger.Info("ToDataEntryItemValues: Cant found value for Path: "+ dataValue.DataValue);
                    dataValues.Add(dataValue); // add for incomplete check;
                    continue;
                }

                var propertyInfo = nodeData.GetType().GetProperty(dataValue.GetDataType);
                if (propertyInfo.IsNotNull())
                {
                    dataValue.Value = (propertyInfo.GetValue(nodeData, null) ?? string.Empty).ToString();
                }
                else
                {
                    Logger.Debug("ToDataEntryItemValues: Incomplete Path");
                    Logger.Debug(dataValue.Value);
                }

                dataValue.TimeStamp = nodeData.Time;
                if (nodeData.Time < DateTime.Now.AddDays(-300))
                {
                    Logger.Debug("ToDataEntryItemValues: Incomplete Data");
                    Logger.Debug(nodeData.ToJson());
                }
                dataValues.Add(dataValue);
            }

            return dataValues;
        }

        private StatusServerConfiguration GetStatusServerConfiguration()
        {
            return new StatusServerConfiguration(
                _configuration.StatusCalcProfilePath,
                _configuration.StatusDbServer,
                _configuration.StatusDatabase,
                _configuration.StatusDbIntegratedSecurity,
                _configuration.StatusDbUsername,
                _configuration.StatusDbPassword);
        }

        private void SaveInCompleteList<T>(string logFile, TrafficNodes rawTrafficNodes)
        {
            var inCompleteFile = Path.Combine(_configuration.InCompleteFolder,
                Path.GetFileNameWithoutExtension(logFile)
                + ".inComplete");
            //Clean InCompleteFile if exists
            if (File.Exists(inCompleteFile))
            {
                File.Delete(inCompleteFile);
            }
            //if inComplete save inComplete file.
            var emptyList = rawTrafficNodes.GetEmptyValue();
            if (emptyList.Any())
            {
                //save incomplete list;
                emptyList.SaveInCompleteCsv(inCompleteFile);
            }
        }

        [Obsolete]
        //Todo: problem
        public async Task<LogHistory> ParseLogSaveHistoryAsync<T>(string logFile)
        {
            var currentFile = _configuration.LogFileProcess(logFile, LogProcessState.Lock);


            switch (typeof (T).Name)
            {
                case "TrafficNode":
                case "TrafficNodes":
                    var trafficNodes = await ParseRawLogDataAsync<TrafficNode>(currentFile);
                    var rawTrafficNodes = trafficNodes.ToList().ToGroupByNodeId();

                    rawTrafficNodes = rawTrafficNodes.ToGroupByNodeId();
                    //if inComplete save inComplete file.
                    var emptyList = rawTrafficNodes.GetEmptyValue();
                    if (emptyList.Any())
                    {
                        //save incomplete list;
                        var inCompleteFile = Path.Combine(_configuration.InCompleteFolder, currentFile.GetFileName());
                        emptyList.SaveInCompleteCsv(inCompleteFile);
                    }
                    SaveCacheProcess(rawTrafficNodes, rawTrafficNodes, currentFile);
                    return rawTrafficNodes.ToLogHistory();

                    //                    break;
                case "LogStatusNode":
                case "LogStatusNodes":
                    var logStatusNode = await ParseRawLogDataAsync<LogStatusNode>(currentFile);
                    var logStatusNodes = logStatusNode.ToList().ToLogStatusNodes();

                    SaveCacheProcess(logStatusNodes, logStatusNodes, currentFile);
                    return logStatusNodes.ToLogHistory();
                    //                    break;
                case "FetSocketTrap":
                case "FetSocketTraps":
                    var fetSocketTrap = await ParseRawLogDataAsync<FetSocketTrap>(currentFile);
                    fetSocketTrap = fetSocketTrap as List<FetSocketTrap> ?? fetSocketTrap.ToList();
                    //await ParseRawLogDataAsync<LogStatusNode>(currentFile);
                    //add current cache.
                    var cacheData = GetLastHistory(_configuration.CacheFolder);

                    var socketTraps = new FetSocketTraps();
                    if (cacheData.IsNotNull())
                    {
                        var traps = (FetSocketTraps) cacheData.Data;
                        socketTraps.AddRange(traps);
                    }
                    socketTraps.AddRange(fetSocketTrap);
                    if (_configuration.CachePeriod.IsNull())
                    {
                        //Default 10 mins
                        _configuration.CachePeriod = TimeSpan.FromMinutes(10);
                    }
                    var lastTime = socketTraps
                        .OrderBy(o => o.TimeStamp)
                        .Last()
                        .TimeStamp
                        ;
                    var fetSocketTraps = socketTraps
                        .Where(l => lastTime.Subtract(l.TimeStamp) <=
                                    _configuration.CachePeriod)
                        .ToFetSocketTraps();
                    SaveCacheProcess(fetSocketTrap.ToFetSocketTraps(),
                        fetSocketTraps,
                        currentFile);
                    return fetSocketTraps.ToLogHistory();
                case "FetSocketCount":
                case "FetSocketCounts":
                    var fetSocketCount = await ParseRawLogDataAsync<FetSocketCount>(currentFile);
                    fetSocketCount = fetSocketCount as List<FetSocketCount> ?? fetSocketCount.ToList();
                    //await ParseRawLogDataAsync<LogStatusNode>(currentFile);
                    //add current cache.
                    var cacheCountData = GetLastHistory(_configuration.CacheFolder);

                    var socketCounts = new FetSocketCounts();
                    if (cacheCountData.IsNotNull())
                    {
                        var counts = (FetSocketCounts) cacheCountData.Data;
                        socketCounts.AddRange(counts);
                    }
                    socketCounts.AddRange(fetSocketCount);
                    if (_configuration.CachePeriod.IsNull())
                    {
                        //Default 10 mins
                        _configuration.CachePeriod = TimeSpan.FromMinutes(10);
                    }
                    var lastCountTime = socketCounts
                        .OrderBy(o => o.TimeStamp)
                        .Last()
                        .TimeStamp
                        ;
                    var fetSocketCounts = socketCounts
                        .Where(l => lastCountTime.Subtract(l.TimeStamp) <=
                                    _configuration.CachePeriod)
                        .ToFetSocketCounts();
                    SaveCacheProcess(fetSocketCount.ToFetSocketCounts(),
                        fetSocketCounts,
                        currentFile);
                    return fetSocketCounts.ToLogHistory();

                default:

                    var parseNodes = await ParseRawLogDataAsync<T>(currentFile);
                    var rawNodes = parseNodes.ToList();
                    SaveCacheProcess(rawNodes, rawNodes, currentFile);
                    return rawNodes.ToLogHistory();
            }
        }

        private void SaveCacheProcess(Object obj, Object cacheObj, string currentFile)
        {
            currentFile = _configuration.LogFileProcess(currentFile, LogProcessState.Success);
//            Logger.Debug("SaveCacheProcess: Successed");
            //todo: check is newer than current cache.
            var saveCacheState = SaveCacheFile(cacheObj, _configuration.CacheFolder);
            if (saveCacheState.Status)
            {
                var cacheFile = (string) saveCacheState.Data;
                currentFile = _configuration.LogFileProcess(currentFile, LogProcessState.Cached,
                    cacheFile);
//                Logger.Debug("SaveCacheProcess: Cached");
                _configuration.CleanCache();
//                Logger.Debug("SaveCacheProcess: CleanCached");
            }
            else
            {
                Logger.Warn("File {0} Cannot save to Cache.".FormatString(
                    currentFile
                    ));
            }
            var saveHistoryState = SaveCacheFile(obj, _configuration.HistoryFolder);
            if (saveHistoryState.Status)
            {
                var historyFile = (string) saveHistoryState.Data;
                _configuration.LogFileProcess(currentFile, LogProcessState.Saved,
                    historyFile: historyFile);
//                Logger.Debug("SaveCacheProcess: History Saved");
                _configuration.CleanHistory();
//                Clean inComplete Folder greater than history save.
                _configuration.CleanInCompleteFolder();
//                Logger.Debug("SaveCacheProcess: Clean History");

                _configuration.CleanLogFolderIndex();
//                Logger.Debug("SaveCacheProcess: CleanLogFolderIndex Files");
                // may be other unknown backup files to delete??
                _configuration.CleanLogBackup();
//                Logger.Debug("SaveCacheProcess: Clean LogBackup");
                _configuration.CleanBkFiles();

//                purge older file.
//                _configuration.PurgeOlderFiles();

//                all update. unlock index.
                //UnLockIndex();
            }
            else
            {
                Logger.Warn("File {0} Cannot save to History.".FormatString(
                    currentFile
                    ));
                _configuration.LogFileProcess(currentFile, LogProcessState.Add);
            }
        }

        public OperationStatus SaveCacheFile(Object data, string saveFolder)
        {
            var opStatus = new OperationStatus {Status = true};
            IFileHelper fileHelper = new FileHelper();
            var historyData = data.ToLogHistory();
            var fileName = Path.Combine(saveFolder, historyData.FileName);

            try
            {
                if (File.Exists(fileName))
                {
                    Logger.Debug("SaveCacheFile: {0} cache files already exist and delete it.".FormatString(
                        fileName));
                    fileHelper.DeleteFile(fileName, 3);
                }

                historyData.WriteBinaryFile(fileName);
                opStatus.Data = fileName;

//                Logger.Debug("SaveCacheFile: {0} Cache Saved.".FormatString(
//                    fileName
//                    ));
            }
            catch (Exception exp)
            {
                Logger.Error("SaveCacheFile: Save Cache file error {0} Error.".FormatString(fileName), exp);
                return OperationStatus.CreateFromException("Save Cache file error {0} Error.".FormatString(fileName),
                    exp);
            }
            return opStatus;
        }
    }
}