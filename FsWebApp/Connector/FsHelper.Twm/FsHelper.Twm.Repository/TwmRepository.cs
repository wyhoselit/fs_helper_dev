namespace FsHelper.Twm.Repository
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Reflection;

    using Foreshow.Helper;

    using FsHelper.Twm.Repository.Model;

    using log4net;

    #endregion

    public class TwmRepository
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        ///     The _cache data.
        /// </summary>
        private ICache _cacheData = new InMemoryCache();

        private TimeSpan _cacheTimeSpan;

        private TwmContactConfiguration _configuration;

        public TwmRepository()
            : this(new TwmContactConfiguration())
        {
        }

        public TwmRepository(TwmContactConfiguration config)
        {
            if (config.IsNull())
            {
                throw new ArgumentNullException("Configuration is not Defined.");
            }
            _configuration = config;
        }

        public List<TwmContact> GetAllContacts()
        {
            return _cacheData.GetOrSet(
                () =>
                    {
                        var twmContacts = new List<TwmContact>();
                        Logger.DebugFormat("GetAllContacts {0}. Memory Cache Until {1}",
                                            this.GetType().FullName,
                                           DateTime.Now.Add(_configuration.CacheDatabaseTime));

                        return twmContacts;
                    },
                this.GetType().FullName,
                _configuration.CacheDatabaseTime);
        }

        public TwmContactConfiguration TwmContactConfiguration
        {
            get
            {
                return _configuration;
            }
        }
    }
}