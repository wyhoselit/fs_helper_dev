#region

using System;
using System.CodeDom;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Foreshow.Helper.FET.Model;
using Foreshow.Helper.Model;
using Foreshow.Helper.Windows;
using log4net;

#endregion

namespace Foreshow.Helper.FET.Helpers
{
    public static class LogFileConfigurationExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof (LogFileConfigurationExtensions));

        public static void SaveLogConfig(this LogFileConfiguration config, string logFileConfig)
        {
            if (!logFileConfig.IsEmpty())
            {
                config.WriteJsonFile(logFileConfig, jsonFormat: JsonFormatting.Indented);
            }
        }

        public static LogFileConfiguration GetLogConfig(this LogFileConfiguration config, string logFileConfig)
        {
            if (File.Exists(logFileConfig))
            {
                config = logFileConfig.ReadJsonFile<LogFileConfiguration>();
            }
            return config;
        }

        public static string CleanLogFolder(this LogFileConfiguration config)
        {
            config.CleanLogFolderIndex();
            config.CleanCache();
            config.CleanHistory();
            config.CleanInCompleteFolder();
            config.CleanLogBackup();
            config.CleanBkFiles();
            config.PurgeOlderFiles();
            return config.LogFolderInformation();
        }

        #region LogFolderManagement

        public static void CleanCache(this LogFileConfiguration config)
        {
            IFileHelper fileHelper = new FileHelper();

            //Need to order by Log Time Stamp.
            //Todo: not by CreationTime.
            //todo: check is newer than current cache.

            var allCacheToDelete = fileHelper
                .GetFilesInfo(config.CacheFolder, ".bin")
                .ToList();
            if (!allCacheToDelete.Any() || allCacheToDelete.Count == 1) return;

            var rawEngine = new RawAsyncEngine(config);
            var cacheList = allCacheToDelete
                .Select(s => s.FullName);

            foreach (var fullName in cacheList
                .Select(s => new {FullName = s, LogHistory = rawEngine.GetLogHistory(s)})
                .OrderByDescending(o => o.LogHistory.TimeRange.End)
                .Select(s => s.FullName)
                .Skip(1))
            {
                try
                {
                    fileHelper.DeleteFile(fullName);
                }
                catch (Exception exp)
                {
                    Logger.Error("{0} Cache delete Error".FormatString(
                        fullName
                        ).TraceMethod() , exp);
                }
            }
//
//            //so, caches have more than one.
//            //http://stackoverflow.com/questions/15749445/is-there-a-trick-in-creating-a-generic-list-of-anonymous-type
//            var cacheList = Enumerable.Empty<object>()
//             .Select(r => new { FullName = "", Time = DateTime.Now.AddYears(-100) }) // prototype of anonymous type
//             .ToList();
//
//            foreach (var fileInfo in allCacheToDelete)
//            {
//                //get all history Time to list.
//                //
//                var histLog = fileInfo.FullName.ReadBinaryFile<LogHistory>();
//
//                if (histLog.TimeRange.End != null)
//                {
//                    Logger.Debug("[{0}] Time: {1}".FormatString(
//                        fileInfo.FullName,
//                        histLog.TimeRange.End.Value
//                        ).TraceMethod());
//
//                    cacheList.Add(
//                        new
//                        {
//                            fileInfo.FullName,
//                            Time = histLog.TimeRange.End.Value
//                        }
//                        );
//                }
//            }
//           foreach(var delList in cacheList
//               .OrderByDescending(o => o.Time)
//               .Skip(1)) 
//           {
//               try
//                {
//                    fileHelper.DeleteFile(delList.FullName);
//                }
//                catch (Exception exp)
//                {
//                    Logger.Error("{0} Cache delete Error".FormatString(
//                        delList.FullName
//                        ).TraceMethod() , exp);
//                }
//            }
        }

        public static void CleanHistory(this LogFileConfiguration config)
        {
            //http://stackoverflow.com/questions/8964561/timespan-between-now-and-past-datetime
            IFileHelper fileHelper = new FileHelper();
            //get all history files if creation time is greater delete it.
            var historyFileExtension = new List<string> {".bin"};
            try
            {
                var historyFiles =
                    fileHelper.GetFilesInfo(config.HistoryFolder, historyFileExtension).ToList();


                var cleanLists = historyFiles
                    .Where(c => DateTime.Now.Subtract(c.CreationTime) > config.HistorySavePeriod)
                    .Select(s => s.FullName)
                    .ToList();
                // No File to use
                if (!cleanLists.Any()) return;
                var totalSize = historyFiles.Select(s => s.Length).Sum();
                Logger.Debug("CleanHistory: There are {0} Files with Total {1} sizes in {2}".FormatString(
                    historyFiles.Count(),
                    totalSize.ToDisplayBandwidth("Bytes"),
                    config.HistoryFolder
                    ));
                Logger.Debug("CleanHistory: There are {0} history files to delete.".FormatString(
                    cleanLists.Count
                    ));
                foreach (var cleanList in cleanLists)
                {
                    fileHelper.DeleteFile(cleanList);
                    Logger.Info("CleanHistory: Older History Files: {0} deleted.".FormatString(
                        cleanList
                        ));
                }
            }
            catch (Exception exp)
            {
                Logger.Error("CleanHistory: Clean TrafficHistory Error", exp);
            }
        }

        public static void CleanLogBackup(this LogFileConfiguration config)
        {
            //http://stackoverflow.com/questions/8964561/timespan-between-now-and-past-datetime
            IFileHelper fileHelper = new FileHelper();

            //get all history files if creation time is greater delete it.

            try
            {
                var backupFiles = fileHelper
                    .GetFilesInfo(config.BackupFolder, "")
                    .ToList();
                var totalSize = backupFiles.Select(s => s.Length).Sum();


                var cleanLists = backupFiles
                    .Where(c =>
                        DateTime.Now.Subtract(c.CreationTime)
                        > config.BackupSavePeriod)
                    .Select(s => s.FullName)
                    .ToList();
                //No file to clean
                if (!cleanLists.Any()) return;

                Logger.Debug("CleanLogBackup: There are {0} Files with Total {1} sizes in {2}. #{3} to delete"
                    .FormatString(
                        backupFiles.Count(),
                        totalSize.ToDisplayBandwidth("Bytes"),
                        config.BackupFolder,
                        cleanLists.Count
                    ));

                foreach (var cleanList in cleanLists)
                {
                    fileHelper.DeleteFile(cleanList);
                    Logger.Info("CleanLogBackup: Older Backup Files: {0} deleted.".FormatString(
                        cleanList
                        ));
                }
            }
            catch (Exception exp)
            {
                Logger.Error("CleanLogBackup: Clean Log Backup Error", exp);
            }
        }

        /// <summary>
        ///     Cleans the in complete folder older than history save.
        /// </summary>
        /// <param name="config">The Logconfiguration.</param>
        public static void CleanInCompleteFolder(this LogFileConfiguration config)
        {
            IFileHelper fileHelper = new FileHelper();

            try
            {
                var inCompleteFiles = fileHelper
                    .GetFilesInfo(config.InCompleteFolder, "")
                    .ToList();
                var totalSize = inCompleteFiles.Select(s => s.Length).Sum();


                var cleanLists = inCompleteFiles
                    .Where(c => DateTime.Now.Subtract(c.CreationTime) > config.HistorySavePeriod)
                    .Select(s => s.FullName)
                    .ToList();
                //No file to clean
                if (!cleanLists.Any()) return;

                Logger.Debug("CleanInCompleteFolder: There are {0} Files with Total {1} sizes in {2}. #{3} to delete"
                    .FormatString(
                        inCompleteFiles.Count(),
                        totalSize.ToDisplayBandwidth("Bytes"),
                        config.InCompleteFolder,
                        cleanLists.Count
                    ));

                foreach (var cleanList in cleanLists)
                {
                    fileHelper.DeleteFile(cleanList);
                    Logger.Info("CleanInCompleteFolder: Older Backup Files: {0} deleted.".FormatString(
                        cleanList
                        ));
                }
            }
            catch (Exception exp)
            {
                Logger.Error("CleanInCompleteFolder: Clean Log Backup Error", exp);
            }
        }

        public static void CleanBkFiles(this LogFileConfiguration config)
        {
            try
            {
                IFileHelper fileHelper = new FileHelper();
                var bkFiles = fileHelper
                    .GetFilesInfo(config.LogFolder
                        , "bk"
                        , SearchOption.AllDirectories)
                    .ToList();

                var olderBkFiles = bkFiles.Where(
                    o => DateTime.Now.Subtract(o.CreationTime) > config.HistorySavePeriod)
                    .Select(f => f.FullName)
                    ;
                //no file to use.
                if (!olderBkFiles.Any()) return;

                Logger.Debug("CleanBkFiles: There are #{0} .bk Files".FormatString(
                    bkFiles.Count
                    ));

                foreach (var olderBkFile in olderBkFiles)
                {
                    Logger.Debug("CleanBkFiles: {0} File will be deleted.".FormatString(
                        olderBkFile
                        ));
                    fileHelper.DeleteFile(olderBkFile, 3);
                }
            }
            catch (Exception exp)
            {
                Logger.Error("CleanBkFiles Error: ", exp);
            }
        }

        public static void CleanLogFolderIndex(this LogFileConfiguration config)
        {
            try
            {
//                Logger.Debug("CleanLogFolderIndex: Delete older Files ");

                var indexList = config.GetIndexFile().ToList();

                //Saved List
                var indexCleanList = indexList.Where(
                    p => p.State == LogProcessState.Saved)
                    .Where(o =>
                        DateTime.Now.Subtract(o.ModifiedTime) > config.BackupSavePeriod)
                    .ToList();


                //if file is older then history need, it's useless.
                // not saved or deleted , 
                // Fixed for deleted multi time.
                indexCleanList.AddRange(
                    indexList.Where(
                        p => (int) p.State < 40)
                        .Where(o =>
                            DateTime.Now.Subtract(o.ModifiedTime) > config.HistorySavePeriod)
                    );
                // No File to use.
                if (!indexCleanList.Any()) return;

                Logger.Debug("CleanLogFolderIndex: There are #{0} Files to Clean. "
                    .FormatString(
                        indexCleanList.Count
                    ));
                foreach (var logFileIndex in indexCleanList)
                {
                    //Delete it 
                    config.LogFileProcess(logFileIndex.CurrentFileName,
                        LogProcessState.Deleted);
                }
            }
            catch (Exception exp)
            {
                Logger.Error("CleanLogFolderIndex: Error in CleanBackupFolder.", exp);
            }
        }

        public static void PurgeOlderFiles(this LogFileConfiguration config)
        {
            //Dangerous ???
            IFileHelper fileHelper = new FileHelper();
            var olderThenSpan = config.HistorySavePeriod + TimeSpan.FromDays(3);

            var cleanLists = fileHelper.GetFilesInfo(
                config.LogFolder, ""
                )
                .Where(c => DateTime.Now.Subtract(c.LastAccessTime) > olderThenSpan)
                .ToList();

            if (!cleanLists.Any()) return;

            Logger.Debug("PurgeOlderFiles: There are {0} files will be delete.".FormatString(cleanLists.Count));
            Logger.Info(cleanLists.FileInfoInformation());

            foreach (var cleanList in cleanLists.Select(s => s.FullName).ToList())
            {
                try
                {
                    fileHelper.DeleteFile(cleanList, 5);
                    Logger.Debug("PurgeOlderFiles: File: {0} deleted.".FormatString(cleanList));
                }
                catch (Exception exp)
                {
                    Logger.Debug("PurgeOlderFiles: File: {0} cannot deleted.".FormatString(cleanList), exp);
                }
            }
        }


        public static string LogFolderInformation(this LogFileConfiguration config)
        {
            var info = String.Empty;
            IFileHelper fileHelper = new FileHelper();
            var allFiles = fileHelper
                .GetFilesInfo(config.LogFolder
                    , ""
                    , SearchOption.AllDirectories).ToList();

            info = info.Add(
                "Folder information in {0} Folder"
                    .FormatString(config.LogFolder)
                );
            info += allFiles.FileInfoInformation();
            //Logger.Debug(info);
            return info;
        }

        public static string LogFolderInformationDetail(this LogFileConfiguration config)
        {
            var info = String.Empty;
            IFileHelper fileHelper = new FileHelper();
            var allFiles = fileHelper
                .GetFilesInfo(config.LogFolder
                    , ""
                    , SearchOption.AllDirectories).ToList();

            info = info.Add(
                "Files information in {0} Folder".FormatString(config.LogFolder),
                allFiles.FileInfoInformationDetail()
                );

//            Logger.Debug(info);
            return info;
        }

        #endregion

        #region LogIndex

        public static string LogFileProcess(this LogFileConfiguration config
            , string currentFileName
            , LogProcessState processState
            , string cacheFile = ""
            , string historyFile = "")
        {
            IFileHelper fileHelper = new FileHelper();
            try
            {
//                Logger.Debug("LogFileProcess: {0} with State: {1}".FormatString(
//                    currentFileName,
//                    processState.ToString()
//                    ));
//                var logIndex = config.GetIndexFile();
                var currentIndex = config.LogIndex.GetCurrentIndex(currentFileName);

                // Fixed for Repeat Same State.
                if (currentIndex.State == processState)
                {
                    Logger.Debug("LogFileProcess: {0} already in {1} State.".FormatString(
                        currentFileName,
                        currentIndex.State.ToString()
                        ));
                    return "";
                }

                var moveFileName = String.Empty;
                if (processState == LogProcessState.Deleted)
                {
                    //Delete File
                    var opDelStatus = fileHelper.DeleteFile(currentIndex.CurrentFileName, 5);
                    if (opDelStatus.Status)
                    {
                        currentIndex = currentIndex.UpdateCurrent(moveFileName, processState);
                        currentIndex.CurrentFileName = "";
                        config.AddOrUpdateLogIndex(currentIndex);

                        Logger.Debug("LogFileProcess: Deleted {0} ".FormatString(
                            currentIndex.CurrentFileName
                            ));

                        return "";
                    }
                    var errMsg = "LogFileProcess: Delete File {0} Error: {1} \n {2}".FormatString(
                        currentIndex.FileName,
                        opDelStatus.Message,
                        opDelStatus.ExceptionMessage
                        );

                    currentIndex = currentIndex.UpdateCurrent(moveFileName, processState, errMsg);
                    config.AddOrUpdateLogIndex(currentIndex);

                    Logger.Warn(errMsg);
                    return currentIndex.CurrentFileName;
                }
                switch (processState)
                {
                    case LogProcessState.Saved:
                        //Move to backup Folder;
                        var backFile = currentIndex.FileName.GetFileNameWithoutExtension();
                        backFile += "." + processState;
                        moveFileName = Path.Combine(config.BackupFolder, backFile);
                        break;

                    case LogProcessState.Add:
                        moveFileName = currentIndex.FileName;
                        Logger.Warn("LogFileProcess: Calling Add?: May be Save History Error");
                        break;

                    case LogProcessState.Success:
                    case LogProcessState.Uninitialized:
                    case LogProcessState.Lock:
                    case LogProcessState.Error:
                    default:
                        moveFileName = currentIndex.FileName + "." + processState;
                        break;
                }

                if (cacheFile.Any()) currentIndex.CacheFileName = cacheFile;
                if (historyFile.Any()) currentIndex.HistoryFileName = historyFile;

                var opStatus = fileHelper.MoveFile(currentIndex.CurrentFileName, moveFileName, 5);
                if (opStatus.Status)
                {
//                    Logger.Debug("LogFileProcess: Move {0} to {1} ".FormatString(
//                        currentIndex.CurrentFileName
//                        , moveFileName
//                        ));

                    currentIndex = currentIndex.UpdateCurrent(moveFileName, processState);
                    config.AddOrUpdateLogIndex(currentIndex);
                    return moveFileName;
                }

                var errmsg = "LogFileProcess: move File Error: {0} \n {1}".FormatString(
                    opStatus.Message,
                    opStatus.ExceptionMessage
                    );
                currentIndex = currentIndex.UpdateCurrent(moveFileName, processState, errmsg);
                config.AddOrUpdateLogIndex(currentIndex);

                Logger.Warn(errmsg);
            }
            catch (Exception exp)
            {
                Logger.Info("currentFileName :" + currentFileName);
                Logger.Info("LogProcessState :" + processState);
                Logger.Error("LogFileProcess: Error", exp);
            }

            return currentFileName;
        }

        public static LogFileIndex GetCurrentIndex(this LogFileConfiguration config, string fileName)
        {
            return config.GetIndexFile().GetCurrentIndex(fileName);
        }

        public static OperationStatus AddOrUpdateLogIndex(this LogFileConfiguration config
            , LogFileIndex currentIndex)
        {
            var opStatus = new OperationStatus {Status = true};
            try
            {
                //Logger.Debug("AddOrUpdateLogIndex: ");
                config.LogIndex = config.LogIndex
                    .InsertOrUpdate(currentIndex);
                config.SaveIndexFile();
                return opStatus;
            }
            catch (Exception exp)
            {
                Logger.Debug("AddOrUpdateLogIndex: currentIndex:\n " + currentIndex.ToJson());
                return OperationStatus.CreateFromException("AddOrUpdateLogIndex: Error", exp);
            }
        }

        public static OperationStatus AddOrUpdateCurrentFile(this LogFileConfiguration config
            , string currentFile
            , string newFileName
            , LogProcessState state
            , string message = "")
        {
            var opStatus = new OperationStatus {Status = true};
            try
            {
                config.LogIndex = config.LogIndex.UpdateCurrent(currentFile, newFileName, state, message);
                config.SaveIndexFile();
                return opStatus;
            }
            catch (Exception exp)
            {
                return OperationStatus.CreateFromException("AddOrUpdateCurrentFile: Error", exp);
            }
        }

        public static OperationStatus SaveIndexFile(this LogFileConfiguration config)
        {
            var opStatus = new OperationStatus {Status = true};

            IFileHelper fileHelper = new FileHelper();
            try
            {
                if (!Directory.Exists(config.LogFolder))
                {
                    Logger.Warn("SaveIndexFile: Log Folder [{0}] not Found .".FormatString(
                        config.LogFolder
                        ));
                    opStatus.Status = false;
                    opStatus.Message = "Logfolder not found";
                    return opStatus;
                }
//                Logger.Debug("SaveIndexFile: in LogFolder".AddString(
//                    config.IndexFile
//                    ));
//                Logger.Debug("SaveIndexFile: # of Log : " + logIndex.Count);

                //Logger.Debug("SaveIndexFile: currentIndex \n{0}".FormatString(_logFileIndex.ToJson(JsonFormatting.Indented)));
                var indexSave = config.HistorySavePeriod.Add(TimeSpan.FromDays(1));
                //Delete expired files
                var expiredLog = config.LogIndex
                    .Where(e =>
                        DateTime.Now.Subtract(e.ModifiedTime) > indexSave
                        && e.State != LogProcessState.Deleted
                    ).ToList();
                foreach (var logFileIndex in expiredLog)
                {
                    fileHelper.DeleteFile(logFileIndex.CurrentFileName);
                }

                config.LogIndex = config.LogIndex
                    .Where(e =>
                        DateTime.Now.Subtract(e.ModifiedTime) <= indexSave
                    ).ToList();
//                Logger.Debug("SaveIndexFile： : " + indexSave.ToFriendlyDisplay());
//                

                //wait fo unLock 5 times.
                var fileLock = fileHelper.IsFileLocked(config.IndexFile, 5);
                if (fileLock)
                {
                    opStatus.Message = "SaveIndexFile: {0} file is lock?".FormatString(config.IndexFile);
                    Logger.Warn(opStatus.Message);
                }

                config.LogIndex
                    .WriteJsonFile(config.IndexFile);
                try
                {
                    if (File.Exists(config.IndexFileLock) && !fileHelper.IsFileLocked(config.IndexFileLock))
                    {
                        File.SetLastWriteTime(config.IndexFileLock, DateTime.Now);
                    }
                }
                catch (Exception)
                {
                    Logger.Debug("SaveIndexFile: cannot not update " + config.IndexFileLock);
                }

                return opStatus;
            }
            catch (Exception exp)
            {
                Logger.Error("SaveIndexFile: Error", exp);
                Logger.Info("SaveIndexFile: LogIndex context:\n {0}".FormatString(
                    config.LogIndex.ToJson(JsonFormatting.Indented)
                    ));
                return OperationStatus.CreateFromException("SaveIndexFile: Error", exp);
            }
        }

        public static List<LogFileIndex> GetIndexFileToUpdate(this LogFileConfiguration config)
        {
            //Logger.Debug("GetIndexFileToUpdate: GetIndexFile");
            var indexList = config.GetIndexFile();
            if (indexList.IsNull()) return new List<LogFileIndex>();

            var updateList = indexList.Where(
                w => w.State == LogProcessState.Add ||
                     w.State == LogProcessState.Error
                ).ToList();

            //Logger.Debug("GetIndexFileToUpdate: updateList (Add,Error) " + updateList.ToJson());

            //get Other Not complete state with not update for long time or file not lock??
            var notFinishState = new List<LogProcessState>();
            notFinishState.Add(LogProcessState.Lock);
            notFinishState.Add(LogProcessState.Success);
            notFinishState.Add(LogProcessState.Cached);

            var notFinishList = indexList.Where(
                w => notFinishState.Contains(w.State)
                     && DateTime.Now.Subtract(w.ModifiedTime) > TimeSpan.FromMinutes(1)
                ).ToList();

            IFileHelper fileHelper = new FileHelper();
            if (notFinishList.Any())
            {
                //Add Not Locked Files.
                foreach (var logFileIndex in 
                    notFinishList.Where(logFileIndex => 
                        File.Exists(logFileIndex.CurrentFileName) 
                        && !fileHelper.IsFileLocked(logFileIndex.CurrentFileName)))
                {
                     config.LogFileProcess(logFileIndex.CurrentFileName, LogProcessState.Add);
                    updateList.Add(logFileIndex);
                    Logger.Debug("GetIndexFileToUpdate: add Not Finish File: " + logFileIndex.FileName);

                }
//                Logger.Debug("GetIndexFileToUpdate: notFinishList" + notFinishList.ToJson());
            }

            
//            updateList.AddRange(
//                notFinishList
//                    .Where(index => !fileHelper.IsFileLocked(index.CurrentFileName)
//                    ));
            return updateList;
        }

        public static bool CheckIndexLock(this LogFileConfiguration logConfiguration)
        {
            if (!File.Exists(logConfiguration.IndexFileLock))
                return false;
            var lastModified = File.GetLastWriteTime(logConfiguration.IndexFileLock);
            var expired = TimeSpan.FromSeconds(30);
            if (DateTime.Now.Subtract(lastModified) <= expired) return true;
            try
            {
                Logger.Debug("CheckIndexLock: Index File Exist. last update @ " + lastModified.ToString("O"));
                File.Delete(logConfiguration.IndexFileLock);
                return false;
            }
            catch (Exception exp)
            {
                Logger.Error("CheckIndexLock: Delete Index Error", exp);
                return true;
            }
        }

        public static List<LogFileIndex> GetIndexFile(this LogFileConfiguration config)
        {
            if (config.LogIndex.IsNotNull()
                && config.LogIndex.Any())
            {
                Logger.Debug("GetIndexFile: From Memory");
                return config.LogIndex;
            }


            IFileHelper fileHelper = new FileHelper();

            if (config.CheckIndexLock())
            {
                Logger.Debug("GetIndexFile: Index Files is Locked.");
                return null;
            }

            try
            {
                if (!Directory.Exists(config.LogFolder))
                {
                    Logger.Warn("GetIndexFile: No Log Folder Found".AddString(
                        config.LogFolder
                        ));
                    //no Logfolder. do nothing
                    return null;
                }
                if (!File.Exists(config.IndexFile))
                {
                    Logger.Info("GetIndexFile: {0} Not Found.".FormatString(
                        config.IndexFile
                        ));
                    config.LogIndex = new List<LogFileIndex>();
                    config.SaveIndexFile();
                }
                if (File.Exists(config.IndexFile))
                {
//                    Logger.Debug("GetIndexFile: {0} exist.".FormatString(
//                        config.IndexFile
//                        ));
                    try
                    {
                        if (fileHelper.IsFileLocked(config.IndexFile, 3))
                        {
                            Logger.Debug("GetIndexFile: Index File is lock.");
                            return null; //May be other is updating Log. Skip 
                        }

                        //creat lock file and close
                        File.Create(config.IndexFile + ".lock").Close();

                        // Get Current Log File Status.
                        config.LogIndex = config.IndexFile.ReadJsonFile<List<LogFileIndex>>();
//                        Logger.Debug("GetIndexFile: Read Index # of logIndex: "
//                                     + logIndex.Count
//                            );
                    }
                    catch (Exception exp)
                    {
                        Logger.Error("GetIndexFile: Read Error ", exp
                            );
                        return config.LogIndex;
                    }

                    //Get All Log Files and update to Index.
                    if (config.CurrentLogs.IsNull() || !config.CurrentLogs.Any())
                    {
                        config.CurrentLogs = fileHelper.GetAllFiles(config.LogFolder,
                            config.LogFileFilter);
                        // add InComplete for update.
                        config.CurrentLogs.AddRange(
                            fileHelper.GetAllFiles(config.InCompleteFolder,
                                config.LogFileFilter)
                            );
                        //Todo: may be incomplete file need overwirte.
//                        config.LogIndex = config.LogIndex.Where(o =>
//                            !config.CurrentLogs.Contains(o.FileName)
//                            ).ToList();
                    }
                    if (config.LogFormatType == LogFormatType.Overwrite)
                    {
                        Logger.Debug("GetIndexFile: remove older file in Index.");
                        config.LogIndex = config.LogIndex.Where(o =>
                            !config.CurrentLogs.Contains(o.FileName)
                            ).ToList();
                    }
                    else
                    {
                        Logger.Debug("GetIndexFile: get only new log file.");
                        config.CurrentLogs = config.CurrentLogs.Except(
                            config.LogIndex.Select(o => o.FileName)
                            ).ToList();
                    }

                    //Logger.Debug("GetIndexFile: currentLogs \n{0}".FormatString(currentLogs.ToJson(JsonFormatting.Indented)));

                    var inputIndex = new List<LogFileIndex>();
                    inputIndex.AddRange(config.CurrentLogs);
//                    if (inputIndex.Any())
//                        Logger.Debug(
//                            "GetIndexFile: New input Log Index \n{0}".FormatString(inputIndex.Count));

                    //http://stackoverflow.com/questions/8749398/how-can-i-add-elements-from-one-collection-that-do-not-exist-in-a-second-collect
                    if (inputIndex.Any())
                    {
                        Logger.Debug("GetIndexFile: logindex {0} new add # {1}"
                            .FormatString(
                                config.LogIndex.Count,
                                inputIndex.Count
                            )
                            );
                    }
                    config.LogIndex.AddRange(
                        inputIndex
                        );


                    config.SaveIndexFile();
                }
            }
            catch (Exception exp)
            {
                Logger.Error("GetIndexFile: Error ", exp);
                return config.LogIndex;
            }

            return config.LogIndex;
        }

        #endregion
    }
}