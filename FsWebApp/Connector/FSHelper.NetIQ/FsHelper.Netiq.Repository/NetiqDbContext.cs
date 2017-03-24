using System.Data.Common;
using System.Data.SqlClient;

namespace FsHelper.Netiq.Repository
{
    #region

    using System.Data.Entity;

    using Foreshow.Helper.Repository.Model;

    using FsHelper.Netiq.Model;

    #endregion

    [DbConfigurationType(typeof(MultipleDbConfiguration))]
    public class NetiqDbContext : DbContext
    {
        public NetiqDbContext()
            : base(new SqlConnection(), true)
        {
            this.Configuration.LazyLoadingEnabled = false;
            //http://stackoverflow.com/questions/12788972/set-database-timeout-in-entity-framework
            this.Database.CommandTimeout = 5 * 60; //value in sec
        }

        public DbSet<NetiqDbDataHeader> DataHeaders { get; set; }

        public DbSet<NetiqDbvDataHeader> VDataHeaders { get; set; }

        public DbSet<NetiqDbJob> Jobs { get; set; }

        public DbSet<NetiqDbObject> Objects { get; set; }

        public DbSet<NetiqVTimezone> VTimezones { get; set; }

        public DbSet<NetiqDbvViewServer> VViewServer { get; set; }

        public DbSet<NetiqDbViews> View { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            Database.SetInitializer<NetiqDbContext>(null);
        }
    }
}