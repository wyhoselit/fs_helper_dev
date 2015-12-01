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
        private ISqlLiteCacheRepository _sqlLiteCache = new SqlLiteCacheRepository();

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
                    filter, 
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
                filter, 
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
                            return _sqlLiteCache.GetOrSet(
                                () =>
                                    {
                                        return this.GetNagiosServicesDataFromDb().ToPerformanceViews();
                                    },
                                this.GetType().FullName,
                                _nagiosConfiguration.CacheDatabaseTime);

                            // var task = Task.Run(() =>
                            // this.GetNagiosServicesDataFromDbAsync()
                            // );
                            // return task.Result.ToPerformanceViews();
                        },
                    this.GetType().FullName, 
                    _nagiosConfiguration.CacheDatabaseTime);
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
                filter, 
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
                    "ServiceData", 
                    _nagiosConfiguration.CacheDatabaseTime);
            }
        }

        /// <summary>
        /// The get nagios services data from db async.
        /// </summary>
        /// <returns>
        /// The <see cref="Task"/>.
        /// </returns>
        public async Task<NagiosServiceStateViews> GetNagiosServicesDataFromDbAsync()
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
                                    return serviceStateViewList.ToNagiosServices();
                                }

                                Logger.Info("Cannot Get data from Mysql");
                            }
                        }
                        catch (Exception exp)
                        {
                            Logger.Error(
                                "Mysql Query Error.".Add(_nagiosConfiguration.ToJson(JsonFormatting.Indented)), 
                                exp);
                        }

                        return new NagiosServiceStateViews();
                    }, 
                this.GetType().FullName, 
                _nagiosConfiguration.CacheDatabaseTime);
        }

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
                                    return serviceStateViewList.ToNagiosServices();
                                }

                                Logger.Info("Cannot Get data from Mysql");
                            }
                        }
                        catch (Exception
                            exp)
                        {
                            Logger.Error(
                                "Mysql Query Error.".Add(_nagiosConfiguration.ToJson(JsonFormatting.Indented)), 
                                exp);
                        }

                        return null;
                    }, 
                this.GetType().FullName, 
                _nagiosConfiguration.CacheDatabaseTime);
        }

        // [Obsolete("Use GetNagiosServicesDataFromDb")]
        // public NagiosServiceStateViews GetNagiosServicesFromDb()
        // {
        // try
        // {
        // using (var context = DataContext)
        // {
        // context.Database.Connection.Open();
        // // http://sunali.com/2012/10/10/querying-mysql-using-entity-framework-and-mysql-stored-procedures/

        // var query = "SELECT g.alias as 'HostGroup'," +
        // " h.alias as 'HostAlias'," +
        // " h.display_name as 'HostDisplayName', " +
        // " h.address as 'HostAddress', " +
        // " s.display_name as 'ServiceDisplayName'," +
        // " ss.current_state as 'ServiceCurrentState'," +
        // " ss.perfdata as 'ServicePerfData'," +
        // " ss.output as 'ServiceOutput', " +
        // " ss.status_update_time as 'ServiceStatusUpdateTime' " +
        // " FROM nagios_servicestatus ss " +
        // " LEFT JOIN nagios_services s ON ss.service_object_id = s.service_object_id " +
        // " LEFT JOIN nagios_hosts h ON s.host_object_id = h.host_object_id " +
        // " LEFT JOIN  nagios_hostgroup_members m on m.host_object_id = h.host_object_id " +
        // " LEFT JOIN  nagios_hostgroups g on g.hostgroup_id = m.hostgroup_id";
        // var serviceDataList =
        // context.Database.SqlQuery<NagiosServiceStateView>(query).ToList();
        // if (serviceDataList.Any())
        // {
        // Logger.Debug("Get data From Mysql . #" + serviceDataList.Count);
        // _lastNagiosServices = serviceDataList.ToNagiosServices();
        // }
        // else
        // {
        // Logger.Info("Cannot Get data from Mysql");
        // }
        // return _lastNagiosServices;
        // }
        // }
        // catch (Exception exp)
        // {
        // Logger.Error("Mysql Query Error.", exp);
        // return _lastNagiosServices;
        // }
        // }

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
            _sqlLiteCache.SqLiteConfiguration.DbPath = _nagiosConfiguration.NagiosCachePath;
            _sqlLiteCache.SqLiteConfiguration.CacheDbTimeSpan = _nagiosConfiguration.CacheDatabaseTime;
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
    }
}