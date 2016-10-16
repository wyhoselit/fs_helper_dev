using System;
using System.Data.Entity;
using System.Data.Entity.Migrations;
using System.Data.SQLite;
using Foreshow.Helper;
using FsHelper.Twm.Repository.Model;
using SQLite.CodeFirst;

namespace FsHelper.Twm.Repository
{
    public class TwmRepositoryInitializer
        : SqliteCreateDatabaseIfNotExists<TwmDbContext>
    {
        public TwmRepositoryInitializer(DbModelBuilder modelBuilder) : base(modelBuilder)
        {
        }

        protected override void Seed(TwmDbContext context)
        {
            var dbFileName = ((SQLiteConnection)(context.Database.Connection)).FileName;
            context.TwmRepoConfigs.AddOrUpdate(
                so => so.Name,
                new TwmRepoConfig
                {
                    Name = "TwmRepoDb".ToLower(),
                    Value = dbFileName,
                    UpdateOn = DateTime.Now
                },
                new TwmRepoConfig
                {
                    Name="CacheMinute".ToLower(),
                    Value ="30",
                    UpdateOn = DateTime.Now
                },
                new TwmRepoConfig
                {
                    Name = "Version".ToLower(),
                    Value = GetType().Assembly.GetVersion().ToString(),
                    UpdateOn = DateTime.Now
                }
                );
            context.TwmDcmsSettings.AddOrUpdate(
                so => so.Id,
                new TwmDcmsSetting
                {
                    Active = true,DcmsUrl = "http://localhost:55555/dcms/host.json"
                },
                new TwmDcmsSetting
                {
                    Active = true,
                    DcmsUrl = "http://localhost:55555/dcms/database.json"
                }, new TwmDcmsSetting
                {
                    Active = true,
                    DcmsUrl = "http://localhost:55555/dcms/ap.json"
                }
                );

            //base.Seed(context);
        }
    }
}