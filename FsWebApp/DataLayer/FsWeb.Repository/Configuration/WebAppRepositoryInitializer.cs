using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsWeb.Repository.Configuration
{
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.IO;

    using Foreshow.Helper;

    using FsWeb.Models;
    using FsWeb.Repository.Helpers;

    using SQLite.CodeFirst;
    //https://github.com/msallin/SQLiteCodeFirst
    public class WebAppRepositoryInitializer : SqliteCreateDatabaseIfNotExists<WebAppDbContext>
    {
        public static int RequiredDatabaseVersion = 1;
        public WebAppRepositoryInitializer(DbModelBuilder modelBuilder)
            : base(modelBuilder)
        {
        }


        protected override void Seed(WebAppDbContext context)
        {
            var dbFileName = ((System.Data.SQLite.SQLiteConnection)(context.Database.Connection)).FileName;

            context.WebAppRepositoryConfig.AddOrUpdate(
                so => so.WebAppRepositoryDbPath,
                new WebAppRepositoryConfig
                {
                    WebAppRepositoryDbPath = dbFileName.GetFolder(),
                    WebAppCachePath = Path.Combine(dbFileName.GetFolder(), ".Cache"),
                    DbCacheMinute = 1
                }
                );
            //context.Set<WebAppRepositoryConfig>().Add(new WebAppRepositoryConfig());
        }

        public void Initialize()
        {
            //http://hintdesk.com/sqlite-with-entity-framework-code-first-and-migration/
            using (WebAppDbContext webAppContext = new WebAppDbContext())
            {
                int currentVersion = 0;
                if (webAppContext.SchemaInfoes.Count() > 0)
                    currentVersion = webAppContext.SchemaInfoes.Max(x => x.Version);
                var sqliteHelper = new WebAppContextHelper();
                while (currentVersion < RequiredDatabaseVersion)
                {
                    currentVersion++;
                    foreach (string migration in sqliteHelper.Migrations[currentVersion])
                    {
                        webAppContext.Database.ExecuteSqlCommand(migration);
                    }
                    webAppContext.SchemaInfoes.Add(new SchemaInfo() { Version = currentVersion });
                    webAppContext.SaveChanges();
                }
            }

        }
    }
}
