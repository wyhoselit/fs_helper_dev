using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FSHelper.Icinga.Model;
using FSHelper.Icinga.Repository.Helper;

namespace FSHelper.Icinga.Repository
{
    public partial class IcingaRepository
    {
        /// <summary>
        ///     The get service state views.
        /// </summary>
        /// <returns>
        ///     The <see cref="IcingaServiceStateViews" />.
        /// </returns>
        public IcingaServiceStateViews GetServiceStateViews()
        {
            return GetServiceStateViews(new IcingaServiceStateFilter());
        }

        /// <summary>
        ///     The get service state views.
        /// </summary>
        /// <param name="filter">
        ///     The filter.
        /// </param>
        /// <returns>
        ///     The <see cref="IcingaServiceStateViews" />.
        /// </returns>
        public IcingaServiceStateViews GetServiceStateViews(IcingaServiceStateFilter filter)
        {
            return GetServiceStateViews(new List<IcingaServiceStateFilter> {filter});
        }

        public IcingaServiceStateViews GetServiceStateViews(List<IcingaServiceStateFilter> filters)
        {
            return _cacheData.GetOrSet(
                () =>
                {
                    var allData = GetAllServiceData;
                    if (!filters.Any()) return allData;

                    var filteredData = new IcingaServiceStateViews();
                    foreach (var filter in filters)
                    {
                        filteredData.AddRange(allData.Filter(filter)); 
                    }
                    //Logger.DebugFormat("Icinga GetServiceStateViews {0} Memory Cache Until: {1} ",
                    //         this.GetType().FullName + filters.ToJsonNullIgnore() + GetSqlConnectionString,
                    //        DateTime.Now.Add(_IcingaConfiguration.CacheDatabaseTime)
                    //        );

                    return filteredData;
                },
                "GetServiceStateViews" + filters.ToJsonNullIgnore() + GetSqlConnectionString,
                _icingaConfiguration.CacheDatabaseTime);
        }

        /// <summary>
        ///     Gets the get all service data.
        /// </summary>
        public IcingaServiceStateViews GetAllServiceData
        {
            get
            {
                return _cacheData.GetOrSet(
                    () =>
                    {
                        Logger.DebugFormat("Icinga GetAllServiceData {0} Memory Cache Until: {1} ",
                            _icingaConfiguration.Mysql.Server,
                            DateTime.Now.Add(_icingaConfiguration.CacheDatabaseTime)
                            );

                        return GetIcingaServicesDataFromDb();

                        // var task = Task.Run(() =>

                        // );
                        // return task.Result;
                    },
                    "GetAllServiceData" + GetSqlConnectionString,
                    _icingaConfiguration.CacheDatabaseTime);
            }
        }

        /// <summary>
        ///     The get icinga services data from db async.
        /// </summary>
        /// <returns>
        ///     The <see cref="Task" />.
        /// </returns>
        /// <summary>
        ///     Get icingaServices From SqLite Cache
        /// </summary>
        /// <returns>icingaServiceStateViews</returns>
        public IcingaServiceStateViews GetIcingaServicesFromSqLite()
        {
            return _sqLiteCache.GetOrSet(() =>
            {
                Logger.DebugFormat("Icinga GetAllServiceData {0} Sqlite Cache Until: {1} ",
                    _icingaConfiguration.Mysql.Server,
                    DateTime.Now.Add(_icingaConfiguration.CacheDatabaseTime)
                    );
                return GetIcingaServicesDataFromDb();
            }
                ,
                GetType().FullName + GetSqlConnectionString,
                _icingaConfiguration.CacheDatabaseTime);
        }

        /// <summary>
        ///     The get icinga services data from db.
        /// </summary>
        /// <returns>
        ///     The <see cref="IcingaServiceStateViews" />.
        /// </returns>
        public IcingaServiceStateViews GetIcingaServicesDataFromDb()
        {
            var serviceStateViewData = GetIcingaServiceData();
            if (!serviceStateViewData.Status)
            {
                return null;
            }
            var serviceStateViewList = serviceStateViewData.Data as List<IcingaServiceStateView>;

            return serviceStateViewList.ToIcingaServices();
        }

        public OperationStatus GetIcingaServiceData()
        {
            return
                _cacheData.GetOrSet(
                    () =>
                    {
                        var queryTimer = DateRange.StartFrom(DateTime.Now);
                        try
                        {
                            var opStatus = new OperationStatus {Status = true};
                            var context = DataContext;
                            var dbServices = context.IcingaServices.ToList();
                            var dbServiceStatus = context.IcingaServiceStatus.ToList();

                            var hosts = context.Database.SqlQuery<IcingaHosts>(@"SELECT host_id as HostId,
                            host_object_id as HostObjectId,
                            CONVERT(CAST(alias as BINARY) USING utf8) as HostAlias,
                            CONVERT(CAST(display_name as BINARY) USING utf8) as HostDisplayName,
                            address as HostAddress 
                            FROM icinga_hosts;").ToList();
                            // http://www.dotnet-tricks.com/Tutorial/linq/UXPF181012-SQL-Joins-with-C
                            var serviceStateViewQuery = (from services in dbServices
                                                         join serviceStatus in dbServiceStatus on
                                    new
                                    {
                                        services.ServiceObjectId,
                                        services.InstanceId
                                    }
                                    equals new
                                    {
                                        serviceStatus.ServiceObjectId,
                                        serviceStatus.InstanceId
                                    }
                                join host in hosts on services.HostObjectId
                                    equals host.HostObjectId
                                select
                                    new IcingaServiceStateView
                                    {
                                        Id = services.ServiceId + ":" + services.HostObjectId,
                                        HostObjectId = services.HostObjectId,
                                        ServiceObjectId = services.ServiceObjectId,
                                        InstanceId = services.InstanceId,
                                        HostAddress =
                                            host.HostAddress,
                                        HostAlias = host.HostAlias,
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
                                    });
                            var serviceStateViewList = serviceStateViewQuery.ToList();
                            if (serviceStateViewList.IsNotNull() && serviceStateViewList.Any())
                            {
                                var getServiceGroups = GetTopServiceGroups();
                                var getHostGroups = GetTopHostGroups();
                                serviceStateViewList = (from service in serviceStateViewList
                                    join g in getServiceGroups on
                                        new
                                        {
                                            service.ServiceObjectId,
                                            service.InstanceId
                                        } equals new
                                        {
                                            g.ServiceObjectId,
                                            g.InstanceId
                                        }
                                        into groupJoined
                                    from serviceGroup in groupJoined.DefaultIfEmpty()
                                    join h in getHostGroups on
                                        new
                                        {
                                            service.HostObjectId,
                                            service.InstanceId
                                        }
                                        equals new
                                        {
                                            h.HostObjectId,
                                            h.InstanceId
                                        }
                                        into hostJoined
                                    from hostGroup in hostJoined.DefaultIfEmpty()
                                    select ((Func<IcingaServiceStateView>) (() =>
                                    {
                                        service.ServiceGroup = (serviceGroup == null) ? "" : serviceGroup.Groups;
                                        service.HostGroup = (hostGroup == null) ? "" : hostGroup.Groups;
                                        //service.HostDisplayName = service.HostDisplayName.IsoToUtf8(); // must ensure 8 digits.
                                        //service.HostAlias = service.HostAlias.IsoToUtf8();
                                        return service;
                                    }))()).ToList();
                            }


                            queryTimer.End = DateTime.Now;

                            RepoOperationStatus.Add(
                                $"# of State: {serviceStateViewList.Count} [QueryTime:  {queryTimer}] ");

                            opStatus.Data = serviceStateViewList;
                            opStatus.Message = "Get data From Mysql . #" + serviceStateViewList.Count;
                            return opStatus;
                        }
                        catch (Exception
                            exp)
                        {
                            queryTimer.End = DateTime.Now;
                            RepoOperationStatus.Add(
                                $"{IcingaConfiguration.GetConfigId()}: no HealthState data.\n  [QueryTime:  {queryTimer}]");

                            RepoOperationStatus.Add("Get Health Error", exp);
                            var setting = _icingaConfiguration;
                            setting.Mysql.Password = _icingaConfiguration.Mysql.Password.Encrypt();
                            Logger.Error(
                                "Mysql Query Error.".Add(setting.ToJsonNullIgnore(JsonFormatting.Indented)),
                                exp);

                            return
                                OperationStatus.CreateFromException(
                                    "Get Icinga Data Error. ".Add(setting.ToJsonNullIgnore(JsonFormatting.Indented)),
                                    exp);
                        }
                    },
                    "GetIcingaServiceData" + GetSqlConnectionString,
                    TimeSpan.FromSeconds(2));
        }
    }
    
}