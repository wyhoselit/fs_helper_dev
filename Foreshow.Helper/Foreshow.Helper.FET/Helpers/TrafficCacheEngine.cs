using System;
using System.IO;
using Foreshow.Helper.FET.Model;
using Foreshow.Helper.Model;
using Foreshow.Helper.Windows;
using log4net;

namespace Foreshow.Helper.FET.Helpers
{
    public static class TrafficCacheEngine
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof (TrafficCacheEngine));
        private static LogFileConfiguration _configuration;

        public static TrafficNodeHistory GetCacheFile(this TrafficEngine traffic, string fileName)
        {
            var trafficNodeHistory = new TrafficNodeHistory();
            try
            {
                if (File.Exists(fileName))
                {
                    trafficNodeHistory = ObjectExtensions.ReadFromBinaryFile<TrafficNodeHistory>(fileName);
                    Logger.Info("GetCacheFile: {0} cache Info:\n {1} ".FormatString(
                        fileName,
                        trafficNodeHistory.Summary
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

        public static OperationStatus SaveCacheHistoryFile(this TrafficEngine engine, TrafficNodes trafficNotes)
        {
            TrafficNodeHistory trafficNotesHistory = trafficNotes.ToTrafficNoteHistory();
            string historyFilename = Path.Combine(
                engine.Configuration.HistoryFolder,
                trafficNotesHistory.FileName
                );
            return SaveCacheFile(trafficNotesHistory, historyFilename);
        }

        public static OperationStatus SaveCacheHistoryFile(this TrafficEngine engine,
            TrafficNodeHistory trafficNotesHistory)
        {
            string historyFilename = Path.Combine(
                engine.Configuration.HistoryFolder,
                trafficNotesHistory.FileName
                );
            return SaveCacheFile(trafficNotesHistory, historyFilename);
        }

        //private static OperationStatus SaveCacheFile(TrafficNodeHistory trafficNotesHistory)
        //{
        //    return SaveCacheFile(trafficNotesHistory, trafficNotesHistory.FileName);
        //}

        private static OperationStatus SaveCacheFile(TrafficNodeHistory trafficNotesHistory, string fileName)
        {
            var opStatus = new OperationStatus {Status = true};
            try
            {
                if (File.Exists(fileName))
                {
                    Logger.Info("SaveCacheFile: {0} history cache files already exist and delete it.".FormatString(
                        fileName));
                    File.Delete(fileName);
                }
                ObjectExtensions.WriteToBinaryFile(fileName, trafficNotesHistory);

                Logger.Info("SaveCacheFile: {0} history Saved. Info:\n {1} ".FormatString(
                    fileName,
                    trafficNotesHistory.Summary
                    ));

                //Logger.Warn("cache File: {0} no found".FormatString(fileName));
                opStatus.Message = "Already save history Data.";
                return opStatus;
            }
            catch (Exception exp)
            {
                Logger.Error("SaveCacheFile: Save History file error {0} Error.".FormatString(fileName), exp);
                return OperationStatus.CreateFromException("Save History file error {0} Error.".FormatString(fileName),
                    exp);
            }
        }

        public static OperationStatus SaveCacheTrafficNotes(this TrafficEngine engine, TrafficNodeHistory nodeHistory)
        {
            _configuration = engine.Configuration;
            return SaveCacheTrafficNotes(nodeHistory);
        }

        private static OperationStatus SaveCacheTrafficNotes(TrafficNodeHistory nodeHistory)
        {
            try
            {
                IFileHelper fileHelper = new FileHelper();
                var opStatus = new OperationStatus {Status = true};
                //serialize

                if (nodeHistory.TrafficNodes.Count > 0)
                {
                    string tempCache = Path.GetTempFileName();
                    Logger.Debug("SaveCacheTrafficNotes: Cache Temp file: {0}".FormatString(tempCache));
                    OperationStatus saveStatus = SaveCacheFile(nodeHistory, tempCache);

                    if (saveStatus.Status)
                    {
                        OperationStatus moveFile = fileHelper.MoveFile(tempCache, _configuration.CacheName);
                        if (moveFile.Status)
                        {
                            Logger.Info("SaveCacheTrafficNotes: CacheFile update with this Traffice Data\n{0}".FormatString(
                                nodeHistory.Summary
                                ));
                        }
                        else
                        {
                            Logger.Error("SaveCacheTrafficNotes: Cannot update Cache File. Error Message: {0}\n {1}".FormatString(
                                moveFile.Message,
                                moveFile.ExceptionMessage
                                ));
                        }
                    }
                    //need to clean backup??
                    //new TrafficFolderManageEngine(_configuration).CleanBackupFolder();
                }
                else
                {
                    Logger.Error("SaveCacheTrafficNotes: Current Traffic Node have no Data. {0}".FormatString(
                        nodeHistory.Summary
                        ));
                }

                return opStatus;
            }
            catch (Exception exp)
            {
                //Logger.Error("SaveCacheTrafficNotes: Error SaveTrafficNotes ", exp);
                return OperationStatus.CreateFromException("SaveCacheTrafficNotes: Error SaveTrafficNotes ", exp);
            }
        }
    }
}