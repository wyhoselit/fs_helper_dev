// --------------------------------------------------------------------------------------------------------------------
// <copyright file="NagiosRepository.cs" company="Foreshow">
//   
// </copyright>
// <summary>
//   The nagios repository.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Common;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using Foreshow.Helper.Repository;
using FSHelper.Nagios.Model;
using FSHelper.Nagios.Repository.Helper;
using FSHelper.Repo.SqLite;
using log4net;
using MySql.Data.Entity;

namespace FSHelper.Nagios.Repository
{
    #region

    

    #endregion

    /// <summary>
    ///     The nagios repository.
    /// </summary>
    public class NagiosRepository : RepositoryBase<NagiosDbContext>, INagiosRepository
    {
        private OperationStatus _repoOperationStatus = new OperationStatus { Status = true };

        public OperationStatus RepoOperationStatus => _repoOperationStatus;

        /// <summary>
        ///     The _nagios configuration.
        /// </summary>
        private static NagiosConfiguration _nagiosConfiguration;

        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        ///     The _cache data.
        /// </summary>
        private readonly ICache _cacheData = new InMemoryCache(MethodBase.GetCurrentMethod().Name);

        /// <summary>
        ///     The _sql lite cache.
        /// </summary>
        private readonly ISqLiteCacheRepository _sqLiteCache;

        private bool _dataChanged;

        /// <summary>
        ///     Initializes a new instance of the <see cref="NagiosRepository" /> class.
        /// </summary>
        /// <param name="nagiosConfiguration">
        ///     The nagios configuration.
        /// </param>
        /// <exception cref="ArgumentException">
        /// </exception>
        public NagiosRepository(NagiosConfiguration nagiosConfiguration)
        {
            if (nagiosConfiguration.IsNull())
            {
                Logger.Error("NagiosRepository: configuration is null.");
                throw new ArgumentException("Configuration is not defined.");
            }

            _nagiosConfiguration = nagiosConfiguration;

            //Logger.Debug("Renew NagiosRepository. NagiosConfiguration.".Add(_nagiosConfiguration.ToJsonNullIgnore()));

            _sqLiteCache = new SqLiteCacheRepository(_nagiosConfiguration.NagiosCachePath);
            _sqLiteCache.SqLiteConfiguration.CacheDbTimeSpan = _nagiosConfiguration.CacheDatabaseTime;
            DataContext.ChangeConnectionString(_nagiosConfiguration.Mysql.ToConnectionString());
            _nagiosConfiguration.PropertyChanged += _nagiosConfiguration_PropertyChanged;
        }

        /// <summary>
        ///     Gets the get sql connection string.
        /// </summary>
        public string GetSqlConnectionString
        {
            get { return _nagiosConfiguration.Mysql.ToConnectionString(); }
        }

        //public static DbConnection GetDbConnection
        //{
        //    get
        //    {
        //        var connectionFactory = new MySqlConnectionFactory();
        //        return connectionFactory.CreateConnection(_nagiosConfiguration.Mysql.ToConnectionString());
        //    }
        //}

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
                        var alldata = GetAllServiceData;

                        foreach (var filter in filters)
                        {
                            alldata = alldata.Filter(filter);
                        }
                        //Logger.DebugFormat("Nagios GetPerformanceRawViews {0} Memory Cache Until: {1} ",
                        //     "Filter",
                        //    DateTime.Now.Add(_nagiosConfiguration.CacheDatabaseTime)
                        //    );
                        return alldata.ToPerformanceViews().ToPerformanceRawViews();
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
                    var allData = GetAllServiceData;
                    foreach (var filter in filters)
                    {
                        allData = allData.Filter(filter);
                    }
                    //Logger.DebugFormat("Nagios GetPerformanceViews {0} Memory Cache Until: {1} ",
                    //         filters.ToJsonNullIgnore() + GetSqlConnectionString,
                    //        DateTime.Now.Add(_nagiosConfiguration.CacheDatabaseTime)
                    //        );
                    return allData.ToPerformanceViews();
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
                        _dataChanged = true;
                        //Reset MemoryCache. 
                        _cacheData.CleanCache();
                        Logger.DebugFormat("Nagios GetAllPerformaceViewsFromSqLite {0} Sqlite Cache Until: {1} ",
                            _nagiosConfiguration.Mysql.Server,
                            DateTime.Now.Add(_nagiosConfiguration.CacheDatabaseTime)
                            );

                        return GetNagiosServicesFromSqLite().ToPerformanceViews();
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
                        _dataChanged = false;
                        Logger.DebugFormat("Nagios GetAllPerformanceData {0} Memory Cache Until: {1} ",
                            _nagiosConfiguration.Mysql.Server,
                            DateTime.Now.Add(_nagiosConfiguration.CacheDatabaseTime)
                            );

                        return GetNagiosServicesDataFromDb().ToPerformanceViews();
                        // var task = Task.Run(() =>
                        // this.GetNagiosServicesDataFromDbAsync()
                        // );
                        // return task.Result.ToPerformanceViews();
                    },
                    "GetAllPerformanceData"+ GetSqlConnectionString,
                    _nagiosConfiguration.CacheDatabaseTime,
                    _dataChanged);
            }
        }

        /// <summary>
        ///     The get service state views.
        /// </summary>
        /// <returns>
        ///     The <see cref="NagiosServiceStateViews" />.
        /// </returns>
        public NagiosServiceStateViews GetServiceStateViews()
        {
            return GetServiceStateViews(new NagiosServiceStateFilter());
        }

        /// <summary>
        ///     The get service state views.
        /// </summary>
        /// <param name="filter">
        ///     The filter.
        /// </param>
        /// <returns>
        ///     The <see cref="NagiosServiceStateViews" />.
        /// </returns>
        public NagiosServiceStateViews GetServiceStateViews(NagiosServiceStateFilter filter)
        {
            return GetServiceStateViews(new List<NagiosServiceStateFilter> {filter});
        }

        public NagiosServiceStateViews GetServiceStateViews(List<NagiosServiceStateFilter> filters)
        {
            return _cacheData.GetOrSet(
                () =>
                {
                    var allData = GetAllServiceData;
                    foreach (var filter in filters)
                    {
                        allData = allData.Filter(filter);
                    }
                    //Logger.DebugFormat("Nagios GetServiceStateViews {0} Memory Cache Until: {1} ",
                    //         this.GetType().FullName + filters.ToJsonNullIgnore() + GetSqlConnectionString,
                    //        DateTime.Now.Add(_nagiosConfiguration.CacheDatabaseTime)
                    //        );

                    return allData;
                },
                "GetServiceStateViews" + filters.ToJsonNullIgnore() + GetSqlConnectionString,
                _nagiosConfiguration.CacheDatabaseTime);
        }

        /// <summary>
        ///     Gets the get all service data.
        /// </summary>
        public NagiosServiceStateViews GetAllServiceData
        {
            get
            {
                return _cacheData.GetOrSet(
                    () =>
                    {
                        Logger.DebugFormat("Nagios GetAllServiceData {0} Memory Cache Until: {1} ",
                            _nagiosConfiguration.Mysql.Server,
                            DateTime.Now.Add(_nagiosConfiguration.CacheDatabaseTime)
                            );

                        return GetNagiosServicesDataFromDb();

                        // var task = Task.Run(() =>

                        // );
                        // return task.Result;
                    },
                    "GetAllServiceData"+ GetSqlConnectionString,
                    _nagiosConfiguration.CacheDatabaseTime);
            }
        }

        /// <summary>
        ///     The get nagios services data from db async.
        /// </summary>
        /// <returns>
        ///     The <see cref="Task" />.
        /// </returns>
        /// <summary>
        ///     Get NagiosServices From SqLite Cache
        /// </summary>
        /// <returns>NagiosServiceStateViews</returns>
        public NagiosServiceStateViews GetNagiosServicesFromSqLite()
        {
            return _sqLiteCache.GetOrSet(() =>
            {
                Logger.DebugFormat("Nagios GetAllServiceData {0} Sqlite Cache Until: {1} ",
                    _nagiosConfiguration.Mysql.Server,
                    DateTime.Now.Add(_nagiosConfiguration.CacheDatabaseTime)
                    );
                return GetNagiosServicesDataFromDb();
            }
                ,
                GetType().FullName + GetSqlConnectionString,
                _nagiosConfiguration.CacheDatabaseTime);
        }

        /// <summary>
        ///     The get nagios services data from db.
        /// </summary>
        /// <returns>
        ///     The <see cref="NagiosServiceStateViews" />.
        /// </returns>
        public NagiosServiceStateViews GetNagiosServicesDataFromDb()
        {
            var serviceStateViewData = GetNagiosServiceData();
            if (!serviceStateViewData.Status)
            {
                return null;
            }
            var serviceStateViewList = serviceStateViewData.Data as List<NagiosServiceStateView>;

            return serviceStateViewList.ToNagiosServices();
        }

        public OperationStatus DbConnectionStatus
        {
            get
            {
                var nagiosData = GetNagiosServiceData();
                if (nagiosData.Status)
                {
                    nagiosData.Data = (nagiosData.Data as List<NagiosServiceStateView>).Count;
                }
                return nagiosData;
            }
        }

        public OperationStatus GetDatabaseStatus
        {
            get
            {
                var opStatus = new OperationStatus {Status = true};
                opStatus.Data =
                    new
                    {
                        StatusCount = 0,
                        PerformanceCount = 0
                    }.ToExpando();

                try
                {
                    opStatus.Data =
                        new
                        {
                            StatusCount = GetServiceStateViews().Count,
                            PerformanceCount = GetPerformanceRawViews().Count
                        }.ToExpando();

                    return opStatus;
                }
                catch (Exception ex)
                {
                    opStatus.Status = false;
                    opStatus.Message = "Cannot Get Nagios Data.";
                    opStatus.ExceptionMessage = ex.Message;
                    return opStatus;
                }
            }
        }

        public virtual string AssemblyFileVersion
        {
            get { return FileVersionInfo.GetVersionInfo(Assembly.GetExecutingAssembly().Location).FileVersion; }
        }

        public NagiosConfiguration NagiosConfiguration
        {
            get { return _nagiosConfiguration; }
        }

        public OperationStatus GetNagiosServiceData()
        {
            return
                _cacheData.GetOrSet(
                    () =>
                    {
                        try
                        {
                            var opStatus = new OperationStatus {Status = true};
                            var context = DataContext;

                            // http://www.dotnet-tricks.com/Tutorial/linq/UXPF181012-SQL-Joins-with-C
                            var serviceStateViewList = (from services in context.NagiosServices
                                join serviceStatus in context.NagiousServiceStatus on
                                    services.ServiceObjectId equals
                                    serviceStatus.ServiceObjectId
                                join host in context.NagiosHosts on services.HostObjectId
                                    equals host.HostObjectId
                                join hostgroupMember in context.NagiosHostgroupMembers on
                                    host.HostObjectId equals hostgroupMember.HostObjectId
                                join hostGroup in context.NagiosHostGroups on
                                    hostgroupMember.HostGroupId equals hostGroup.HostgroupId
                                select
                                    new NagiosServiceStateView
                                    {
                                        HostGroup =
                                            hostGroup.GroupAlias,
                                        HostAddress =
                                            host.HostAddress,
                                        HostAlias =
                                            host.HostAlias,
                                        HostDisplayName =
                                            host.HostDisplayName,
                                        ServiceCurrentState =
                                            serviceStatus
                                                .CurrentState,
                                        ServiceDisplayName =
                                            services
                                                .ServiceDisplayName,
                                        ServicePerfData =
                                            serviceStatus
                                                .Perfdata,
                                        ServiceOutput =
                                            serviceStatus.Output,
                                        StatusUpdateTime =
                                            serviceStatus
                                                .StatusUpdateTime
                                    })
                                .ToList();

                            opStatus.Data = serviceStateViewList;
                            opStatus.Message = "Get data From Mysql . #" + serviceStateViewList.Count;
                            return opStatus;
                        }
                        catch (Exception
                            exp)
                        {
                            Logger.Error(
                                "Mysql Query Error.".Add(_nagiosConfiguration.ToJsonNullIgnore(JsonFormatting.Indented)),
                                exp);
                            var setting = _nagiosConfiguration;
                            setting.Mysql.Password = _nagiosConfiguration.Mysql.Password.Encrypt();
                            return
                                OperationStatus.CreateFromException(
                                    "Get Nagios Data Error. ".Add(setting.ToJsonNullIgnore(JsonFormatting.Indented)),
                                    exp);
                        }
                    },
                    "GetNagiosServiceData" + GetSqlConnectionString,
                    TimeSpan.FromSeconds(2));
        }

        private void _nagiosConfiguration_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName.Match("cache"))
            {
                Logger.DebugFormat("_nagiosConfiguration_PropertyChanged: id: {0}", _nagiosConfiguration.GetConfigId());
                _sqLiteCache.SqLiteConfiguration.DbPath = _nagiosConfiguration.NagiosCachePath;
                _sqLiteCache.SqLiteConfiguration.CacheDbTimeSpan = _nagiosConfiguration.CacheDatabaseTime;

                Logger.DebugFormat("_nagiosConfiguration_PropertyChanged sqLiteCache: {0}", _sqLiteCache.ToJson());
            }
            if (e.PropertyName.Match("Mysqldb"))
            {
                DataContext.ChangeConnectionString(_nagiosConfiguration.Mysql.ToConnectionString());
            }
        }
    }
}