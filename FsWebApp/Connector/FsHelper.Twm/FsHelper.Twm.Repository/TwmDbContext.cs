using System.Data.Entity;
using System.Reflection;
using Foreshow.Helper.Repository.Model;
using FsHelper.Twm.Repository.Model;

namespace FsHelper.Twm.Repository
{
    [DbConfigurationType(typeof (MultipleDbConfiguration))]
    public class TwmDbContext : DbContext
    {
        public TwmDbContext()
            : base(TwmRepository.GetSqLiteConnection, true)
        {
        }

        public DbSet<TwmDcmsSetting> TwmDcmsSettings { get; set; }
        public DbSet<TwmRepoConfig> TwmRepoConfigs { get; set; } 

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            
            base.OnModelCreating(modelBuilder);
            modelBuilder.Configurations.AddFromAssembly(
                Assembly.GetAssembly(typeof (TwmDbContext))
                );
            //https://github.com/msallin/SQLiteCodeFirst
            //Create Db.
            Database.SetInitializer(new TwmRepositoryInitializer(modelBuilder));
        }
    }
}