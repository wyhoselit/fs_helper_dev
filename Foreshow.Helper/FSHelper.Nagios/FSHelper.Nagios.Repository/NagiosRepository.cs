using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using Foreshow.Helper.Repository;
using FSHelper.Nagios.Model;
using FSHelper.Nagios.Repository.Helper;
using log4net;

namespace FSHelper.Nagios.Repository
{
    public class NagiosRepository : RepositoryBase<NagiosDbContext>
    {
        private static NagiosConfiguration _nagiosConfiguration;
        /// <summary>
        /// The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);


        public NagiosServices GetServiceData()
        {
            using (var context = DataContext)
            {
                try
                {
                    context.Database.Connection.Open();
                    // http://sunali.com/2012/10/10/querying-mysql-using-entity-framework-and-mysql-stored-procedures/

                    var query = @"SELECT g.alias as 'Group',
                     h.alias as 'HostAlias',
                    h.display_name as 'HostName',
                    h.address as 'HostAddress',
                     s.display_name as 'ServiceName',
                     ss.current_state,
                     ss.perfdata,
                     ss.output,
                     ss.status_update_time
                    FROM nagios_servicestatus ss
                    LEFT JOIN nagios_services s ON ss.service_object_id = s.service_object_id
                    LEFT JOIN nagios_hosts h ON s.host_object_id = h.host_object_id
                    left join nagios_hostgroup_members m on m.host_object_id = h.host_object_id
                    left join nagios_hostgroups g on g.hostgroup_id = m.hostgroup_id";
                    var serviceDataList =
                        context.Database.SqlQuery<NagiosService>(query).ToList();

                    return serviceDataList.ToNagiosServices();
                }
                catch (Exception exp)
                {
                    Logger.Error("Mysql Query Error.", exp);
                }
                return new NagiosServices();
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
            return _nagiosConfiguration.DbSetting.ToSqlConnectionString();
        }

    }
}
