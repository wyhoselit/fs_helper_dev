using System;
using System.ComponentModel;
using System.Data.Common;
using System.Data.SqlClient;
using System.Reflection;
using Foreshow.Helper;
using Foreshow.Helper.Repository;
using FSHelper.Repo.SqLite;
using FSHelper.Scom.Model;
using FSHelper.Scom.Repository.Helper;
using log4net;

namespace FSHelper.Scom.Repository
{

    #region

    #endregion

    public partial class ScomRepository : RepositoryBase<ScomDbContext>, IScomRepository
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        ///     The _cache data.
        /// </summary>
        private ICache _cacheData ;

        /// <summary>
        ///     The _sql lite cache.
        /// </summary>
        private ISqLiteCacheRepository _sqLiteCache;

        private TimeSpan _cacheTimeSpan;

        public ScomRepository()
            : this(new ScomConfiguration())
        {
        }
        public ScomRepository(ScomConfiguration scomConfiguration)
            :this(scomConfiguration, new InMemoryCache(MethodBase.GetCurrentMethod().DeclaringType?.Name ?? "DefaultCache"), null)
        {
            
        }
        public ScomRepository(ScomConfiguration scomConfiguration, ICache memCache, ISqLiteCacheRepository sqlCache)
        {
            if (scomConfiguration.IsNull())
            {
                Logger.Error("ScomRepository: configuration is null?");
                throw new ArgumentException("Configuration not defined");
            }
            //http://stackoverflow.com/questions/926656/entity-framework-with-nolock
            _cacheData = memCache ?? new InMemoryCache(MethodBase.GetCurrentMethod().DeclaringType?.Name ?? "DefaultCache");
            _cacheTimeSpan = TimeSpan.FromSeconds(5);
            ScomConfiguration = scomConfiguration;

            DataContext.ChangeDatabase(ScomConfiguration.ScomDb);

            _sqLiteCache = sqlCache ?? new SqLiteCacheRepository(ScomConfiguration.ScomCachePath);
            _sqLiteCache.SqLiteConfiguration.CacheDbTimeSpan = ScomConfiguration.CacheDatabaseTime;


            ScomConfiguration.PropertyChanged += _scomConfiguration_PropertyChanged;
        }

        public string GetSqlConnectionString
        {
            get { return ScomConfiguration.ScomDb.ToSqlConnectionString(); }
        }

        public DbConnection GetSqlDbConnection
        {
            get { return new SqlConnection(ScomConfiguration.ScomDb.ToSqlConnectionString()); }
        }

        public ScomConfiguration ScomConfiguration { get; }
        public void Dispose()
        {
            Logger.Debug($"ScomRepository: Dispose.");
            if (_cacheData != null)
            {
                _cacheData.Dispose();
                _cacheData = null;
            }
            if(_sqLiteCache != null)
            {
                _sqLiteCache.Dispose();
                _sqLiteCache = null;
            }
        }

        private void _scomConfiguration_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName.Match("cache"))
            {
                Logger.DebugFormat("_scomConfiguration_PropertyChanged: id: {0}", ScomConfiguration.GetConfigId());
                _sqLiteCache.SqLiteConfiguration.DbPath = ScomConfiguration.ScomCachePath;
                _sqLiteCache.SqLiteConfiguration.CacheDbTimeSpan = ScomConfiguration.CacheDatabaseTime;
                _cacheTimeSpan = ScomConfiguration.CacheDatabaseTime;
                Logger.DebugFormat("_scomConfiguration_PropertyChanged sqLiteCache: {0}", _sqLiteCache.ToJson());
            }
            if (e.PropertyName.Match("ScomDb"))
            {
                DataContext.ChangeDatabase(ScomConfiguration.ScomDb);
            }
        }
    }
}