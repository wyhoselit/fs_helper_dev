using System;
using System.Collections.Generic;
using System.Linq;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FSHelper.Icinga.Model;
using FSHelper.Icinga.Repository.Helper;

namespace FSHelper.Icinga.Repository
{
    public partial class IcingaRepository
    {
        /// <summary>
        ///     The get performance raw views.
        /// </summary>
        /// <returns>
        ///     The <see cref="List" />.
        /// </returns>
        public List<IcingaServicePerformanceRawView> GetPerformanceRawViews()
        {
            return GetPerformanceRawViews(new IcingaServiceStateFilter());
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
        public List<IcingaServicePerformanceRawView> GetPerformanceRawViews(IcingaServiceStateFilter filter)
        {
            return GetPerformanceRawViews(new List<IcingaServiceStateFilter> {filter});
        }

        public List<IcingaServicePerformanceRawView> GetPerformanceRawViews(List<IcingaServiceStateFilter> filters)
        {
            return
                _cacheData.GetOrSet(
                    () =>
                    {
                        var queryTimer = DateRange.StartFrom(DateTime.Now);
                        
                        var filterdData = new IcingaServiceStateViews();
                        if (filters.Any())
                        {
                            foreach (var filter in filters)
                            {
                                filterdData.AddRange(GetServiceStateViews(filter));
                                //alldata = alldata.Filter(filter);
                            }
                        }
                        else
                        {
                            filterdData.AddRange(GetServiceStateViews());
                        }
                        
                        
                        //Logger.DebugFormat("Icinga GetPerformanceRawViews {0} Memory Cache Until: {1} ",
                        //     "Filter",
                        //    DateTime.Now.Add(_icingaConfiguration.CacheDatabaseTime)
                        //    );
                        var perfRawView = filterdData.ToPerformanceViews().ToPerformanceRawViews();
                        queryTimer.End = DateTime.Now;
                        RepoOperationStatus.Add($"# of Perf raw: {perfRawView.Count} [QueryTime:  {queryTimer}] ");
                        return perfRawView;
                    },
                    "GetPerformanceRawViews" + filters.ToJsonNullIgnore() + GetSqlConnectionString,
                    _icingaConfiguration.CacheDatabaseTime);
        }

        /// <summary>
        ///     The get performance views.
        /// </summary>
        /// <returns>
        ///     The <see cref="IcingaServicePerformanceViews" />.
        /// </returns>
        public IcingaServicePerformanceViews GetPerformanceViews()
        {
            return GetPerformanceViews(new IcingaServiceStateFilter());
        }

        /// <summary>
        ///     The get performance views.
        /// </summary>
        /// <param name="filter">
        ///     The filter.
        /// </param>
        /// <returns>
        ///     The <see cref="IcingaServicePerformanceViews" />.
        /// </returns>
        public IcingaServicePerformanceViews GetPerformanceViews(IcingaServiceStateFilter filter)
        {
            return GetPerformanceViews(new List<IcingaServiceStateFilter> {filter});
        }

        public IcingaServicePerformanceViews GetPerformanceViews(List<IcingaServiceStateFilter> filters)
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
                    //Logger.DebugFormat("Icinga GetPerformanceViews {0} Memory Cache Until: {1} ",
                    //         filters.ToJsonNullIgnore() + GetSqlConnectionString,
                    //        DateTime.Now.Add(_icingaConfiguration.CacheDatabaseTime)
                    //        );
                    var perfView = allData.ToPerformanceViews();

                    queryTimer.End = DateTime.Now;
                    RepoOperationStatus.Add($"# of Perf raw: {perfView.Count} [QueryTime:  {queryTimer}] ");

                    return perfView;
                },
                "GetPerformanceViews" + filters.ToJsonNullIgnore() + GetSqlConnectionString,
                _icingaConfiguration.CacheDatabaseTime);
        }

        public IcingaServicePerformanceViews GetAllPerformaceViewsFromSqLite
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
                        Logger.DebugFormat("Icinga GetAllPerformaceViewsFromSqLite {0} Sqlite Cache Until: {1} ",
                            _icingaConfiguration.Mysql.Server,
                            DateTime.Now.Add(_icingaConfiguration.CacheDatabaseTime)
                            );

                        var perfView = GetIcingaServicesFromSqLite().ToPerformanceViews();

                        queryTimer.End = DateTime.Now;
                        RepoOperationStatus.Add($"# of Perf raw: {perfView.Count} [QueryTime:  {queryTimer}] ");

                        return perfView;
                    },
                    GetType().FullName + GetSqlConnectionString,
                    _icingaConfiguration.CacheDatabaseTime);
            }
        }

        /// <summary>
        ///     Gets the get all performance data.
        /// </summary>
        public IcingaServicePerformanceViews GetAllPerformanceData
        {
            get
            {
                return _cacheData.GetOrSet(
                    () =>
                    {
                        var queryTimer = DateRange.StartFrom(DateTime.Now);
                        _dataChanged = false;
                        Logger.DebugFormat("Icinga GetAllPerformanceData {0} Memory Cache Until: {1} ",
                            _icingaConfiguration.Mysql.Server,
                            DateTime.Now.Add(_icingaConfiguration.CacheDatabaseTime)
                            );

                        var allPerf = GetIcingaServicesDataFromDb().ToPerformanceViews();

                        queryTimer.End = DateTime.Now;

                        RepoOperationStatus.Add($"# of Performance: {allPerf.Count} [QueryTime:  {queryTimer}] ");

                        return allPerf;
                        // var task = Task.Run(() =>
                        // this.GetIcingaServicesDataFromDbAsync()
                        // );
                        // return task.Result.ToPerformanceViews();
                    },
                    "GetAllPerformanceData" + GetSqlConnectionString,
                    _icingaConfiguration.CacheDatabaseTime,
                    _dataChanged);
            }
        }
    }
}