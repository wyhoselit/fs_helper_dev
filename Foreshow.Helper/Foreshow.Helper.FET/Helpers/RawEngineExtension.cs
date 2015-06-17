#region

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using CsvHelper;
using Foreshow.Helper.FET.Model;
using log4net;

#endregion

namespace Foreshow.Helper.FET.Helpers
{
    public static class RawEngineExtension
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);


        public static LogHistory ToLogHistory(this Object obj)
        {
            var logHistory = new LogHistory
            {
                Data = obj,
                RetrievalDateTime = DateTime.Now,
            };
//            Logger.Debug("ToLogHistory: Type{0}".FormatString(
//                obj.GetType().Name
//                ));
            switch (obj.GetType().Name)
            {
                case "TrafficNodes":
                    var trafficNodes = (TrafficNodes) obj;
                    logHistory.TimeRange = trafficNodes.DateRange;
                    logHistory.RetrievalDateTime = trafficNodes.Last().RetrievalDateTime;
                    break;
                case "LogStatusNodes":
                    var logStatusNodes = (LogStatusNodes) obj;
                    logHistory.TimeRange = logStatusNodes.DateRange;

                    break;
                case "FetSocketTraps":
                    var fetSocketTraps = (FetSocketTraps)obj;
                    logHistory.TimeRange = fetSocketTraps.DateRange;
                    break;
                    
               case "FetSocketCounts":
                    var fetCounts = (FetSocketCounts) obj;
                    logHistory.TimeRange = fetCounts.DateRange;
                    break;
            }

            return logHistory;
        }

        public static IEnumerable<T> ParseCsvRawData<T>(this RawAsyncEngine engine, string fileName)
        {
            var thisStopWatch = Stopwatch.StartNew();
//            Logger.Debug("ParseCsvRawData: {0}".FormatString(fileName));

            var logRawDataList = new List<T>();

            if (!File.Exists(fileName))
            {
                Logger.Warn("ParseCsvRawData(Type<{0}>): Raw Log File: {1} not Exists. "
                    .FormatString(
                        typeof (T).Name,
                        fileName));
                return logRawDataList;
            }
            try
            {
                using (var stream = File.OpenRead(fileName))
                using (var reader = new CsvReader(new StreamReader(stream)))
                {
                    reader.Configuration.IgnoreReadingExceptions = true;
                    reader.Configuration.Delimiter = engine.Configuration.Delimiter;
                    if (engine.Configuration.HasHeaderRecord.IsNotNull())
                    {
                        reader.Configuration.HasHeaderRecord = engine.Configuration.HasHeaderRecord;
                    }
                    //reader.Configuration.SkipEmptyRecords = false;
                    switch (typeof (T).Name)
                    {
                        
                        case "TrafficLogRawFormat":
                            reader.Configuration.RegisterClassMap<TrafficRawDataMap>();
                            break;
                        case "TrafficNode":
                            reader.Configuration.RegisterClassMap<TrafficNodeDataMap>();
                            break;
                        case "LogStatusRawFormat":
                            reader.Configuration.RegisterClassMap<LogStatusRawDataMap>();
                            break;
                        case "LogStatusNode":
                            reader.Configuration.RegisterClassMap<LogStatusDataMap>();
                            break;
                        case "FetSocketTrap":
                        case "FetSocketTraps":
                            reader.Configuration.RegisterClassMap<FetSocketTrapDataMap>();
                            break;
                        case "FetSocketCount":
                        case "FetSocketCounts":
                            reader.Configuration.RegisterClassMap<FetSocketCountDataMap>();
                            break;
                        default:
                            throw new ArgumentOutOfRangeException();
                    }

                    var records = reader.GetRecords<T>().ToList();
//                    Logger.Debug("ParseCsvRawData: number of Record #{0} in {1}".FormatString(
//                        records.Count,
//                        fileName
//                        ));
                    logRawDataList.AddRange(records);
                }
            }
            catch (Exception exp)
            {
                Logger.Error("ParseCsvRawData: Exception in Read {0} file.".FormatString(
                    fileName
                    ), exp);
            }
            thisStopWatch.Stop();
            Logger.Debug("ParseCsvRawData: {0} files have {1} rows.({2})".FormatString(fileName,
                logRawDataList.Count
                , thisStopWatch.Elapsed.ToFriendlyDisplay()
                )
                );
            return logRawDataList;
        }
    }
}