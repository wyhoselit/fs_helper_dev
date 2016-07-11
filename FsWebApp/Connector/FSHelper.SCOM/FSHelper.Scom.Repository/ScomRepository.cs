namespace FSHelper.Scom.Repository
{
    #region

    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Data.Common;
    using System.Data.Entity;
    using System.Data.SqlClient;
    using System.Linq;
    using System.Reflection;
    using System.Threading.Tasks;

    using Foreshow.Helper;
    using Foreshow.Helper.Repository;

    using FSHelper.Repo.SqLite;
    using FSHelper.Scom.Model;
    using FSHelper.Scom.Repository.Helper;

    using log4net;

    #endregion

    public partial class ScomRepository : RepositoryBase<ScomDbContext>, IScomRepository
    {
        private static ScomConfiguration _scomConfiguration;

        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        ///     The _cache data.
        /// </summary>
        private ICache _cacheData = new InMemoryCache();

        private TimeSpan _cacheTimeSpan;

        /// <summary>
        ///     The _sql lite cache.
        /// </summary>
        private ISqLiteCacheRepository _sqLiteCache;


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

        private void _scomConfiguration_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            //Logger.Debug("ScomConfiguration Change.");
            if (e.PropertyName.Match("cache"))
            {
                _sqLiteCache.SqLiteConfiguration.DbPath = _scomConfiguration.ScomCachePath;
                _sqLiteCache.SqLiteConfiguration.CacheDbTimeSpan = _scomConfiguration.CacheDatabaseTime;
                _cacheTimeSpan = _scomConfiguration.CacheDatabaseTime;
            }
        }

        public ScomConfiguration ScomConfiguration
        {
            get
            {
                return _scomConfiguration;
            }
        }

        public static string GetSqlConnectionString
        {
            get
            {
                return  _scomConfiguration.ScomDb.ToSqlConnectionString();
            }
        }

        public static DbConnection GetSqlDbConnection
        {
            get
            {
                return new SqlConnection(_scomConfiguration.ScomDb.ToSqlConnectionString());
            }
        }
    }
}