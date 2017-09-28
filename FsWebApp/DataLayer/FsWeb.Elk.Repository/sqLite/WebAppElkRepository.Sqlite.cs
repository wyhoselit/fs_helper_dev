using System;
using System.Data.SQLite;

namespace FsWeb.Elk.Repository
{
    public partial class WebAppElkRepository
    {
        private WebAppDbContext WebAppDbContext
        {
            get
            {
                
                var dbContext = _configuration.AmbientDbContextLocator.Get<WebAppDbContext>();

                if (dbContext == null)
                {
                    var exp =
                        new InvalidOperationException("No ambient DbContext of type SqLiteCacheDbContext found. " +
                                                      "This means that this repository method has been called outside of the scope of a DbContextScope. " +
                                                      "A repository must only be accessed within the scope of a DbContextScope, " +
                                                      "which takes care of creating the DbContext instances that the repositories need and making them available as ambient contexts. " +
                                                      "This is what ensures that, for any given DbContext-derived type, " +
                                                      "the same instance is used throughout the duration of a business transaction. " +
                                                      "To fix this issue, use IDbContextScopeFactory in your top-level business logic service method " +
                                                      "to create a DbContextScope that wraps the entire business transaction that your service method implements. " +
                                                      "Then access this repository within that scope. Refer to the comments in the IDbContextScope.cs file for more details.");
                    Logger.Error("Operation Exception.", exp);
                    throw exp;
                }

                return dbContext;
            }
        }


        public static SQLiteConnection GetSqLiteConnection => new SQLiteConnection
        {
            ////http://stackoverflow.com/questions/19111064/cannot-use-sqlite-wal-mode
            /// https://www.sqlite.org/wal.html
            /// SQLite is pretty performant but in singlethreaded and/or read-mostly environment.
            /// It starts choking once you have many threads that need to also write data, new WAL mode helps, 
            /// but it wont be as good as your generic SQL database server. But at that point you probably have either 
            /// pretty complicated queries or push thousands requests per sec

            ConnectionString =
                new SQLiteConnectionStringBuilder
                {
                    DataSource =
                        _configuration
                            .WebAppRepositoryDbPath,
                    ForeignKeys = true,
                    DateTimeFormat =
                        SQLiteDateFormats
                            .UnixEpoch,
                    DateTimeKind =
                        DateTimeKind.Utc,
                    JournalMode = SQLiteJournalModeEnum.Wal
                }
                    .ConnectionString
        };
    }
}
