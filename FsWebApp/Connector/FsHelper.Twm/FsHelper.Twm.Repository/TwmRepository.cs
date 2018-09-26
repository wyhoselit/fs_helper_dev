using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Reflection;
using System.Threading;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using Foreshow.Helper.Repository;
using FsHelper.Twm.Repository.Model;
using log4net;

namespace FsHelper.Twm.Repository
{

    #region

    #endregion

    public partial class TwmRepository : RepositoryBase<TwmDbContext>, ITwmRepository
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private static readonly object CacheLockObject = new object();
        private static TwmContactConfiguration _configuration;
        public static readonly Version Version = typeof(TwmRepository).Assembly.GetName().Version;
        /// <summary>
        ///     The _cache data.
        /// </summary>
        private ICache _cacheData;

        private static ReaderWriterLockSlim ReaderWriterLock = new ReaderWriterLockSlim(LockRecursionPolicy.SupportsRecursion);

        private TimeSpan _cacheTimeSpan;

        public TwmRepository()
            : this(new TwmContactConfiguration(), new InMemoryCache("TwmRepositoryDefault"))
        {
        }

        public TwmRepository(string dbPath)
            : this(new TwmContactConfiguration {RepositoryDbPath = dbPath}, new InMemoryCache("TwmRepositoryDefault"))
        {
        }
        public TwmRepository(TwmContactConfiguration config)
            :this(config, new InMemoryCache("TwmRepositoryDefault"))
        { }

        public TwmRepository(TwmContactConfiguration config, ICache memCache)
        {
            if (config.IsNull())
            {
                throw new ArgumentNullException("Configuration is not Defined.");
            }

            _cacheData = memCache ?? new InMemoryCache("TwmRepositoryNullDefault");
            Logger.Info($"TwmRepository Current Version: {Version} {MethodBase.GetCurrentMethod().DeclaringType?.Name ?? "TwmRepository"}");
            
            _configuration = config;

            UpdateRepoConfig();
        }

        
        public TwmContactConfiguration TwmContactConfiguration
        {
            get { return _configuration; }
        }
        public static int MaxParallel => Convert.ToInt32(Math.Ceiling((Environment.ProcessorCount * 0.75) * 1.0));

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

        public OperationStatus SaveDbChanges()
        {
            var opStatus = new OperationStatus {Status = true};

            lock (CacheLockObject)
            {
                try
                {
                    if (DataContext.Database.Connection.State.HasFlag(ConnectionState.Open))
                    {
                        opStatus.RecordsAffected = DataContext.SaveChanges();
                        _dirty = false;
                    }
                    else
                    {
                        opStatus.Status = false;
                        opStatus.Message = "Db Connection not open";
                    }
                    return opStatus;
                }
                catch (Exception exp)
                { 
                    Logger.Error("TwmRepo.SaveDbChanges: Error", exp);
                    return OperationStatus.CreateFromException("SaveDbChanges: Error", exp);
                }
            }
        }
        public void Dispose()
        {
            Logger.Debug($"TwmRepository: Dispose");
            if (_cacheData != null)
            {
                _cacheData.Dispose();
                _cacheData = null;
            }
        }
    }
}