using System;
using System.Collections.Generic;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FSHelper.Nagios.Model;
using FSHelper.Nagios.Repository.Helper;

namespace FSHelper.Nagios.Repository
{
    public partial class NagiosRepository
    {
        /// <summary>
        ///     The get performance raw views.
        /// </summary>
        /// <returns>
        ///     The <see cref="List" />.
        /// </returns>
        public List<NagiosServicePerformanceRawView> GetPerformanceRawViews()
        {
            return GetPerformanceRawViews(new NagiosServiceStateFilter());
        }

        /// <summary>
        ///     The get performance raw views.
        /// </summary>
        /// <param name="filter">
        ///     The filter.
        /// </param>
        /// <returns>
        ///     The <see cref="List" />.
        /// </returns>
        public List<NagiosServicePerformanceRawView> GetPerformanceRawViews(NagiosServiceStateFilter filter)
        {
            return GetPerformanceRawViews(new List<NagiosServiceStateFilter> {filter});
        }

        public List<NagiosServicePerformanceRawView> GetPerformanceRawViews(List<NagiosServiceStateFilter> filters)
        {
            return
                _cacheData.GetOrSet(
                    () =>
                    {
                        var queryTimer = DateRange.StartFrom(DateTime.Now);
                        var alldata = GetAllServiceData;

                        foreach (var filter in filters)
                        {
                            alldata = alldata.Filter(filter);
                        }
                        //Logger.DebugFormat("Nagios GetPerformanceRawViews {0} Memory Cache Until: {1} ",
                        //     "Filter",
                        //    DateTime.Now.Add(_nagiosConfiguration.CacheDatabaseTime)
                        //    );
                        var perfRawView =  alldata.ToPerformanceViews().ToPerformanceRawViews();
                        queryTimer.End = DateTime.Now;
                        _repoOperationStatus.Add($"# of Perf raw: {perfRawView.Count} [QueryTime:  {queryTimer}] ");
                        return perfRawView;
                    },
                    "GetPerformanceRawViews" + filters.ToJsonNullIgnore() + GetSqlConnectionString,
                    _nagiosConfiguration.CacheDatabaseTime);
        }

        /// <summary>
        ///     The get performance views.
        /// </summary>
        /// <returns>
        ///     The <see cref="NagiosServicePerformanceViews" />.
        /// </returns>
        public NagiosServicePerformanceViews GetPerformanceViews()
        {
            return GetPerformanceViews(new NagiosServiceStateFilter());
        }

        /// <summary>
        ///     The get performance views.
        /// </summary>
        /// <param name="filter">
        ///     The filter.
        /// </param>
        /// <returns>
        ///     The <see cref="NagiosServicePerformanceViews" />.
        /// </returns>
        public NagiosServicePerformanceViews GetPerformanceViews(NagiosServiceStateFilter filter)
        {
            return GetPerformanceViews(new List<NagiosServiceStateFilter> {filter});
        }

        public NagiosServicePerformanceViews GetPerformanceViews(List<NagiosServiceStateFilter> filters)
        {
            return _cacheData.GetOrSet(
                () =>
                {
                    var queryTimer = DateRange.StartFrom(DateTime.Now);
                    var allData = GetAllServiceData;
                    foreach (var filter in filters)
                    {
                        allData = allData.Filter(filter);
                    }
                    //Logger.DebugFormat("Nagios GetPerformanceViews {0} Memory Cache Until: {1} ",
                    //         filters.ToJsonNullIgnore() + GetSqlConnectionString,
                    //        DateTime.Now.Add(_nagiosConfiguration.CacheDatabaseTime)
                    //        );
                    var perfView = allData.ToPerformanceViews();

                    queryTimer.End = DateTime.Now;
                    _repoOperationStatus.Add($"# of Perf raw: {perfView.Count} [QueryTime:  {queryTimer}] ");

                    return perfView;
                },
                "GetPerformanceViews" + filters.ToJsonNullIgnore() + GetSqlConnectionString,
                _nagiosConfiguration.CacheDatabaseTime);
        }

        public NagiosServicePerformanceViews GetAllPerformaceViewsFromSqLite
        {
            get
            {
                return _sqLiteCache.GetOrSet(
                    () =>
                    {
                        var queryTimer = DateRange.StartFrom(DateTime.Now);
                        _dataChanged = true;
                        //Reset MemoryCache. 
                        _cacheData.CleanCache();
                        Logger.DebugFormat("Nagios GetAllPerformaceViewsFromSqLite {0} Sqlite Cache Until: {1} ",
                            _nagiosConfiguration.Mysql.Server,
                            DateTime.Now.Add(_nagiosConfiguration.CacheDatabaseTime)
                            );

                        var perfView = GetNagiosServicesFromSqLite().ToPerformanceViews();

                        queryTimer.End = DateTime.Now;
                        _repoOperationStatus.Add($"# of Perf raw: {perfView.Count} [QueryTime:  {queryTimer}] ");

                        return perfView;

                    },
                    GetType().FullName + GetSqlConnectionString,
                    _nagiosConfiguration.CacheDatabaseTime);
            }
        }

        /// <summary>
        ///     Gets the get all performance data.
        /// </summary>
        public NagiosServicePerformanceViews GetAllPerformanceData
        {
            get
            {
                return _cacheData.GetOrSet(
                    () =>
                    {
                        var queryTimer = DateRange.StartFrom(DateTime.Now);
                        _dataChanged = false;
                        Logger.DebugFormat("Nagios GetAllPerformanceData {0} Memory Cache Until: {1} ",
                            _nagiosConfiguration.Mysql.Server,
                            DateTime.Now.Add(_nagiosConfiguration.CacheDatabaseTime)
                            );

                        var allPerf =  GetNagiosServicesDataFromDb().ToPerformanceViews();

                        queryTimer.End = DateTime.Now;

                        _repoOperationStatus.Add(
                            $"# of Performance: {allPerf.Count} [QueryTime:  {queryTimer}] ");

                        return allPerf;
                        // var task = Task.Run(() =>
                        // this.GetNagiosServicesDataFromDbAsync()
                        // );
                        // return task.Result.ToPerformanceViews();
                    },
                    "GetAllPerformanceData" + GetSqlConnectionString,
                    _nagiosConfiguration.CacheDatabaseTime,
                    _dataChanged);
            }
        }
    }
}