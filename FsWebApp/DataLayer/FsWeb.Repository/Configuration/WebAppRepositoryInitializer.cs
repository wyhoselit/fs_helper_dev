namespace FsWeb.Repository.Configuration
{
    #region

    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Data.SQLite;
    using System.IO;
    using System.Linq;

    using Foreshow.Helper;

    using FsWeb.Models;
    using FsWeb.Repository.Helpers;

    using SQLite.CodeFirst;

    #endregion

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
            var dbFileName = ((SQLiteConnection)(context.Database.Connection)).FileName;

            context.WebAppSettings.AddOrUpdate(
                so => so.Name,
                new WebAppSetting
                    {
                        Name = "WebAppCachePath",
                        Value = Path.Combine(dbFileName.GetFolder(), ".Cache"),
                        UpdateOn = DateTime.Now
                    },
                new WebAppSetting { Name = "DbCacheMinute", Value = "1", UpdateOn = DateTime.Now },
                new WebAppSetting
                    {
                        Name = "Version",
                        Value = this.GetType().Assembly.GetVersion().ToString(),
                        UpdateOn = DateTime.Now
                    },
                new WebAppSetting { Name = "LocalDbPath", Value = dbFileName.GetFolder(), UpdateOn = DateTime.Now });
            context.WebAppRepositoryConfig.AddOrUpdate(
                so => so.WebAppRepositoryDbPath,
                new WebAppRepositoryConfig
                    {
                        WebAppRepositoryDbPath = dbFileName.GetFolder(),
                        WebAppCachePath = Path.Combine(dbFileName.GetFolder(), ".Cache"),
                        DbCacheMinute = 1
                    });
            //context.Set<WebAppRepositoryConfig>().Add(new WebAppRepositoryConfig());
        }

        public void Initialize()
        {
            //http://hintdesk.com/sqlite-with-entity-framework-code-first-and-migration/
            using (WebAppDbContext webAppContext = new WebAppDbContext())
            {
                int currentVersion = 0;
                if (webAppContext.SchemaInfoes.Count() > 0)
                {
                    currentVersion = webAppContext.SchemaInfoes.Max(x => x.Version);
                }
                var sqliteHelper = new WebAppContextHelper();
                while (currentVersion < RequiredDatabaseVersion)
                {
                    currentVersion++;
                    foreach (string migration in sqliteHelper.Migrations[currentVersion])
                    {
                        webAppContext.Database.ExecuteSqlCommand(migration);
                    }
                    webAppContext.SchemaInfoes.Add(new SchemaInfo { Version = currentVersion });
                    webAppContext.SaveChanges();
                }
            }
        }
    }
}