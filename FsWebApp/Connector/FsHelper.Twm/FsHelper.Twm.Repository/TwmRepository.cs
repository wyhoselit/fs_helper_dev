using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Reflection;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using Foreshow.Helper.Repository;
using FsHelper.Twm.Repository.Model;
using log4net;

namespace FsHelper.Twm.Repository
{
    #region

    

    #endregion

    public partial class TwmRepository : RepositoryBase<TwmDbContext>
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private static readonly object CacheLockObject = new object();
        private static TwmContactConfiguration _configuration;

        /// <summary>
        ///     The _cache data.
        /// </summary>
        private readonly ICache _cacheData = new InMemoryCache();

        private TimeSpan _cacheTimeSpan;

        public TwmRepository()
            : this(new TwmContactConfiguration())
        {
        }

        public TwmRepository(string dbPath)
            : this(new TwmContactConfiguration {RepositoryDbPath = dbPath})
        {
        }

        public TwmRepository(TwmContactConfiguration config)
        {
            if (config.IsNull())
            {
                throw new ArgumentNullException("Configuration is not Defined.");
            }
            Logger.Debug($"Create TwmRepository: {config.ToJson()}");
            _configuration = config;
        }

        public TwmContactConfiguration TwmContactConfiguration
        {
            get { return _configuration; }
        }

        

        public OperationStatus SaveDbChanges()
        {

            var opStatus = new OperationStatus { Status = true };
            lock (CacheLockObject)
            {
                try
                {
                    opStatus.RecordsAffected = DataContext.SaveChanges();
                    _dirty = false;
                    return opStatus;
                }
                catch (Exception exp)
                {
                    return OperationStatus.CreateFromException("SaveDbChanges: Error", exp);
                }
                
            }
        }


        public static SQLiteConnection GetSqLiteConnection
        {
            get
            {
                var checkFolder = _configuration.RepositoryDbPath.GetFolder();
                if (!Directory.Exists(checkFolder))
                {
                    Directory.CreateDirectory(checkFolder);
                }

                return new SQLiteConnection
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
                                    .RepositoryDbPath,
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

    }
}