using System.Data.Entity;
using System.Data.Entity.Migrations;
using System.Reflection;
using FsWeb.Models;
using log4net;
using SQLite.CodeFirst;

namespace FsWeb.Elk.Repository.sqLite.Helper
{
    public class WebAppElkRepositoryInitializer : SqliteCreateDatabaseIfNotExists<WebAppDbContext>
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public WebAppElkRepositoryInitializer(DbModelBuilder modelBuilder)
            : base(modelBuilder)
        {
        }

        protected override void Seed(WebAppDbContext context)
        {
            //Default Start Version
            context.SchemaInfoes.AddOrUpdate(
                new SchemaInfo
                {
                    Version = WebAppDbContextHelper.RequiredDatabaseVersion
                }
                );
        }
    }
}