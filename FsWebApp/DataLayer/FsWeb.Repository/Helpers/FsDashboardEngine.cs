// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FsDashboardEngine.cs" company="">
//   
// </copyright>
// <summary>
//   The fs dashboard engine.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsDashboard.Model;
using FsWeb.Repository.Helpers.FsDashboard;
using FSHelper.Repo.SqLite;
using log4net;

namespace FsWeb.Repository.Helpers
{

    #region

    #endregion

    /// <summary>
    ///     The fs dashboard engine.
    /// </summary>
    [Obsolete("Direct from FsDashboardRepository")]
    public partial class FsDashboardEngine
    {
        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        ///     The _cache data.
        /// </summary>
        //private static readonly ICache _cacheData = new InMemoryCache(MethodBase.GetCurrentMethod().Name);

        /// <summary>
        ///     The _sq lite cache.
        /// </summary>
        private static ISqLiteCacheRepository _sqLiteCache;

        /// <summary>
        ///     The _configuration.
        /// </summary>
        private readonly DashboardConfiguration _configuration = new DashboardConfiguration();

        private readonly IWebAppRepository _webAppRepo;
        private bool isDataChanged;

        /// <summary>
        ///     Initializes a new instance of the <see cref="FsDashboardEngine" /> class.
        ///     Initializes a new instance of the <see cref="FsDashboardRepository" /> class.
        /// </summary>
        public FsDashboardEngine()
            : this(new WebAppRepository())
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="FsDashboardEngine" /> class.
        ///     Initializes a new instance of the <see cref="FsDashboardRepository" /> class.
        /// </summary>
        /// <param name="configuration">
        ///     The configuration.
        /// </param>
        /// <param name="webAppRepository">WebAppRepository</param>
        /// <exception cref="ArgumentNullException">
        /// </exception>
        public FsDashboardEngine(IWebAppRepository webAppRepository)
        {
            if (webAppRepository.IsNull())
            {
                Logger.Error("webAppRepository is null?");
                throw new ArgumentNullException("webAppRepository");
            }

            _webAppRepo = webAppRepository;
            _configuration = _configuration.ToDashboardConfiguration(webAppRepository);
            _configuration.PropertyChanged += _configuration_PropertyChanged;

            _sqLiteCache = new SqLiteCacheRepository(_configuration.SQLiteCachePath);
            _sqLiteCache.SqLiteConfiguration.CacheDbTimeSpan = _configuration.CacheRepoTime;
        }

        /// <summary>
        ///     Gets the configuration.
        /// </summary>
        public virtual DashboardConfiguration Configuration
        {
            get { return _configuration; }
        }

        public List<CacheInformation> GetCacheStatus()
        {
            var cacheInfo = new List<CacheInformation>();
            if (_configuration.UseSqLiteCache)
            {
                cacheInfo.AddRange(_sqLiteCache.GetCacheInformations()
                    );
            }
            //cacheInfo.AddRange(
            //    _cacheData.CacheStatus()
            //    );
            return cacheInfo.OrderBy(o => o.DataId).ToList();
        }

        public List<CacheInformation> CleanCache()
        {
            //_cacheData.CleanCache();
            _sqLiteCache.CleanCacheHistory();
            return GetCacheStatus();
        }

        /// <summary>
        ///     The _configuration_ property changed.
        /// </summary>
        /// <param name="sender">
        ///     The sender.
        /// </param>
        /// <param name="e">
        ///     The e.
        /// </param>
        private void _configuration_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName.Match("Cache"))
            {
                // Logger.Debug(this.GetType().FullName + " Configuration Change. Reset SqlLiteRepo.");
                _sqLiteCache = new SqLiteCacheRepository(_configuration.SQLiteCachePath);
                _sqLiteCache.SqLiteConfiguration.CacheDbTimeSpan = _configuration.CacheRepoTime;

                Logger.DebugFormat("FsDashboardEngine: _configuration_PropertyChanged: {0}", _sqLiteCache.ToJson());
            }
        }
    }
}