using System.Data.Entity;
using System.Data.SqlClient;
using System.Reflection;
using Foreshow.Helper.Repository.Model;
using FSHelper.Scom.Model;
using FSHelper.Scom.Model.ScomDb;

namespace FSHelper.Scom.Repository
{

    #region

    #endregion

    [DbConfigurationType(typeof (MultipleDbConfiguration))]
    public class ScomDbContext : DbContext
    {
        public ScomDbContext()
            : base(new SqlConnection(), true)
        {
            Configuration.LazyLoadingEnabled = false;
            //((IObjectContextAdapter)this).ObjectContext.CommandTimeout = 200;
            //http://stackoverflow.com/questions/6232633/entity-framework-timeouts
            Database.CommandTimeout = 5*60; //value in sec
        }

        public DbSet<ScomDbManagedEntityGenericView> ManagedEntityGenericViews { get; set; }
        public DbSet<ScomDbRelationshipGenericView> RelationshipGenericViews { get; set; }
        public DbSet<ScomDbPerformanceCounterView> PerformanceCounterViews { get; set; }
        public DbSet<ScomDbPerformanceCounter> PerformanceCounters { get; set; }
        public DbSet<ScomDbPerformanceSource> PerformanceSources { get; set; }
        public DbSet<ScomDbState> States { get; set; }
        public DbSet<ScomDbStateChangeEvent> StateChangeEvents { get; set; }
        public DbSet<ScomDbMaintenanceMode> MaintenanceModes { get; set; }
        //public DbSet<ScomDbAvailability> Availabilities { get; set; }
        public DbSet<ScomDbManagedEntityAvailabilityView> AvailabilityViews { get; set; }
        public DbSet<ScomDbPerformanceDataInsertView> PerformanceDataInsertViews { get; set; }
        public DbSet<ScomDbRuleView> RuleViews { get; set; }
        public DbSet<ScomDbBaseManagedEntity> BaseManagedEntities { get; set; }
        public DbSet<ScomDbMomManagementGroupInfo> MomManagementGroupInfo { get; set; }
        public DbSet<ScomDbMonitor> Monitors { get; set; }
        public DbSet<ScomDbManagedType> ManagedTypes { get; set; }
        public DbSet<ScomDbLocalizedText> LocalizedTexts { get; set; }
        public DbSet<ScomDbAlertView> AlertViews { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Overrides for the convention-based mappings.
            // We're assuming that all our fluent mappings are declared in this assembly.
            modelBuilder.Configurations.AddFromAssembly(Assembly.GetAssembly(typeof (ScomDbContext)));

            Database.SetInitializer<ScomDbContext>(null);
        }
    }
}