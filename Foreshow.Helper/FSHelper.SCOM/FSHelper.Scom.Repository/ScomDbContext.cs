using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FSHelper.Scom.Repository
{
    using System.Data.Entity;

    using Foreshow.Helper.Repository.Model;

    using FSHelper.Scom.Repository.Model;
    using FSHelper.Scom.Repository.Model.ScomDb;

    [DbConfigurationType(typeof(MultipleDbConfiguration))]
    public class ScomDbContext : DbContext
    {
        public ScomDbContext() : base (
            ScomRepository.GetSqlDbConnection    
            , true)
        {
            this.Configuration.LazyLoadingEnabled = false;
        }

        public DbSet<ScomDbManagedEntityGenericView> ManagedEntityGenericViews { get; set; }

        public DbSet<ScomDbPerformanceCounterView> PerformanceCounterViews { get; set; }
        public DbSet<ScomDbPerformanceDataInsertView> PerformanceDataInsertViews { get; set; }
        public DbSet<ScomDbRuleView> RuleViews { get; set; }

        public DbSet<ScomDbBaseManagedEntity> BaseManagedEntities { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            Database.SetInitializer<ScomDbContext>(null);
        }
    }
}
