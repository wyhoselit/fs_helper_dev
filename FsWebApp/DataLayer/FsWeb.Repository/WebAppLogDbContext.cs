namespace FsWeb.Repository
{
    #region

    using System.Data.Entity;

    using Foreshow.Helper.Repository.Model;

    using FsWeb.Models;

    using SQLite.CodeFirst;

    #endregion

    [DbConfigurationType(typeof(MultipleDbConfiguration))]
    public class WebAppLogDbContext : DbContext
    {
        public WebAppLogDbContext()
            : base(WebAppLogRepository.GetSQLiteConnection, true)
        {
        }

        public DbSet<Log4netDebug> Log4NetDebugs { get; set; }
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            var sqliteConnectionInitializer = new SqliteCreateDatabaseIfNotExists<WebAppLogDbContext>(modelBuilder);
            Database.SetInitializer(sqliteConnectionInitializer);
        }

    }
}