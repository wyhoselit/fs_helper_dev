namespace FsWeb.Repository.Configuration
{
    #region

    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Data.SQLite;
    using System.Drawing;
    using System.IO;
    using System.Linq;

    using Foreshow.Helper;

    using FsDashboard.Model;

    using FsWeb.Models;
    using FsWeb.Repository.Helpers;
    using FsWeb.Repository.Helpers.FsDashboard;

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

            this.SetWebAppDefaultSetting(context, dbFileName);
            this.SetFsDashboardDefaultSetting(context, dbFileName);
            //context.Set<WebAppRepositoryConfig>().Add(new WebAppRepositoryConfig());
            context.WebAppRepositoryConfig.AddOrUpdate(
                             so => so.WebAppRepositoryDbPath,
                             new WebAppRepositoryConfig
                             {
                                 WebAppRepositoryDbPath = dbFileName.GetFolder(),
                                 WebAppCachePath = Path.Combine(dbFileName.GetFolder(), ".Cache"),
                                 DbCacheMinute = 1
                             });

        }

        private void SetFsDashboardDefaultSetting(WebAppDbContext context, string dbFileName)
        {
            context.FsDashboardConfigs.AddOrUpdate(
                so => so.Name,
                new FsDashboardConfig
                {
                    Name = "CachePath",
                    Value = Path.Combine(dbFileName.GetFolder(), ".Cache"),
                    UpdateOn = DateTime.Now
                },
                new FsDashboardConfig
                {
                    Name = "CacheFileName",
                    Value = "FsDashboard",
                    UpdateOn = DateTime.Now
                },
                new FsDashboardConfig
                    {
                        Name = "RepoCacheMinute", Value = "2", UpdateOn = DateTime.Now
                    },
                new FsDashboardConfig
                {
                    Name = "Version",
                    Value = typeof(FsDashboardRepository).Assembly.GetVersion().ToString(),
                    UpdateOn = DateTime.Now
                },
                new FsDashboardConfig
                    {
                        Name = "OnLineColor",
                        Value = Color.LimeGreen.HtmlColor()
                    },
                new FsDashboardConfig
                    {
                        Name = "CriticalColor",
                        Value = Color.MediumVioletRed.HtmlColor()
                    },
                    new FsDashboardConfig
                    {
                        Name = "WarningColor",
                        Value = Color.DarkOrange.HtmlColor()
                    },
                    new FsDashboardConfig
                    {
                        Name = "UnknownColor",
                        Value = Color.Gray.HtmlColor()
                    },
                    new FsDashboardConfig
                    {
                        Name = "InformationColor",
                        Value = Color.DodgerBlue.HtmlColor()
                    },
                    new FsDashboardConfig
                    {
                        Name = "OffLineColor",
                        Value = Color.Crimson.HtmlColor()
                    },
                    new FsDashboardConfig
                        {
                            Name = "ItemForeground",
                            Value= "#DCD8CF"
                        },
                        new FsDashboardConfig
                            {
                                Name = "GagetBackground",
                                Value = "#282827"
                            },
                        new FsDashboardConfig
                        {
                            Name = "GagetForeground",
                            Value = "#E25D33"
                        }

                );
 
        }

        private void SetWebAppDefaultSetting(WebAppDbContext context, string dbFileName)
        {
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