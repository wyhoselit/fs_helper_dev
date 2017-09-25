using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FSHelper.Nagios.Model;
using FSHelper.Nagios.Repository.Helper;

namespace FSHelper.Nagios.Repository
{
    public partial class NagiosRepository
    {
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
                    "GetAllServiceData" + GetSqlConnectionString,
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

        public OperationStatus GetNagiosServiceData()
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
                                        Id = services.ServiceId+":"+services.HostObjectId,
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
                                $"{NagiosConfiguration.GetConfigId()}: no Performance data.\n  [QueryTime:  {queryTimer}]");

                            RepoOperationStatus.Add("Get Performance Error", exp);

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
    }
}