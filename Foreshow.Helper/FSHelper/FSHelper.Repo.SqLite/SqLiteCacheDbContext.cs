// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SqlLiteCacheDbContext.cs" company="">
//   
// </copyright>
// <summary>
//   The sql lite cache db context.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System.Data.Entity;
using System.Reflection;
using Foreshow.Helper.Repository.Model;
using FSHelper.Repo.SqLite.Model;
using SQLite.CodeFirst;

namespace FSHelper.Repo.SqLite
{

    #region

    #endregion

    /// <summary>
    ///     The sql lite cache db context.
    ///     https://msdn.microsoft.com/en-us/data/jj680699
    /// </summary>
    [DbConfigurationType(typeof (MultipleDbConfiguration))]
    public class SqLiteCacheDbContext : DbContext
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="SqLiteCacheDbContext" /> class.
        ///     http://stackoverflow.com/questions/22101150/sqlite-ef6-programmatically-set-connection-string-at-runtime/23105811#23105811
        ///     http://stackoverflow.com/questions/20460357/problems-using-entity-framework-6-and-sqlite
        ///     https://msdn.microsoft.com/en-us/data/jj680699
        ///     http://hintdesk.com/sqlite-with-entity-framework-code-first-and-migration/
        ///     https://github.com/msallin/SQLiteCodeFirst
        ///     https://www.sqlite.org/pragma.html
        ///     SQL extension specific to SQLite and used to modify the operation of the SQLite library or to query the SQLite
        ///     library for internal (non-table) data.
        /// </summary>
        public SqLiteCacheDbContext()
            : base(SqLiteCacheRepository.GetSQLiteConnection, true)
        {
        }

        public DbSet<CacheHistory> CacheHistory { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            var sqliteConnectionInitializer = new SqliteCreateDatabaseIfNotExists<SqLiteCacheDbContext>(modelBuilder);
            Database.SetInitializer(sqliteConnectionInitializer);

            // Overrides for the convention-based mappings.
            // We're assuming that all our fluent mappings are declared in this assembly.
            modelBuilder.Configurations.AddFromAssembly(Assembly.GetAssembly(typeof (SqLiteCacheDbContext)));
        }
    }
}