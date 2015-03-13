using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Foreshow.Helper.FET.Model;
using Foreshow.Helper.Model;
using Foreshow.Helper.Windows;
using log4net;

namespace Foreshow.Helper.FET.Helpers
{
    public static class LogFileConfigurationExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof (LogFileConfigurationExtensions));

        public static string CleanLogFolder(this LogFileConfiguration config)
        {
            config.CleanLogFolderIndex();
            config.CleanCache();
            config.CleanHistory();
            config.CleanBkFiles();
            config.PurgeOlderFiles();
            return config.LogFolderInformation();
        }

        #region LogFolderManagement

        public static void CleanCache(this LogFileConfiguration config)
        {
            IFileHelper fileHelper = new FileHelper();
            IEnumerable<FileInfo> allCacheToDelete = fileHelper
                .GetFilesInfo(config.CacheFolder, ".bin")
                .OrderByDescending(o => o.CreationTime)
                .Skip(1);
            foreach (FileInfo fileInfo in allCacheToDelete)
            {
                Logger.Debug("CleanCache: [{0}] File will be deleted.".FormatString(
                    fileInfo.FullName
                    ));
                try
                {
                    fileHelper.DeleteFile(fileInfo.FullName);
                }
                catch (Exception exp)
                {
                    Logger.Error("CleanCache: {0} Cache delete Error".FormatString(
                        fileInfo.FullName
                        ), exp);
                }
            }
        }

        public static void CleanHistory(this LogFileConfiguration config)
        {
            //http://stackoverflow.com/questions/8964561/timespan-between-now-and-past-datetime
            IFileHelper fileHelper = new FileHelper();
            //get all history files if creation time is greater delete it.
            var historyFileExtension = new List<string> {".bin"};
            try
            {
                List<FileInfo> historyFiles =
                    fileHelper.GetFilesInfo(config.HistoryFolder, historyFileExtension).ToList();

                long totalSize = historyFiles.Select(s => s.Length).Sum();
                Logger.Debug("CleanHistory: There are {0} Files with Total {1} sizes in {2}".FormatString(
                    historyFiles.Count(),
                    totalSize.ToDisplayBandwidth("Bytes"),
                    config.HistoryFolder
                    ));

                List<string> cleanLists = historyFiles
                    .Where(c => DateTime.Now.Subtract(c.CreationTime) > config.HistorySavePeriod)
                    .Select(s => s.FullName)
                    .ToList();
                Logger.Debug("CleanHistory: There are {0} history files to delete.".FormatString(
                    cleanLists.Count
                    ));
                foreach (string cleanList in cleanLists)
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

        public static void CleanBkFiles(this LogFileConfiguration config)
        {
            try
            {
                IFileHelper fileHelper = new FileHelper();
                List<FileInfo> bkFiles = fileHelper
                    .GetFilesInfo(config.LogFolder
                        , "bk"
                        , SearchOption.AllDirectories)
                    .ToList();
                Logger.Debug("CleanBkFiles: There are #{0} .bk Files".FormatString(
                    bkFiles.Count
                    ));
                IEnumerable<string> olderBkFiles = bkFiles.Where(
                    o => DateTime.Now.Subtract(o.CreationTime) > config.HistorySavePeriod)
                    .Select(f => f.FullName)
                    ;
                foreach (string olderBkFile in olderBkFiles)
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
                Logger.Debug("CleanLogFolderIndex: Delete older Files ");

                List<LogFileIndex> indexList = config.GetIndexFile().ToList();

                //Saved List
                List<LogFileIndex> indexCleanList = indexList.Where(
                    p => p.State == LogProcessState.Saved)
                    .Where(o =>
                        DateTime.Now.Subtract(o.ModifiedTime) > config.BackupSavePeriod)
                    .ToList();
                //if file is older then history need, it's useless.
                indexCleanList.AddRange(
                    indexList.Where(
                        p => p.State != LogProcessState.Saved)
                        .Where(o =>
                            DateTime.Now.Subtract(o.ModifiedTime) > config.HistorySavePeriod)
                    );

                foreach (LogFileIndex logFileIndex in indexCleanList)
                {
                    Logger.Debug("CleanLogFolderIndex: {0} will be Deleted"
                        .FormatString(
                            logFileIndex.CurrentFileName
                        ));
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

        private static void PurgeOlderFiles(this LogFileConfiguration config)
        {
            //Dangerous ???
            IFileHelper fileHelper = new FileHelper();
            TimeSpan olderThenSpan = config.HistorySavePeriod + new TimeSpan(7, 0, 0, 0);

            List<FileInfo> cleanLists = fileHelper.GetFilesInfo(
                config.LogFolder, ""
                )
                .Where(c => DateTime.Now.Subtract(c.LastAccessTime) > olderThenSpan)
                .ToList();


            Logger.Debug("There are {0} files will be delete.".FormatString(cleanLists.Count));
            Logger.Info(cleanLists.FileInfoInformation());

            foreach (string cleanList in cleanLists.Select(s => s.FullName).ToList())
            {
                try
                {
                    fileHelper.DeleteFile(cleanList, 5);
                    Logger.Debug("File: {0} deleted.".FormatString(cleanList));
                }
                catch (Exception exp)
                {
                    Logger.Debug("File: {0} cannot deleted.".FormatString(cleanList), exp);
                }
            }
        }


        public static string LogFolderInformation(this LogFileConfiguration config)
        {
            string info = String.Empty;
            IFileHelper fileHelper = new FileHelper();
            List<FileInfo> allFiles = fileHelper
                .GetFilesInfo(config.LogFolder
                    , ""
                    , SearchOption.AllDirectories).ToList();

            info = info.Add(
                "Files information in {0} Folder".FormatString(config.LogFolder),
                allFiles.FileInfoInformation()
                );

//            info = info.Add("Top 5 Biggest Files\n=======================");
//            info = allFiles.OrderByDescending(o => o.Length).Take(5)
//                .Aggregate(info, (current, fileInfo) =>
//                    current.Add(
//                        "\tFile Name: {0}\n Size: {1}".FormatString(fileInfo.FullName,
//                            fileInfo.Length.ToDisplayBandwidth("bytes")),
//                        "\tCreation Time: {0}".FormatString(fileInfo.CreationTime.ToTimeRange(DateTime.Now)),
//                        "\tLastAccessTime: {0}".FormatString(fileInfo.LastAccessTime.ToTimeRange(DateTime.Now)),
//                        "\tLastWriteTime: {0}".FormatString(fileInfo.LastWriteTime.ToTimeRange(DateTime.Now))
//                        , ""));
//            info = info.Add("Top 5 Oldest Write Files\n=======================");
//            info = allFiles.OrderBy(o => o.LastWriteTime).Take(5)
//                .Aggregate(info, (current, fileInfo)
//                    => current.Add(
//                        "\tFile Name: {0}\n Size: {1}".FormatString(fileInfo.FullName,
//                            fileInfo.Length.ToDisplayBandwidth("bytes")),
//                        "\tCreation Time: {0}".FormatString(fileInfo.CreationTime.ToTimeRange(DateTime.Now)),
//                        "\tLastAccessTime: {0}".FormatString(fileInfo.LastAccessTime.ToTimeRange(DateTime.Now)),
//                        "\tLastWriteTime: {0}".FormatString(fileInfo.LastWriteTime.ToTimeRange(DateTime.Now))
//                        , "")
//                );
            Logger.Debug(info);
            return info;
        }

        #endregion

        #region LogIndex

        public static string LogFileProcess(this LogFileConfiguration config
            , string currentFileName,
            LogProcessState processState
            ,string cacheFile = ""
            ,string historyFile = "")
        {
            IFileHelper fileHelper = new FileHelper();
            try
            {
                List<LogFileIndex> logIndex = config.GetIndexFile();
                LogFileIndex currentIndex = logIndex.GetCurrentIndex(currentFileName);
                string moveFileName = String.Empty;
                if (processState == LogProcessState.Deleted)
                {
                    //Delete File
                    OperationStatus opDelStatus = fileHelper.DeleteFile(currentIndex.CurrentFileName, 5);
                    if (opDelStatus.Status)
                    {
                        currentIndex = currentIndex.UpdateCurrent(moveFileName, processState);
                        config.AddOrUpdateLogIndex(currentIndex);
                        
                        Logger.Info("LogFileProcess: Deleted {0} ".FormatString(
                            currentIndex.CurrentFileName
                            ));

                        return "";
                    }
                    string errMsg = "LogFileProcess: Delete File {0} Error: {1} \n {2}".FormatString(
                        currentIndex.FileName,
                        opDelStatus.Message,
                        opDelStatus.ExceptionMessage
                        );

                    currentIndex = currentIndex.UpdateCurrent(moveFileName, processState,errMsg);
                    config.AddOrUpdateLogIndex(currentIndex);
                        
                    Logger.Warn(errMsg);
                    return currentIndex.CurrentFileName;
                }
                switch (processState)
                {
                    case LogProcessState.Saved:
                        //Move to backup Folder;
                        string backFile = currentIndex.CurrentFileName.GetFileName();
                        backFile += "." + processState;
                        moveFileName = Path.Combine(config.BackupFolder, backFile);
                        break;

                    case LogProcessState.Add:
                        moveFileName = currentIndex.FileName;
                        Logger.Warn("Calling Add?: May be Save History Error");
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

                OperationStatus opStatus = fileHelper.MoveFile(currentIndex.CurrentFileName, moveFileName, 5);
                if (opStatus.Status)
                {
                    currentIndex = currentIndex.UpdateCurrent(moveFileName, processState);
                    config.AddOrUpdateLogIndex(currentIndex);
                    Logger.Debug("LogFileProcess: Move {0} to {1} ".FormatString(
                        currentIndex.CurrentFileName
                        , moveFileName
                        ));
                    return moveFileName;
                }

                var errmsg = "LogFileProcess: move File Error: {0} \n {1}".FormatString(
                    opStatus.Message,
                    opStatus.ExceptionMessage
                    );
                currentIndex = currentIndex.UpdateCurrent(moveFileName, processState,errmsg);
                config.AddOrUpdateLogIndex(currentIndex);

                Logger.Warn(errmsg);
            }
            catch (Exception exp)
            {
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
            var opStatus = new OperationStatus { Status = true };
            try
            {
                List<LogFileIndex> logIndex = config
                                                .GetIndexFile()
                                                .InsertOrUpdate(currentIndex);
                config.SaveIndexFile(logIndex);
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
                List<LogFileIndex> logIndex = config.GetIndexFile();
                logIndex.UpdateCurrent(currentFile, newFileName, state, message);
                config.SaveIndexFile(logIndex);
                return opStatus;
            }
            catch (Exception exp)
            {
                return OperationStatus.CreateFromException("AddOrUpdateCurrentFile: Error", exp);
            }
        }

        public static OperationStatus SaveIndexFile(this LogFileConfiguration config, List<LogFileIndex> logIndex)
        {
            var opStatus = new OperationStatus {Status = true};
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
                Logger.Debug("SaveIndexFile: in LogFolder ".AddString(
                           config.LogFolder
                           ));
                //Logger.Debug("UpdateIndexFile: currentIndex \n{0}".FormatString(_logFileIndex.ToJson(JsonFormatting.Indented)));
                TimeSpan indexSave = config.BackupSavePeriod.Add(TimeSpan.FromDays(1));
                //Logger.Debug("indexSave: " + indexSave.ToFriendlyDisplay());
                logIndex = logIndex
                    .Where(e =>
                        DateTime.Now.Subtract(e.ModifiedTime) <= indexSave).ToList();
                IFileHelper fileHelper = new FileHelper();

                //wait fo unLock 5 times.
                bool fileLock = fileHelper.IsFileLocked(config.IndexFile, 5);
                if (fileLock)
                {
                    opStatus.Message = "SaveIndexFile: {0} file is lock?".FormatString(config.IndexFile);
                    Logger.Warn(opStatus.Message);
                }

                logIndex
                    .WriteJsonFile(config.IndexFile);
                return opStatus;
            }
            catch (Exception exp)
            {
                Logger.Error("SaveIndexFile: Error", exp);
                Logger.Info("LogIndex context:\n {0}".FormatString(
                    logIndex.ToJson(JsonFormatting.Indented)
                    ));
                return OperationStatus.CreateFromException("SaveIndexFile: Error", exp);
            }
        }

        public static List<LogFileIndex> GetIndexFileToUpdate(this LogFileConfiguration config)
        {
            Logger.Debug("GetIndexFileToUpdate: GetIndexFile");
            List<LogFileIndex> indexList = config.GetIndexFile();
            var updateList = indexList.Where(
                w => w.State == LogProcessState.Add ||
                     w.State == LogProcessState.Error
                ).ToList();
            //get Other Not complete state with not update for long time or file not lock??
            var notFinishState = new List<LogProcessState>();
            notFinishState.Add(LogProcessState.Lock);
            notFinishState.Add(LogProcessState.Success);
            notFinishState.Add(LogProcessState.Cached);
            notFinishState.Add(LogProcessState.Saved);
           //_configuration.LogFileProcess(currentFile, LogProcessState.Add)

            var notFinishList = indexList.Where(
                w => notFinishState.Contains(w.State)
                    && DateTime.Now.Subtract(w.ModifiedTime) > TimeSpan.FromMinutes(1)
                );
            IFileHelper fileHelper = new FileHelper();
            //Add Not Locked Files.
            updateList.AddRange(
                notFinishList
                .Where(index => !fileHelper.IsFileLocked(index.CurrentFileName)
                ));

            return updateList;
        }

        public static List<LogFileIndex> GetIndexFile(this LogFileConfiguration config)
        {
            IFileHelper fileHelper = new FileHelper();
            var logIndex = new List<LogFileIndex>();
            try
            {
                
                if (!Directory.Exists(config.LogFolder))
                {
                    Logger.Warn("GetIndexFile: No Log Folder Found".AddString(
                        config.LogFolder
                        ));
                    //no Logfolder. do nothing
                    return logIndex;
                }
                if (!File.Exists(config.IndexFile))
                {
                    Logger.Info("GetIndexFile: {0} Not Found.".FormatString(
                        config.IndexFile
                        ));
                    config.SaveIndexFile(logIndex);
                }
                if (File.Exists(config.IndexFile))
                {
                    try
                    {
                        if (fileHelper.IsFileLocked(config.IndexFile))
                        {
                            Logger.Debug("GetIndexFile: Index File is lock.");
                            return logIndex; //May be other is updating Log. Skip 
                        }

                        // Get Current Log File Status.
                        logIndex = config.IndexFile.ReadJsonFile<List<LogFileIndex>>();
                    }
                    catch (Exception)
                    {
                        return logIndex;
                    }

                    //Get All Log Files and update to Index.
                    List<string> currentLogs = fileHelper.GetAllFiles(config.LogFolder,
                        config.LogFileFilter);
                    currentLogs = currentLogs.Except(
                        logIndex.Select(o => o.FileName)
                        ).ToList();
                    //Logger.Debug("GetIndexFile: currentLogs \n{0}".FormatString(currentLogs.ToJson(JsonFormatting.Indented)));

                    var inputIndex = new List<LogFileIndex>();
                    inputIndex.AddRange(currentLogs);
                    if (inputIndex.Any())
                        Logger.Debug(
                            "GetIndexFile: inputIndex \n{0}".FormatString(inputIndex.ToJson(JsonFormatting.Indented)));

                    //http://stackoverflow.com/questions/8749398/how-can-i-add-elements-from-one-collection-that-do-not-exist-in-a-second-collect

                    logIndex.AddRange(
                        inputIndex
                        );

                    //OperationStatus opStatus = 
                    config.SaveIndexFile(logIndex);
                }
            }
            catch (Exception exp)
            {
                Logger.Error("GetIndexFile: Error ", exp);
                return logIndex;
            }

            return logIndex;
        }

        #endregion
    }
}