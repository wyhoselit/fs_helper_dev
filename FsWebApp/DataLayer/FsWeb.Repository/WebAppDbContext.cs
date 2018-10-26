using System.Data.Entity;
using System.Reflection;
using Foreshow.Helper.Repository.Model;
using FsDashboard.Model;
using FsDashboard.Model.Widget;
using FsWeb.Models;
using FsWeb.Repository.Configuration;
using log4net;

namespace FsWeb.Repository
{

    #region

    #endregion

    [DbConfigurationType(typeof (MultipleDbConfiguration))]
    public class WebAppDbContext : DbContext
    {
        public WebAppDbContext()
            : base(WebAppRepository.GetSqLiteConnection, true)
        {
        }

        public DbSet<WebAppSetting> WebAppSettings { get; set; }
        public DbSet<FsDashboardConfig> FsDashboardConfigs { get; set; }
        public DbSet<WebAppRepositoryConfig> WebAppRepositoryConfig { get; set; }
        public DbSet<NagiosConnectorConfiguration> NagiosConfigurations { get; set; }
        public DbSet<ZabbixConnectorConfiguration> ZabbixConfigurations { get; set; }

        public DbSet<ScomConnectorConfiguration> ScomConnectorConfigurations { get; set; }
        public DbSet<NetiqConnectorConfiguration> NetiqConnectorConfigurations { get; set; }

        public DbSet<SitescopeConnectorConfiguration> SitescopeConnectorConfigurations { get; set; }

        public DbSet<GeneralConnectorConfiguation> GeneralConnectorConfiguations { get; set; }

        public DbSet<NagiosFilter> NagiosFilters { get; set; }
        public DbSet<SchemaInfo> SchemaInfoes { get; set; }

        public DbSet<WidgetSetting> WidgetSettings { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Configurations.AddFromAssembly(Assembly.GetAssembly(typeof (WebAppDbContext)));

            Database.SetInitializer(new WebAppRepositoryInitializer(modelBuilder));
        }
    }
}