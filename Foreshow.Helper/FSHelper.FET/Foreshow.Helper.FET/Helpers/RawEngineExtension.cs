// --------------------------------------------------------------------------------------------------------------------
// <copyright file="RawEngineExtension.cs" company="">
//   
// </copyright>
// <summary>
//   The raw engine extension.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET.Helpers
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.IO;
    using System.Linq;
    using System.Reflection;

    using CsvHelper;

    using Foreshow.Helper.FET.Model;
    using Foreshow.Helper.Status.Model;
    using Foreshow.Helper.Status.Repository;
    using Foreshow.Helper.Status.Repository.Helper;

    using log4net;

    #endregion

    /// <summary>
    /// The raw engine extension.
    /// </summary>
    public static class RawEngineExtension
    {
        /// <summary>
        /// The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// The convert to data entry item values.
        /// </summary>
        /// <param name="trafficNodes">
        /// The traffic nodes.
        /// </param>
        /// <param name="config">
        /// The config.
        /// </param>
        /// <param name="methodFilter">
        /// The method filter.
        /// </param>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        public static List<DataEntryItemValue> ConvertToDataEntryItemValues(
            this TrafficNodes trafficNodes, 
            StatusServerConfiguration config, 
            string methodFilter = "")
        {
            var filter = new DataEntryItemInfo
                             {
                                 MethodName = methodFilter // "AddParams"
                             };
            IStatusRepository statusRepo = new StatusRepository(config);
            var dataEntryInfos =
                statusRepo.StatusServerConfiguration.ProfileDefinitions.ToDataEntryItemInfo().Filter(filter);
            var dataEntryValues = dataEntryInfos.ToDataEntryItemValues(trafficNodes);

            return dataEntryValues;
        }

        /// <summary>
        /// The to data entry item values.
        /// </summary>
        /// <param name="dataEntryInfos">
        /// The data entry infos.
        /// </param>
        /// <param name="trafficNodes">
        /// The traffic nodes.
        /// </param>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        public static List<DataEntryItemValue> ToDataEntryItemValues(
            this IList<DataEntryItemInfo> dataEntryInfos, 
            TrafficNodes trafficNodes)
        {
            var filter = new TrafficFilter { NetworkNodeIds = dataEntryInfos.GetAllNodeIds() };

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
                    Logger.Info("ToDataEntryItemValues: Cant found value for Path: " + dataValue.DataValue);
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

            if (!dataValues.Any())
            {
                Logger.Error(string.Empty.TraceMethod());
                Logger.Error(" have problem. # of Info {0} return nothing.".FormatString(dataEntryInfos.Count));
            }

            return dataValues;
        }

        /// <summary>
        /// The to log history.
        /// </summary>
        /// <param name="obj">
        /// The obj.
        /// </param>
        /// <returns>
        /// The <see cref="LogHistory"/>.
        /// </returns>
        public static LogHistory ToLogHistory(this object obj)
        {
            var logHistory = new LogHistory { Data = obj, RetrievalDateTime = DateTime.Now, };

            // Logger.Debug("ToLogHistory: Type{0}".FormatString(
            // obj.GetType().Name
            // ));
            switch (obj.GetType().Name)
            {
                case "TrafficNodes":
                    var trafficNodes = (TrafficNodes)obj;
                    logHistory.TimeRange = trafficNodes.DateRange;
                    logHistory.RetrievalDateTime = trafficNodes.Last().RetrievalDateTime;
                    break;
                case "LogStatusNodes":
                    var logStatusNodes = (LogStatusNodes)obj;
                    logHistory.TimeRange = logStatusNodes.DateRange;

                    break;
                case "FetSocketTraps":
                    var fetSocketTraps = (FetSocketTraps)obj;
                    logHistory.TimeRange = fetSocketTraps.DateRange;
                    break;

                case "FetSocketCounts":
                    var fetCounts = (FetSocketCounts)obj;
                    logHistory.TimeRange = fetCounts.DateRange;
                    break;
            }

            return logHistory;
        }

        /// <summary>
        /// The parse csv raw data.
        /// </summary>
        /// <param name="engine">
        /// The engine.
        /// </param>
        /// <param name="fileName">
        /// The file name.
        /// </param>
        /// <typeparam name="T">
        /// </typeparam>
        /// <returns>
        /// The <see cref="IEnumerable"/>.
        /// </returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// </exception>
        public static IEnumerable<T> ParseCsvRawData<T>(this RawAsyncEngine engine, string fileName)
        {
            var thisStopWatch = Stopwatch.StartNew();

            // Logger.Debug("ParseCsvRawData: {0}".FormatString(fileName));
            var logRawDataList = new List<T>();

            if (!File.Exists(fileName))
            {
                Logger.Warn(
                    "ParseCsvRawData(Type<{0}>): Raw Log File: {1} not Exists. ".FormatString(typeof(T).Name, fileName));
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

                    // reader.Configuration.SkipEmptyRecords = false;
                    switch (typeof(T).Name)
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

                    // Logger.Debug("ParseCsvRawData: number of Record #{0} in {1}".FormatString(
                    // records.Count,
                    // fileName
                    // ));
                    logRawDataList.AddRange(records);
                }
            }
            catch (Exception exp)
            {
                Logger.Error("ParseCsvRawData: Exception in Read {0} file.".FormatString(fileName), exp);
            }

            thisStopWatch.Stop();
            Logger.Debug(
                "ParseCsvRawData: {0} files have {1} rows.({2})".FormatString(
                    fileName, 
                    logRawDataList.Count, 
                    thisStopWatch.Elapsed.ToFriendlyDisplay()));
            return logRawDataList;
        }
    }
}