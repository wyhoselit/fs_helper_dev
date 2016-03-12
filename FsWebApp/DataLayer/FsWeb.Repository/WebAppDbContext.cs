namespace FsWeb.Repository
{
    #region

    using System.Data.Entity;
    using System.Reflection;

    using Foreshow.Helper.Repository.Model;

    using FsWeb.Models;
    using FsWeb.Repository.Configuration;

    using global::FsDashboard.Model;

    using log4net;

    #endregion

    [DbConfigurationType(typeof(MultipleDbConfiguration))]
    public class WebAppDbContext : DbContext
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public WebAppDbContext()
            : base(WebAppRepository.GetSQLiteConnection, true)
        {
        }

        public DbSet<WebAppSetting> WebAppSettings { get; set; }

        public DbSet<FsDashboardConfig> FsDashboardConfigs { get; set; }

        public DbSet<WebAppRepositoryConfig> WebAppRepositoryConfig { get; set; }

        public DbSet<NagiosConnectorConfiguration> NagiosConfigurations { get; set; }

        public DbSet<ScomConnectorConfiguration> ScomConnectorConfigurations { get; set; }

        public DbSet<NetiqConnectorConfiguration> NetiqConnectorConfigurations { get; set; }

        public DbSet<NagiosFilter> NagiosFilters { get; set; }

        public DbSet<SchemaInfo> SchemaInfoes { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            //var Initializer = new SqliteCreateDatabaseIfNotExists<WebAppDbContext>(modelBuilder);
            Database.SetInitializer(new WebAppRepositoryInitializer(modelBuilder));
        }
    }
}