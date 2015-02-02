using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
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
        public delegate void Func();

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
                    Logger.Debug("No New log File in Folder [{0}] to update.".FormatString(
                        _configuration.LogFolder
                        ));
                }
                else
                {
                    foreach (string currentLog in currentLogs)
                    {
                        Logger.Debug("Try to parse {0}".FormatString(currentLog));

                        TrafficNodes nodeData = ParseTrafficLog(currentLog);

                        if (nodeData.Count > 0)
                        {
                            allTrafficLog.Add(nodeData);
                        }
                    }
                }
            }
            catch (Exception exp)
            {
                Logger.Error("Error in UpdateTrafficFromRaw", exp);
            }

            return allTrafficLog;
        }

        private static TrafficNodes ParseTrafficLog(string currentLog)
        {
            var trafficNote = new TrafficNodes();
            Stopwatch thisTimer = Stopwatch.StartNew();
            IFileHelper fileHelper = new FileHelper();
            string lockFile = currentLog + ".lock";
            try
            {
                if (!File.Exists(currentLog))
                {
                    Logger.Warn("Raw Log File: {0} not Exists. ".FormatString(currentLog));
                    thisTimer.Stop();
                    return trafficNote;
                }

                OperationStatus moveOpStatus = fileHelper.MoveFile(currentLog, lockFile);
                if (!moveOpStatus.Status)
                {
                    Logger.Error("Cannot lock file {0}".FormatString(currentLog));
                    //return moveOpStatus;
                    lockFile = currentLog;
                }

                TrafficNodes trafficeData = GetTrafficNodesById(lockFile);

                Logger.Debug("{0} File Info \n {1}".FormatString(
                    lockFile,
                    trafficeData.Infomation
                    ));

                string successFileName = lockFile.GetFileName().Replace(".lock", ".success");
                string successFile = Path.Combine(_configuration.LogFolder, successFileName);
                fileHelper.MoveFile(lockFile, successFile);

                var historyEngine = new TrafficHistoryEngine(_configuration);

                historyEngine.SaveTrafficHistory(trafficeData, successFile);
            }
            catch (Exception exp)
            {
                string errorFile = lockFile.GetFileName().Replace(".lock", ".err");

                string backupFile = Path.Combine(_configuration.BackupFolder, errorFile);
                OperationStatus moveFile = fileHelper.MoveFile(lockFile, backupFile);

                Logger.Error("Error Parsing File {0} ".FormatString(lockFile), exp);
            }
            thisTimer.Stop();
            Logger.Debug("Parsing Log File {0} span: {1}".FormatString(
                currentLog,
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

            var logRawDataList = new List<TrafficLogRawFormat>();

            try
            {
                using (FileStream stream = File.OpenRead(fileName))
                using (var reader = new CsvReader(new StreamReader(stream)))
                {
                    reader.Configuration.RegisterClassMap<TrafficRawDataMap>();
                    IEnumerable<TrafficLogRawFormat> records = reader.GetRecords<TrafficLogRawFormat>();
                    logRawDataList.AddRange(records);
                }
            }
            catch (Exception exp)
            {
                Logger.Error("Exception in Read {0} file.".FormatString(
                    fileName
                    ), exp);
                logRawDataList.Add(
                    new TrafficLogRawFormat
                    {
                        Id = "-1",
                        Group = "Problem Parsing Log File. {0}".FormatString(
                            exp.Message
                            ),
                    }
                    );
            }
            opStatus.Stopwatch.Stop();
            Logger.Debug("{0} file span: {1} convert to RawFormat".FormatString(
                fileName,
                opStatus.Stopwatch.Elapsed.ToFriendlyDisplay()
                ));
            Logger.Info("{0} files have {1} rows.".FormatString(fileName,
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