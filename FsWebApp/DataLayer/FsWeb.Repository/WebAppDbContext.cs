namespace FsWeb.Repository
{
    using System.Data.Entity;
    using System.Linq;
    using System.Reflection;

    using Foreshow.Helper.Repository.Model;

    using FsWeb.Models;
    using FsWeb.Repository.Configuration;
    using FsWeb.Repository.Helpers;

    using log4net;

    using SQLite.CodeFirst;

    [DbConfigurationType(typeof(MultipleDbConfiguration))]
    public class WebAppDbContext :DbContext
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        
        
        public WebAppDbContext()
            : base(WebAppRepository.GetSQLiteConnection, true)
        {
            
        }

        public DbSet<WebAppRepositoryConfig> WebAppRepositoryConfig { get; set; }
        public DbSet<NagiosConnectorConfiguration> NagiosConfigurations { get; set; } 
        public DbSet<SchemaInfo> SchemaInfoes { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            //var Initializer = new SqliteCreateDatabaseIfNotExists<WebAppDbContext>(modelBuilder);
            Database.SetInitializer(new WebAppRepositoryInitializer(modelBuilder));
        }

        
        
    }
}
