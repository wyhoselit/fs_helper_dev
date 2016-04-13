// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FsDashboardEngine.cs" company="">
//   
// </copyright>
// <summary>
//   The fs dashboard engine.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace FsWeb.Repository.Helpers
{
    #region

    using System;
    using System.ComponentModel;
    using System.Reflection;
    using System.Threading;

    using Foreshow.Helper;

    using FsWeb.Repository.Helpers.FsDashboard;

    using FSHelper.Repo.SqLite;

    using global::FsDashboard.Model;

    using log4net;

    #endregion

    /// <summary>
    ///     The fs dashboard engine.
    /// </summary>
    public partial class FsDashboardEngine
    {
        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        ///     The _cache data.
        /// </summary>
        private static ICache _cacheData = new InMemoryCache();


        private bool isDataChanged;

        /// <summary>
        ///     The _sq lite cache.
        /// </summary>
        private static ISqlLiteCacheRepository _sqLiteCache;

        private IWebAppRepository _webAppRepo;

        /// <summary>
        ///     The _configuration.
        /// </summary>
        private readonly DashboardConfiguration _configuration;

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
        /// <exception cref="ArgumentNullException">
        /// </exception>
        public FsDashboardEngine(IWebAppRepository webAppRepository)
        {
            if (webAppRepository.IsNull())
            {
                Logger.Error("configuration is null?");
                throw new ArgumentNullException("webAppRepository");
            }
            _webAppRepo = webAppRepository;
            this._configuration = webAppRepository.ToDashboardConfiguration();
            this._configuration.PropertyChanged += this._configuration_PropertyChanged;
            _sqLiteCache = new SqlLiteCacheRepository(this._configuration.SQLiteCachePath);
            _sqLiteCache.SqLiteConfiguration.CacheDbTimeSpan = this._configuration.CacheRepoTime;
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
                _sqLiteCache = new SqlLiteCacheRepository(this._configuration.SQLiteCachePath);
                _sqLiteCache.SqLiteConfiguration.CacheDbTimeSpan = this._configuration.CacheRepoTime;
            }
        }

        /// <summary>
        ///     Gets the configuration.
        /// </summary>
        public virtual DashboardConfiguration Configuration
        {
            get
            {
                return this._configuration;
            }
        }
    }
}