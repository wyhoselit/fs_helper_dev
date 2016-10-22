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
        private static ScomConfiguration _scomConfiguration;
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        ///     The _cache data.
        /// </summary>
        private readonly ICache _cacheData = new InMemoryCache(MethodBase.GetCurrentMethod().Name);

        /// <summary>
        ///     The _sql lite cache.
        /// </summary>
        private readonly ISqLiteCacheRepository _sqLiteCache;

        private TimeSpan _cacheTimeSpan;

        public ScomRepository()
            : this(new ScomConfiguration())
        {
        }

        public ScomRepository(ScomConfiguration scomConfiguration)
        {
            if (scomConfiguration.IsNull())
            {
                Logger.Error("ScomRepository: configuration is null?");
                throw new ArgumentException("Configuration not defined");
            }
            //http://stackoverflow.com/questions/926656/entity-framework-with-nolock

            _cacheTimeSpan = TimeSpan.FromSeconds(5);
            _scomConfiguration = scomConfiguration;
            _sqLiteCache = new SqLiteCacheRepository(_scomConfiguration.ScomCachePath);
            _sqLiteCache.SqLiteConfiguration.CacheDbTimeSpan = _scomConfiguration.CacheDatabaseTime;

            _scomConfiguration.PropertyChanged += _scomConfiguration_PropertyChanged;
        }

        public static string GetSqlConnectionString
        {
            get { return _scomConfiguration.ScomDb.ToSqlConnectionString(); }
        }

        public static DbConnection GetSqlDbConnection
        {
            get { return new SqlConnection(_scomConfiguration.ScomDb.ToSqlConnectionString()); }
        }

        public ScomConfiguration ScomConfiguration
        {
            get { return _scomConfiguration; }
        }

        private void _scomConfiguration_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName.Match("cache"))
            {
                Logger.DebugFormat("_scomConfiguration_PropertyChanged: id: {0}", _scomConfiguration.GetConfigId());
                _sqLiteCache.SqLiteConfiguration.DbPath = _scomConfiguration.ScomCachePath;
                _sqLiteCache.SqLiteConfiguration.CacheDbTimeSpan = _scomConfiguration.CacheDatabaseTime;
                _cacheTimeSpan = _scomConfiguration.CacheDatabaseTime;
                Logger.DebugFormat("_scomConfiguration_PropertyChanged sqLiteCache: {0}", _sqLiteCache.ToJson());
            }
        }
    }
}