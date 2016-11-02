using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsDashboard.Model.ViewModel;
using FsWeb.Repository.Helpers;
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
        private static IWebAppRepository _webAppRepo;
        public static readonly Version Version = Assembly.GetEntryAssembly().GetName().Version;
        private readonly FsDashboardEngine _dashboardEngine;
        private readonly Timer _timer = new Timer();
        //private static Dictionary<string, string> _fsdbConfig;

        private bool _autoUpdateCache;
        private long _autoUpdateRateSec = 60;
        private bool _updating;
        private DateTime _saveDbTime;
        private SemaphoreSlim semaphoreSlim = new SemaphoreSlim(1);

        public FsDashboardRepository(IWebAppRepository webAppRepo)
        {
            if (webAppRepo.IsNull())
            {
                Logger.Error("webAppRepo Null?");
                throw new ArgumentNullException("webAppRepo");
            }
            _webAppRepo = webAppRepo;


            _dashboardEngine = new FsDashboardEngine(_webAppRepo);
            //_fsdbConfig = _webAppRepo.GetFsDashboardConfigCache();
            Logger.InfoFormat("FsDashboardRepository Current Version: {0}"
                , Version
                );
            _timer.Elapsed += _timer_Elapsed;
            UpdateConfig();
        }

        public static Dictionary<string, string> FsDbConfig => _webAppRepo.GetFsDashboardConfigCache();
        public static ExpandoObject FsDbConfigObject => _webAppRepo.GetFsDashboardConfigObject();

        #region updateCache

        private void _timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            UpdateCache();
        }

        public OperationStatus UpdateCache()
        {
            var optStatus = new OperationStatus {Status = true};
            try
            {
                if (!_updating)
                {
                    lock (CacheLockObject)
                    {
                        _updating = true;

                        var cacheSec = _dashboardEngine.Configuration.CacheRepoTime.TotalSeconds;
                        //if (cacheSec > 30) cacheSec -= 30;
                        //Logger.Debug("UpdateCache: with cache sec:" + cacheSec);
                        var perfTask =
                            _dashboardEngine.GetFsDbPerformanceUpdateAsync();

                        var stateTask =
                            _dashboardEngine.GetFsDbHealthStateFromUpdateAsync();

                        Task.WhenAll(perfTask, stateTask);

                        // skip save every update.
                        var checkTime = _autoUpdateRateSec * 3;
                        if(_saveDbTime.IsNull() ||
                            DateTime.Now.Subtract(_saveDbTime).TotalSeconds > checkTime
                            )
                        {
                            var saveDb = _webAppRepo.SaveDbChanges();
                            if (saveDb.Status)
                            {
                                _saveDbTime = DateTime.Now;
                            }
                            Logger.DebugFormat("UpdateCache SaveChange: #{0} changed", saveDb.RecordsAffected);
                        }


                        //var allPerf = perfTask.Result;
                        //var allHealth = stateTask.Result;
                        //optStatus.Message = "Update Cache Done with Data Information ".Add(
                        //    "Number of Perf: " + allPerf.Count,
                        //    "Number of HealthState: " + allHealth.Count);
                        //Logger.Debug(optStatus.Message);

                        _updating = false;
                        return optStatus;
                    }
                }
                return optStatus;
            }
            catch (Exception exp)
            {
                //todo: known bugs
                //System.Data.Entity.Core.EntityException: The underlying provider failed on Open. --->System.InvalidOperationException: Connection was closed, statement was terminated

                _updating = false;
                Logger.Error(MethodBase.GetCurrentMethod().Name + " Problem.", exp);
                return OperationStatus.CreateFromException("UpdateCache Problem.", exp);
            }
            finally
            {
                _updating = false;
            }
        }

        private void UpdateConfig()
        {
            lock (CacheLockObject)
            {
                var fsdbConfig = _webAppRepo.GetFsDashboardConfig();
                _autoUpdateCache = (fsdbConfig.ContainsKey("AutoUpdateCache")
                                    && fsdbConfig["AutoUpdateCache"].Convert<bool>());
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
        }

        public void StartUpdateCache()
        {
            lock (CacheLockObject)
            {
                UpdateConfig();

                if (_timer.Enabled)
                {
                    StopUpdateCache();
                }

                if (_autoUpdateCache)
                {
                    _timer.Interval = TimeSpan.FromSeconds(_autoUpdateRateSec).TotalMilliseconds;
                    _timer.Start();
                }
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

        public List<CacheInformation> GetCacheStatus()
        {
            return _dashboardEngine.GetCacheStatus();
        }

        public List<CacheInformation> CleanCache()
        {
            return _dashboardEngine.CleanCache();
        }

        #endregion
    }
}