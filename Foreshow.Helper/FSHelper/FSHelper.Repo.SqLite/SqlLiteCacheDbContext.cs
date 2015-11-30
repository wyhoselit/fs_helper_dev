// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SqlLiteCacheDbContext.cs" company="">
//   
// </copyright>
// <summary>
//   The sql lite cache db context.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace FSHelper.Repo.SqLite
{
    #region

    using System.CodeDom;
    using System.Data.Common;
    using System.Data.Entity;
    using System.Data.SQLite;

    using FSHelper.Repo.SqLite.Model;

    using SQLite.CodeFirst;

    #endregion

    /// <summary>
    /// The sql lite cache db context.
    /// https://msdn.microsoft.com/en-us/data/jj680699
    /// </summary>
    [DbConfigurationType(typeof(SqLiteConfiguration))] 
    public class SqlLiteCacheDbContext : DbContext
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SqlLiteCacheDbContext"/> class.
        /// http://stackoverflow.com/questions/22101150/sqlite-ef6-programmatically-set-connection-string-at-runtime/23105811#23105811
        /// http://stackoverflow.com/questions/20460357/problems-using-entity-framework-6-and-sqlite
        /// https://msdn.microsoft.com/en-us/data/jj680699
        /// http://hintdesk.com/sqlite-with-entity-framework-code-first-and-migration/
        /// https://github.com/msallin/SQLiteCodeFirst
        /// https://www.sqlite.org/pragma.html
        ///  SQL extension specific to SQLite and used to modify the operation of the SQLite library or to query the SQLite library for internal (non-table) data. 
        /// </summary>
        public SqlLiteCacheDbContext()
            : base(
                new SQLiteConnection
                    {
                        ConnectionString =
                            new SQLiteConnectionStringBuilder
                                {
                                    DataSource =
                                        SqlLiteCacheRepository
                                        .GetSqlConnectionString, 
                                    ForeignKeys = true
                                }.ConnectionString
                    }, 
                true)
        {
        }
        public DbSet<CacheHistory> CacheHistory { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            

            var sqliteConnectionInitializer = new SqliteCreateDatabaseIfNotExists<SqlLiteCacheDbContext>(modelBuilder);
            Database.SetInitializer(sqliteConnectionInitializer);
        }
    }
}