namespace FsHelper.Twm.Repository
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Reflection;

    using Foreshow.Helper;

    using FsHelper.Twm.Repository.Model;

    using FSHelper.Repo.SqLite;

    using log4net;

    public class TwmRepository
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        ///     The _cache data.
        /// </summary>
        private ICache _cacheData = new InMemoryCache();

        private TimeSpan _cacheTimeSpan;

        /// <summary>
        ///     The _sql lite cache.
        /// </summary>
        private ISqlLiteCacheRepository _sqlLiteCache;

        private TwmContactConfiguration _configuration;

        public TwmRepository()
            :this(new TwmContactConfiguration())
        {
            
        }


        public TwmRepository(TwmContactConfiguration config)
        {
            if (config.IsNull())
            {
                throw new ArgumentNullException("Configuration is not Defined.");
            }
            _configuration = config;

          
            _sqlLiteCache = new SqlLiteCacheRepository(_configuration.CachePath);
        }

        public List<TwmContact> GetAllContacts()
        {
            return _sqlLiteCache.GetOrSet(
                () =>
                    {
                        var twmContacts =  new List<TwmContact>();

                        return twmContacts;
                    },
                this.GetType().FullName,
                _configuration.CacheDatabaseTime
                
                );
        }

        public TwmContactConfiguration TwmContactConfiguration
        {
            get { return _configuration;}
        }
    }
}
