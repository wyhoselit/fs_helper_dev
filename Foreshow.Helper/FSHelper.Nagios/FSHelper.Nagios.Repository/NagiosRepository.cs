using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Linq;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using Foreshow.Helper.Repository;
using FSHelper.Nagios.Model;
using FSHelper.Nagios.Repository.Helper;
using log4net;
using MySql.Data.MySqlClient;

namespace FSHelper.Nagios.Repository
{
    public class NagiosRepository : RepositoryBase<NagiosDbContext>
    {
        private static NagiosConfiguration _nagiosConfiguration;
        private ICache _cacheData = new InMemoryCache();
        private NagiosServiceStateViews _lastNagiosServices = new NagiosServiceStateViews();
        /// <summary>
        /// The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);


        public NagiosServiceStateViews GetAllServiceData()
        {

            return _cacheData.GetOrSet(
                "ServiceData",
                () => GetNagiosServicesFromDb(),
                _nagiosConfiguration.CacheDatabaseTime
                );
         }

        public void GetNagiosServicesDataFromDb()
        {
//            using (var context = DataContext)
//            {
//                
//                var hosts = context.NagiosHosts
//                                    .Join(
//                                    context.NagiosServices
//                                    ,s => s.HostObjectId
//                                     ,ss => ss.HostObjectId
//                                     , (s, ss) => new { s,ss}
//                                    )
//                    ;
//                var thosts = hosts.ToList();
//
////            http://stackoverflow.com/questions/2025712/extract-sql-query-from-linq-expressions
////                string generatedSql = context.GetCommand(hosts).CommandText;
//
//            }
        }

        public NagiosServiceStateViews GetNagiosServicesFromDb()
        {
            try
                {
                    using (var context = DataContext)
                    {
                        context.Database.Connection.Open();
                        // http://sunali.com/2012/10/10/querying-mysql-using-entity-framework-and-mysql-stored-procedures/

                        var query = "SELECT g.alias as 'HostGroup'," +
                                    " h.alias as 'HostAlias'," +
                                    " h.display_name as 'HostDisplayName', " +
                                    " h.address as 'HostAddress', " +
                                    " s.display_name as 'ServiceDisplayName'," +
                                    " ss.current_state as 'ServiceCurrentState'," +
                                    " ss.perfdata as 'ServicePerfData'," +
                                    " ss.output as 'ServiceOutput', " +
                                    " ss.status_update_time as 'ServiceStatusUpdateTime' " +
                                    " FROM nagios_servicestatus ss " +
                                    " LEFT JOIN nagios_services s ON ss.service_object_id = s.service_object_id " +
                                    " LEFT JOIN nagios_hosts h ON s.host_object_id = h.host_object_id " +
                                    " LEFT JOIN  nagios_hostgroup_members m on m.host_object_id = h.host_object_id " +
                                    " LEFT JOIN  nagios_hostgroups g on g.hostgroup_id = m.hostgroup_id";
                        var serviceDataList =
                            context.Database.SqlQuery<NagiosServiceStateView>(query).ToList();
                        if (serviceDataList.Any())
                        {
                            Logger.Debug("Get data From Mysql . #" + serviceDataList.Count);
                            _lastNagiosServices = serviceDataList.ToNagiosServices();
                        }
                        else
                        {
                            Logger.Info("Cannot Get data from Mysql");
                        }
                        return _lastNagiosServices;
                    }
                }
                catch (Exception exp)
                {
                    Logger.Error("Mysql Query Error.", exp);
                    return _lastNagiosServices;
                }
                

            
        }

        public NagiosRepository(NagiosConfiguration nagiosConfiguration)
        {
            if (nagiosConfiguration.IsNull())
            {
                Logger.Error("NagiosRepository: configuration is null.");
                throw new ArgumentException("Configuration is not defined.");
            }
            _nagiosConfiguration = nagiosConfiguration;

        }

        public static string GetSqlConnectionString()
        {
            return _nagiosConfiguration.DbSetting.ToConnectionString();
        }

    }
}
