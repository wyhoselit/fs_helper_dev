using System.Data.Common;
using System.Data.Entity;
using Foreshow.Helper.Repository.Model;
using FsHelper.Zabbix.Models;
using MySql.Data.Entity;

namespace FsHelper.Zabbix.Repository
{
    /// <summary>
    ///     The zabbix db context.
    ///     http://stackoverflow.com/questions/26361592/same-application-different-databases-entity-framework-6-x-mysql-sql-server
    /// </summary>
    [DbConfigurationType(typeof (MultipleDbConfiguration))]
    public class ZabbixDbContext : DbContext
    {
        public ZabbixDbContext() : base(
            new MySqlConnectionFactory().CreateConnection("")
            , true)
        {
            Configuration.LazyLoadingEnabled = false;
            //Database.Connection = 5 * 60; //value in sec
        }

        public ZabbixDbContext(DbConnection existingConnection, bool contextOwnsConnection)
            : base(existingConnection, contextOwnsConnection)
        {
            Configuration.LazyLoadingEnabled = false;
        }

        public DbSet<ZabbixDbItems> ZabbixDbItems { get; set; }
        public DbSet<ZabbixDbHistoryUint> ZabbixDbHistoryUints { get; set; }
        public DbSet<ZabbixDbHosts> ZabbixDbHosts { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            Database.SetInitializer<ZabbixDbContext>(null);
            base.OnModelCreating(modelBuilder);
        }
    }
}