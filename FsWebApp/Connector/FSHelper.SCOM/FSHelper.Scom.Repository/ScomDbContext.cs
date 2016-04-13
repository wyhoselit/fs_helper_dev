namespace FSHelper.Scom.Repository
{
    #region

    using System.Data.Entity;

    using Foreshow.Helper.Repository.Model;

    using FSHelper.Scom.Model;
    using FSHelper.Scom.Model.ScomDb;

    #endregion

    [DbConfigurationType(typeof(MultipleDbConfiguration))]
    public class ScomDbContext : DbContext
    {
        public ScomDbContext()
            : base(ScomRepository.GetSqlDbConnection, true)
        {
            this.Configuration.LazyLoadingEnabled = false;
            //((IObjectContextAdapter)this).ObjectContext.CommandTimeout = 200;
        //http://stackoverflow.com/questions/6232633/entity-framework-timeouts
            this.Database.CommandTimeout = 20 * 60; //value in sec
        }

        public DbSet<ScomDbManagedEntityGenericView> ManagedEntityGenericViews { get; set; }

        public DbSet<ScomDbPerformanceCounterView> PerformanceCounterViews { get; set; }

        public DbSet<ScomDbPerformanceCounter> PerformanceCounters { get; set; }

        public DbSet<ScomDbPerformanceSource> PerformanceSources { get; set; }

        public DbSet<ScomDbState> States { get; set; }

        public DbSet<ScomDbMaintenanceMode> MaintenanceModes { get; set; }

        public DbSet<ScomDbAvailability> Availabilities { get; set; }

        public DbSet<ScomDbPerformanceDataInsertView> PerformanceDataInsertViews { get; set; }

        public DbSet<ScomDbRuleView> RuleViews { get; set; }

        public DbSet<ScomDbBaseManagedEntity> BaseManagedEntities { get; set; }

        public DbSet<ScomDbMomManagementGroupInfo> MomManagementGroupInfo { get; set; }

        public DbSet<ScomDbMonitor> Monitors { get; set; }

        public DbSet<ScomDbLocalizedText> LocalizedTexts { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            Database.SetInitializer<ScomDbContext>(null);
        }
    }
}