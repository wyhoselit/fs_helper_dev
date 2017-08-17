using System.Data.Entity;
using System.Data.SqlClient;
using Foreshow.Helper.Repository.Model;
using FsHelper.Netiq.Model;

namespace FsHelper.Netiq.Repository
{

    #region

    #endregion

    [DbConfigurationType(typeof (MultipleDbConfiguration))]
    public class NetiqDbContext : DbContext
    {
        public NetiqDbContext()
            : base(new SqlConnection(), true)
        {
            Configuration.LazyLoadingEnabled = false;
            //http://stackoverflow.com/questions/12788972/set-database-timeout-in-entity-framework
            Database.CommandTimeout = 5*60; //value in sec
        }

        public DbSet<NetiqDbDataHeader> DataHeaders { get; set; }
        public DbSet<NetiqDbvDataHeader> VDataHeaders { get; set; }
        public DbSet<NetiqDbJob> Jobs { get; set; }
        public DbSet<NetiqDbObject> Objects { get; set; }
        public DbSet<NetiqVTimezone> VTimezones { get; set; }
        public DbSet<NetiqDbvViewServer> VViewServer { get; set; }
        public DbSet<NetiqDbViews> View { get; set; }
        public DbSet<NetiqDbVirtualKS> VirtualKS { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            Database.SetInitializer<NetiqDbContext>(null);
        }
    }
}