using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsHelper.Netiq.Repository
{
    using System.Data.Entity;

    using Foreshow.Helper.Repository.Model;

    using FsHelper.Netiq.Model;
    [DbConfigurationType(typeof(MultipleDbConfiguration))]
    public class NetiqDbContext : DbContext
    {
        public NetiqDbContext()
            :base(NetiqRepository.GetSqlDbConnection, true)
        {
            this.Configuration.LazyLoadingEnabled = false;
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
