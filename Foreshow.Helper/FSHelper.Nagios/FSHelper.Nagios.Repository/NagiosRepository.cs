// --------------------------------------------------------------------------------------------------------------------
// <copyright file="NagiosRepository.cs" company="">
//   
// </copyright>
// <summary>
//   The nagios repository.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace FSHelper.Nagios.Repository
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Data.Common;
    using System.Data.Entity;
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
    using MySql.Data.MySqlClient;

    #endregion

    /// <summary>
    /// The nagios repository.
    /// </summary>
    public class NagiosRepository : RepositoryBase<NagiosDbContext>, INagiosRepository
    {
        /// <summary>
        /// The _nagios configuration.
        /// </summary>
        private static NagiosConfiguration _nagiosConfiguration;

        /// <summary>
        /// The _cache data.
        /// </summary>
        private ICache _cacheData = new InMemoryCache();

        /// <summary>
        /// The _sql lite cache.
        /// </summary>
        private ISqlLiteCacheRepository _sqlLiteCache;

        private bool _dataChanged = false;
        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// The get performance raw views.
        /// </summary>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        public List<NagiosServicePerformanceRawView> GetPerformanceRawViews()
        {
            return this.GetPerformanceRawViews(new NagiosServiceStateFilter());
        }

        /// <summary>
        /// The get performance raw views.
        /// </summary>
        /// <param name="filter">
        /// The filter.
        /// </param>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        public List<NagiosServicePerformanceRawView> GetPerformanceRawViews(NagiosServiceStateFilter filter)
        {
            return
                _cacheData.GetOrSet(
                    () => { return this.GetAllServiceData.Filter(filter).ToPerformanceViews().ToPerformanceRawViews(); },
                    filter + GetSqlConnectionString, 
                    _nagiosConfiguration.CacheDatabaseTime);
        }

        /// <summary>
        /// The get performance views.
        /// </summary>
        /// <returns>
        /// The <see cref="NagiosServicePerformanceViews"/>.
        /// </returns>
        public NagiosServicePerformanceViews GetPerformanceViews()
        {
            return this.GetPerformanceViews(new NagiosServiceStateFilter());
        }

        /// <summary>
        /// The get performance views.
        /// </summary>
        /// <param name="filter">
        /// The filter.
        /// </param>
        /// <returns>
        /// The <see cref="NagiosServicePerformanceViews"/>.
        /// </returns>
        public NagiosServicePerformanceViews GetPerformanceViews(NagiosServiceStateFilter filter)
        {
            return _cacheData.GetOrSet(
                () => { return this.GetAllServiceData.Filter(filter).ToPerformanceViews(); },
                filter +GetSqlConnectionString, 
                _nagiosConfiguration.CacheDatabaseTime);
        }

        /// <summary>
        /// Gets the get all performance data.
        /// </summary>
        public NagiosServicePerformanceViews GetAllPerformanceData
        {
            get
            {
                return _cacheData.GetOrSet(
                    () =>
                        {
                            _dataChanged = false;
                            return _sqlLiteCache.GetOrSet(
                                () =>
                                    {
                                        _dataChanged = true;
                                        //Reset MemoryCache. 
                                        _cacheData = new InMemoryCache();
                                        return this.GetNagiosServicesDataFromDb().ToPerformanceViews();
                                    },
                                this.GetType().FullName,
                                _nagiosConfiguration.CacheDatabaseTime);

                            // var task = Task.Run(() =>
                            // this.GetNagiosServicesDataFromDbAsync()
                            // );
                            // return task.Result.ToPerformanceViews();
                        },
                    this.GetType().FullName + GetSqlConnectionString, 
                    _nagiosConfiguration.CacheDatabaseTime,
                    _dataChanged);
            }
        }

        /// <summary>
        /// The get service state views.
        /// </summary>
        /// <returns>
        /// The <see cref="NagiosServiceStateViews"/>.
        /// </returns>
        public NagiosServiceStateViews GetServiceStateViews()
        {
            return this.GetServiceStateViews(new NagiosServiceStateFilter());
        }

        /// <summary>
        /// The get service state views.
        /// </summary>
        /// <param name="filter">
        /// The filter.
        /// </param>
        /// <returns>
        /// The <see cref="NagiosServiceStateViews"/>.
        /// </returns>
        public NagiosServiceStateViews GetServiceStateViews(NagiosServiceStateFilter filter)
        {
            return _cacheData.GetOrSet(
                () => { return GetAllServiceData.Filter(filter); },
                filter + GetSqlConnectionString, 
                _nagiosConfiguration.CacheDatabaseTime);
        }

        /// <summary>
        /// Gets the get all service data.
        /// </summary>
        public NagiosServiceStateViews GetAllServiceData
        {
            get
            {
                return _cacheData.GetOrSet(
                    () =>
                        {
                            return this.GetNagiosServicesDataFromDb();

                            // var task = Task.Run(() =>

                            // );
                            // return task.Result;
                        },
                    this.GetType().FullName+ GetSqlConnectionString, 
                    _nagiosConfiguration.CacheDatabaseTime);
            }
        }

        /// <summary>
        /// The get nagios services data from db async.
        /// </summary>
        /// <returns>
        /// The <see cref="Task"/>.
        /// </returns>
        //public Task<NagiosServiceStateViews> GetNagiosServicesDataFromDbAsync()
        //{
        //    return _sqlLiteCache.GetOrSet(
        //        () =>
        //            {
        //                try
        //                {
        //                    using (var context = DataContext)
        //                    {
        //                        // http://www.dotnet-tricks.com/Tutorial/linq/UXPF181012-SQL-Joins-with-C
        //                        var serviceStateViewList =  (from services in context.NagiosServices
        //                                                    join serviceStatus in context.NagiousServiceStatus on
        //                                                        services.ServiceObjectId equals
        //                                                        serviceStatus.ServiceObjectId
        //                                                    join host in context.NagiosHosts on services.HostObjectId
        //                                                        equals host.HostObjectId
        //                                                    join hostgroupMember in context.NagiosHostgroupMembers on
        //                                                        host.HostObjectId equals hostgroupMember.HostObjectId
        //                                                    join hostGroup in context.NagiosHostGroups on
        //                                                        hostgroupMember.HostGroupId equals hostGroup.HostgroupId
        //                                                    select
        //                                                        new NagiosServiceStateView
        //                                                            {
        //                                                                HostGroup =
        //                                                                    hostGroup.GroupAlias, 
        //                                                                HostAddress =
        //                                                                    host.HostAddress, 
        //                                                                HostAlias =
        //                                                                    host.HostAlias, 
        //                                                                HostDisplayName =
        //                                                                    host.HostDisplayName, 
        //                                                                ServiceCurrentState =
        //                                                                    serviceStatus
        //                                                                    .CurrentState, 
        //                                                                ServiceDisplayName =
        //                                                                    services
        //                                                                    .ServiceDisplayName, 
        //                                                                ServicePerfData =
        //                                                                    serviceStatus
        //                                                                    .Perfdata, 
        //                                                                ServiceOutput =
        //                                                                    serviceStatus.Output, 
        //                                                                StatusUpdateTime =
        //                                                                    serviceStatus
        //                                                                    .StatusUpdateTime
        //                                                            })
        //                            .ToList();

        //                        if (serviceStateViewList.Any())
        //                        {
        //                            Logger.Debug("Get data From Mysql . #" + serviceStateViewList.Count);
        //                            //Reset Memory Cache.
        //                            _cacheData = new InMemoryCache();
        //                            return serviceStateViewList.ToNagiosServices();
        //                        }

        //                        Logger.Info("Cannot Get data from Mysql");
        //                    }
        //                }
        //                catch (Exception exp)
        //                {
        //                    Logger.Error(
        //                        "Mysql Query Error.".Add(_nagiosConfiguration.ToJsonNullIgnore(JsonFormatting.Indented)), 
        //                        exp);
        //                }

        //                return new NagiosServiceStateViews();
        //            }, 
        //        this.GetType().FullName + GetSqlConnectionString, 
        //        _nagiosConfiguration.CacheDatabaseTime);
        //}

        /// <summary>
        /// The get nagios services data from db.
        /// </summary>
        /// <returns>
        /// The <see cref="NagiosServiceStateViews"/>.
        /// </returns>
        public NagiosServiceStateViews GetNagiosServicesDataFromDb()
        {
            return _sqlLiteCache.GetOrSet(
                () =>
                    {
                        try
                        {
                            using (var context = DataContext)
                            {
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

                                if (serviceStateViewList.Any())
                                {
                                    Logger.Debug("Get data From Mysql . #" + serviceStateViewList.Count);
                                    _cacheData = new InMemoryCache();
                                    return serviceStateViewList.ToNagiosServices();
                                }

                                Logger.Info("Cannot Get data from Mysql");
                            }
                        }
                        catch (Exception
                            exp)
                        {
                            Logger.Error(
                                "Mysql Query Error.".Add(_nagiosConfiguration.ToJsonNullIgnore(JsonFormatting.Indented)), 
                                exp);
                        }

                        return null;
                    },
                this.GetType().FullName + GetSqlConnectionString , 
                _nagiosConfiguration.CacheDatabaseTime);
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="NagiosRepository"/> class.
        /// </summary>
        /// <param name="nagiosConfiguration">
        /// The nagios configuration.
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
                        
            Logger.Debug("Renew NagiosRepository. NagiosConfiguration.".Add(
                _nagiosConfiguration.ToJsonNullIgnore()
                ));

            _sqlLiteCache = new SqlLiteCacheRepository(_nagiosConfiguration.NagiosCachePath);
            _sqlLiteCache.SqLiteConfiguration.CacheDbTimeSpan = _nagiosConfiguration.CacheDatabaseTime;
            
            _nagiosConfiguration.PropertyChanged += _nagiosConfiguration_PropertyChanged;
        }

        void _nagiosConfiguration_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            
            if (e.PropertyName.Match("cache"))
            {
                _sqlLiteCache.SqLiteConfiguration.DbPath = _nagiosConfiguration.NagiosCachePath;
                _sqlLiteCache.SqLiteConfiguration.CacheDbTimeSpan = _nagiosConfiguration.CacheDatabaseTime;
                //Logger.Debug("SQLiteConfiguration.".Add(
                //_sqlLiteCache.SqLiteConfiguration.ToJsonNullIgnore()
                //));
            }
        }

        public virtual string AssemblyFileVersion
        {
            get
            {
                return FileVersionInfo.GetVersionInfo(Assembly.GetExecutingAssembly().Location).FileVersion;
            }
        }
        public NagiosConfiguration NagiosConfiguration
        {
            get
            {
                return _nagiosConfiguration;
            }
        }
        /// <summary>
        /// Gets the get sql connection string.
        /// </summary>
        public static string GetSqlConnectionString
        {
            get
            {
                return _nagiosConfiguration.DbSetting.ToConnectionString();
            }
        }

        public static DbConnection GetDbConnection
        {
            get
            {
                var connectionFactory = new MySqlConnectionFactory();
                return connectionFactory.CreateConnection(
                    _nagiosConfiguration.DbSetting.ToConnectionString()
                    );
        
              }
        }
    }
}