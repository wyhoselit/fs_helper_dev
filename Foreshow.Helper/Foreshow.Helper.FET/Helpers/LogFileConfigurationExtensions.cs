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

        public static LogFileIndex GetCurrentIndex(this LogFileConfiguration config, string fileName)
        {
            return config.GetIndexFile().GetCurrentIndex(fileName);
        }
        public static OperationStatus AddOrUpdateCurrentFile(this LogFileConfiguration config
            , string currentFile
            , string newFileName
            , LogProcessState state
            , string message="")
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

        public static List<LogFileIndex> GetIndexFile(this LogFileConfiguration config)
        {
            IFileHelper fileHelper = new FileHelper();
            var logIndex = new List<LogFileIndex>();
            try
            {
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

                    OperationStatus opStatus = config.SaveIndexFile(logIndex);
                }
            }
            catch (Exception exp)
            {
                Logger.Error("GetIndexFile: Error ", exp);
                return logIndex;
            }

            return logIndex;
        }
    }
}