namespace FsWeb.Repository
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Reflection;
    using System.Timers;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    using FsWeb.Repository.Helpers;

    using log4net;

    #endregion

    public partial class FsDashboardRepository : IFsDashboardRepository
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private static readonly object CacheLockObject = new object();

        private static IWebAppRepository _webAppRepo;

        private FsDashboardEngine _dashboardEngine;

        private static Dictionary<string, string> _fsdbConfig;

        private bool _autoUpdateCache;

        private long _autoUpdateRateSec = 60;

        private Timer _timer = new Timer();

        public FsDashboardRepository(IWebAppRepository webAppRepo)
        {
            if (webAppRepo.IsNull())
            {
                throw new ArgumentNullException("configuration null?");
            }
            _webAppRepo = webAppRepo;
            _dashboardEngine = new FsDashboardEngine(_webAppRepo);
            _fsdbConfig = _webAppRepo.GetFsDashboardConfigCache();

            _timer.Elapsed += _timer_Elapsed;
            UpdateConfig();
        }

        #region updateCache

        private void _timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            this.UpdateCache();
        }

        public OperationStatus UpdateCache()
        {
            var optStatus = new OperationStatus { Status = true };
            try
            {
                var allPerf = _dashboardEngine.GetFsDbPerformanceFromAsync();
                var allHealth = _dashboardEngine.GetAllFsDbHealthStateList;
                optStatus.Message = "Data Information ".Add(
                    "Number of Perf: " + allPerf.Count,
                    "Number of HealthState: " + allHealth.Count);
                Logger.Debug(optStatus.Message);

                return optStatus;
            }
            catch (Exception exp)
            {
                Logger.Error("Get All Data Problem.", exp);
                return OperationStatus.CreateFromException("Get All Data Problem.", exp);
            }
        }

        private void UpdateConfig()
        {
            var fsdbConfig = _webAppRepo.GetFsDashboardConfig();
            _autoUpdateCache = (fsdbConfig.ContainsKey("AutoUpdateCache")
                                && fsdbConfig["AutoUpdateCache"] == true.ToString());
            if (fsdbConfig.ContainsKey("AutoUpdateRateSec"))
            {
                long updateRate;
                fsdbConfig["AutoUpdateRateSec"].TryParseOrDefault(out updateRate);
                if (updateRate > 1)
                {
                    if (_autoUpdateRateSec != updateRate)
                    {
                        _autoUpdateRateSec = updateRate;
                        //reset timer;
                    }
                }
            }
        }

        public void StartUpdateCache()
        {
            UpdateConfig();

            if (_timer.Enabled)
            {
                this.StopUpdateCache();
            }

            if (_autoUpdateCache)
            {
                _timer.Interval = _autoUpdateRateSec;
                _timer.Start();
            }
        }

        public void StopUpdateCache()
        {
            lock (CacheLockObject)
            {
                if (_timer.Enabled)
                {
                    _timer.Stop();
                }
            }
        }

        #endregion

        public static Dictionary<string, string> FsDbConfig
        {
            get
            {
                return _fsdbConfig;
            }
        }
    }
}