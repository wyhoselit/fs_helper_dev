using System;
using System.Collections.Generic;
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
        private NagiosServicesCache _servicesCache ;
        /// <summary>
        /// The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);


        public NagiosServices GetServiceData()
        {
            var updateData =  GetNagiosServicesFromDb();

            if (_servicesCache.IsNotNull()) return _servicesCache.NagiosServices;

            return new NagiosServices();
        }

        private bool IsCached
        {
            get
            {
                if (_servicesCache.IsNull()) return false;
                if (DateTime.Now.Subtract(_servicesCache.UpdateTime) > _nagiosConfiguration.CacheDatabaseTime)
                    return false;
                if (!_servicesCache.NagiosServices.Any()) return false;
                Logger.Debug("Get From cache");
                return true;
            }
            
        }

        public OperationStatus GetNagiosServicesFromDb()
        {
            var opStatus = new OperationStatus {Status = true};
            if (this.IsCached)
            {
                opStatus.Message = "no need to update.";
                return opStatus;
            }
                try
                {
                    using (var context = DataContext)
                    {
                        context.Database.Connection.Open();
                        // http://sunali.com/2012/10/10/querying-mysql-using-entity-framework-and-mysql-stored-procedures/

                        var query = @"SELECT g.alias as 'HostGroup',
                     h.alias as 'HostAlias',
                    h.display_name as 'HostDisplayName',
                    h.address as 'HostAddress',
                     s.display_name as 'ServiceDisplayName',
                     ss.current_state as 'ServiceCurrentState',
                     ss.perfdata as 'ServicePerfData',
                     ss.output as 'ServiceOutput',
                     ss.status_update_time as 'ServiceStatusUpdateTime'
                    FROM nagios_servicestatus ss
                    LEFT JOIN nagios_services s ON ss.service_object_id = s.service_object_id
                    LEFT JOIN nagios_hosts h ON s.host_object_id = h.host_object_id
                    left join nagios_hostgroup_members m on m.host_object_id = h.host_object_id
                    left join nagios_hostgroups g on g.hostgroup_id = m.hostgroup_id";
                        var serviceDataList =
                            context.Database.SqlQuery<NagiosService>(query).ToList();
                        if (serviceDataList.Any())
                        {
                            opStatus.Message = "Update data. #" + serviceDataList.Count;
                            if (_servicesCache.IsNull())
                            {
                                _servicesCache = new NagiosServicesCache();
                            }
                            _servicesCache.UpdateTime = DateTime.Now;
                            _servicesCache.NagiosServices = serviceDataList.ToNagiosServices();
                        }
                        else
                        {
                            opStatus.Message = "No data update.";
                            opStatus.Status = false;
                            
                        }
                        return opStatus;
                    }
                }
                catch (Exception exp)
                {
                    Logger.Error("Mysql Query Error.", exp);
                    return OperationStatus.CreateFromException("Mysql Query Error", exp);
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
