using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Dynamic;
using System.Linq;
using System.Reflection;
using System.Threading;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsDashboard.Model;
using FsWeb.Repository.Helpers;
using FsWeb.Repository.Helpers.FsDashboard;
using FSHelper.Repo.SqLite;
using log4net;
using Timer = System.Timers.Timer;

namespace FsWeb.Repository
{

    #region

    #endregion

    public partial class FsDashboardRepository : IFsDashboardRepository
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private static readonly object CacheLockObject = new object();
        private ReaderWriterLockSlim ReaderWriterLock = new ReaderWriterLockSlim(LockRecursionPolicy.SupportsRecursion);
        //ReaderWriterLock.EnterReadLock();  
         //ReaderWriterLock.ExitReadLock();
         //ReaderWriterLock.WaitingReadCount
        private static IWebAppRepository _webAppRepo;
        public static readonly Version Version = typeof (FsDashboardRepository).Assembly.GetName().Version;
        private static string _TAG = MethodBase.GetCurrentMethod().DeclaringType.Name;

        //private readonly FsDashboardEngine _dashboardEngine;
        private readonly Timer _timerPerformance = new Timer();
        private readonly Timer _timerHealthState = new Timer();
        private readonly Timer _timerAlert = new Timer();
        private readonly Timer _timerExtraData = new Timer();
        //private static Dictionary<string, string> _fsdbConfig;

        private static readonly int _maxParallel = Convert.ToInt32(Math.Ceiling((Environment.ProcessorCount*0.75)*1.0));

        //private bool _autoUpdateCache;
        //private long _autoUpdateRateSec = 60;
        //private bool _updating;
        private DateTime _saveDbTime;
        private SemaphoreSlim semaphoreSlim = new SemaphoreSlim(1);
        private static readonly ICache _cacheData = new InMemoryCache(MethodBase.GetCurrentMethod().DeclaringType?.Name ?? "DefaultCache");


        public ICache CacheData => _cacheData;

        /// <summary>
        ///     The _sqLite cache.
        /// </summary>
        private static ISqLiteCacheRepository _sqLiteCache;

        /// <summary>
        ///     The _configuration.
        /// </summary>
        private readonly DashboardConfiguration _configuration = new DashboardConfiguration();

        public FsDashboardRepository(IWebAppRepository webAppRepo)
        {
            if (webAppRepo.IsNull())
            {
                Logger.Error("webAppRepo Null?");
                throw new ArgumentNullException("webAppRepo");
            }
            _webAppRepo = webAppRepo;
            
            //Logger.Debug($"FsDashboardRepository: _TAG={_TAG}");
            //other cache
            //fsAlertCache

            _configuration = _configuration.ToDashboardConfiguration(_webAppRepo);
            _sqLiteCache = new SqLiteCacheRepository(_configuration.SQLiteCachePath);
            _sqLiteCache.SqLiteConfiguration.CacheDbTimeSpan = _configuration.CacheRepoTime;

            //_dashboardEngine = new FsDashboardEngine(_webAppRepo);
            //_fsdbConfig = _webAppRepo.GetFsDashboardConfigCache();
            Logger.Info($"FsDashboardRepository Current Version: {Version}");
            _timerPerformance.Elapsed += _timer_PerformanceElapsed;
            _timerHealthState.Elapsed += _timer_HealthStateElapsed;
            _timerAlert.Elapsed += _timer_AlertElapsed;
            _timerExtraData.Elapsed += _timer_ExtraDataElapsed;
            //_webAppRepo.Configuration.PropertyChanged += WebRepoConfiguration_PropertyChanged;
            _configuration.PropertyChanged += FsDashboardConfig_PropertyChanged;
        }

        private void FsDashboardConfig_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName.Match("AutoUpdate"))
            {
                StartUpdateCache();
            }
        }

        private void WebRepoConfiguration_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            // WerbRepoConfigChanged.
        }

        public static Dictionary<string, string> FsDbConfig => _webAppRepo.GetFsDashboardConfig();
        public static ExpandoObject FsDbConfigObject => _webAppRepo.GetFsDashboardConfigObject();

        public static int MaxParallel => Convert.ToInt32(Math.Ceiling((Environment.ProcessorCount*0.75)*1.0));

        public List<CacheInformation> GetCacheStatus()
        {
            //return _dashboardEngine.GetCacheStatus();
            var cacheInfo = new List<CacheInformation>();
            if (_configuration.UseSqLiteCache)
            {
                cacheInfo.AddRange(_sqLiteCache.GetCacheInformations()
                    );
            }
            cacheInfo.AddRange(
                _cacheData.CacheStatus()
                );
            // add Perf Cache
            cacheInfo.AddRange(
                fsPerfCache.CacheStatus()
                );
            cacheInfo.AddRange(
                fsAlertCache.CacheStatus()
                );
            cacheInfo.AddRange(
                fsHealthStateCache.CacheStatus()
                );
            cacheInfo.AddRange(GetExtraDataCacheStatus());

            //cacheInfo.AddRange(
            //    _dashboardEngine.GetCacheStatus()
            //    );
            //cacheInfo.AddRange(_dashboardEngine.GetCacheStatus());
            return cacheInfo.OrderBy(o => o.DataId).ToList();
        }

        public List<CacheInformation> CleanCache()
        {
            fsPerfCache.CleanCache();
            fsHealthStateCache.CleanCache();
            fsAlertCache.CleanCache();
            _cacheData.CleanCache();
            _sqLiteCache.CleanCacheHistory();
            //_dashboardEngine.CleanCache();
            CleanExtraDataCache();
            return GetCacheStatus();
        }

        public FsDbPerformanceInfo FsDbPerformanceInfo()
        {
            return new FsDbPerformanceInfo();
        }

        /// <summary>
        ///     Gets the configuration.
        /// </summary>
        public virtual DashboardConfiguration Configuration
        {
            get { return _configuration.ToDashboardConfiguration(_webAppRepo); }
        }
    }
}