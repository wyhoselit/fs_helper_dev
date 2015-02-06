using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CsvHelper;
using Foreshow.Helper.FET.Model;
using Foreshow.Helper.Model;
using Foreshow.Helper.Windows;
using log4net;

namespace Foreshow.Helper.FET.Helpers
{
    //http://www.codeproject.com/Articles/24948/Three-Ways-To-Extend-A-Class
    public static class TrafficRawEngine
    {
        
        #region Update Log Files

        public static List<TrafficNodes> UpdateTrafficFromRaw(this TrafficEngine engine)
        {
            var allTrafficLog = new List<TrafficNodes>();
            _configuration = engine.Configuration;
            _engine = engine;
            try
            {
                IFileHelper fileHelper = new FileHelper();
                List<string> currentLogs = fileHelper.GetAllFiles(_configuration.LogFolder, _configuration.LogFileFilter);

                if (currentLogs.Count == 0)
                {
                    Logger.Debug("UpdateTrafficFromRaw: No New log File in Folder [{0}] to update.".FormatString(
                        _configuration.LogFolder
                        ));
                    return allTrafficLog;
                }
                //Lock File
                var lockFiles = new List<string>();

                foreach (string currentLog in currentLogs)
                {
                    Logger.Debug("UpdateTrafficFromRaw: currentLog {0} File will be lock.".FormatString(currentLog));

                    string lockFile = currentLog + ".lock";
                    OperationStatus mvStatus = fileHelper.MoveFile(currentLog, lockFile, 10);
                    if (mvStatus.Status)
                    {
                        lockFiles.Add(lockFile);
                    }
                    else
                    {
                        Logger.Warn("UpdateTrafficFromRaw: Cannot Lock {0} File.".FormatString(currentLog));
                    }
                }
                foreach (string lockFile in lockFiles)
                {
                    Logger.Debug("UpdateTrafficFromRaw: Try to parse {0}".FormatString(lockFile));

                    TrafficNodes nodesData = ParseTrafficLog(lockFile);
                    //var nodesData = await ParseTrafficLogAsync(lockFile);

                    if (nodesData.Count > 0)
                    {
                        allTrafficLog.Add(nodesData);
                    }
                }
            }
            catch (Exception exp)
            {
                Logger.Error("UpdateTrafficFromRaw: Exception Error", exp);
            }

            return allTrafficLog;
        }


        public static async Task<TrafficNodes> ParseTrafficLogAsync(this TrafficEngine engine, string lockFile)
        {
            return TrafficRawEngine.ParseTrafficLog(lockFile);
        }

        private static TrafficNodes ParseTrafficLog(string lockFile)
        {
            var trafficNote = new TrafficNodes();
            Stopwatch thisTimer = Stopwatch.StartNew();
            IFileHelper fileHelper = new FileHelper();
            try
            {
                if (!File.Exists(lockFile))
                {
                    Logger.Warn("ParseTrafficLog: Raw Log File: {0} not Exists. "
                        .FormatString(lockFile));
                    thisTimer.Stop();
                    return trafficNote;
                }
                if (File.Exists(lockFile))
                {
                    trafficNote = GetTrafficNodesById(lockFile);

                    if (trafficNote.Any())
                    {
                        Logger.Debug("ParseTrafficLog: {0} File Info \n {1}".FormatString(
                            lockFile,
                            trafficNote.Infomation
                            ));
                        string successFileName = lockFile.GetFileName().Replace(".lock", ".success");

                        string successFile = Path.Combine(_configuration.LogFolder, successFileName);

                        fileHelper.MoveFile(lockFile, successFile, 10);

                        var historyEngine = new TrafficHistoryEngine(_configuration);

                        historyEngine.SaveTrafficHistory(trafficNote, successFile);
                    }
                    else
                    {
                        Logger.Warn("ParseTrafficLog: {0} File is Empty Row?".FormatString(
                            lockFile
                            ));
                        string errFileName = lockFile.GetFileName().Replace(".lock", ".err");

                        string errFile = Path.Combine(_configuration.LogFolder, errFileName);

                        fileHelper.MoveFile(lockFile, errFile, 10);
                    }
                }
            }
            catch (Exception exp)
            {
                string errorFile = lockFile.GetFileName().Replace(".lock", ".err");

                string backupFile = Path.Combine(_configuration.BackupFolder, errorFile);
                fileHelper.MoveFile(lockFile, backupFile);

                Logger.Error("ParseTrafficLog: Error Parsing File {0} ".FormatString(lockFile), exp);
            }
            thisTimer.Stop();
            Logger.Debug("ParseTrafficLog: Parsing Log File {0} span: {1}".FormatString(
                lockFile,
                thisTimer.Elapsed.ToFriendlyDisplay()
                ));

            return trafficNote;
        }

        #endregion Update Log Files

        #region RawToTrafficNode

        private static TrafficNodes GetTrafficNodesById(string file)
        {
            List<TrafficLogRawFormat> rawData = GetLogRawData(file);
            TrafficNodes networkNode = rawData.ToTrafficNodeById();
            return networkNode;
        }

        public static TrafficNodes GetTrafficNodesById(this TrafficEngine engine, string file)
        {
            _engine = engine;
            return GetTrafficNodesById(file);
        }

        private static TrafficNodes GetTrafficRawNodes(string file)
        {
            List<TrafficLogRawFormat> rawData = GetLogRawData(file);
            TrafficNodes networkNode = rawData.ToTrafficRawNodes();

            return networkNode;
        }

        public static TrafficNodes GetTrafficRawNodes(this TrafficEngine engine, string file)
        {
            return GetTrafficRawNodes(file);
        }

        private static List<TrafficLogRawFormat> GetLogRawData(string fileName)
        {
            var opStatus = new OperationStatus {Status = true};
            opStatus.Stopwatch.Start();
            Logger.Debug("GetLogRawData: {0}".FormatString(fileName));

            var logRawDataList = new List<TrafficLogRawFormat>();

            try
            {
                using (FileStream stream = File.OpenRead(fileName))
                using (var reader = new CsvReader(new StreamReader(stream)))
                {
                    reader.Configuration.RegisterClassMap<TrafficRawDataMap>();
                    IEnumerable<TrafficLogRawFormat> records = reader.GetRecords<TrafficLogRawFormat>().ToList();
                    Logger.Debug("GetLogRawData: {0} have {1} records".FormatString(fileName, records.Count()));
                    logRawDataList.AddRange(records);
                }
            }
            catch (Exception exp)
            {
                Logger.Error("Exception in Read {0} file.".FormatString(
                    fileName
                    ), exp);
            }
            opStatus.Stopwatch.Stop();
            Logger.Debug("GetLogRawData: {0} file span: {1} convert to RawFormat".FormatString(
                fileName,
                opStatus.Stopwatch.Elapsed.ToFriendlyDisplay()
                ));
            Logger.Info("GetLogRawData: {0} files have {1} rows.".FormatString(fileName,
                logRawDataList.Count
                )
                );
            return logRawDataList;
        }

        #endregion RawToTrafficNode

        private static readonly ILog Logger = LogManager.GetLogger(typeof (TrafficEngine));
        private static LogFileConfiguration _configuration;
        private static TrafficEngine _engine;
    }
}