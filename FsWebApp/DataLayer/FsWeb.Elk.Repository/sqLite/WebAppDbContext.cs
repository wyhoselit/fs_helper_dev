using System.Data.Entity;
using System.Reflection;
using Foreshow.Helper.Repository.Model;
using FsWeb.Elk.Repository.sqLite.Helper;
using FsWeb.Models;

namespace FsWeb.Elk.Repository
{
    [DbConfigurationType(typeof (MultipleDbConfiguration))]
    public class WebAppDbContext : DbContext
    {
        public WebAppDbContext()
            : base(WebAppElkRepository.GetSqLiteConnection, true)
        {
        }
        public WebAppDbContext(string connectionString)
            : base(connectionString)
        { }

        public DbSet<ElkConfiguration> ElkConfigurations { get; set; }

        public DbSet<SchemaInfo> SchemaInfoes { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Configurations.AddFromAssembly(Assembly.GetAssembly(typeof (WebAppDbContext)));

            Database.SetInitializer(new WebAppElkRepositoryInitializer(modelBuilder));
        }
    }
}
