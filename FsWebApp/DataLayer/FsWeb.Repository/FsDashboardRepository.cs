using System.Dynamic;
using Foreshow.Helper.Repository.Entity;

namespace FsWeb.Repository
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Reflection;
    using System.Threading;
    using System.Threading.Tasks;
    using System.Timers;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    using FsWeb.Repository.Helpers;

    using log4net;

    using Timer = System.Timers.Timer;

    #endregion

    public partial class FsDashboardRepository : IFsDashboardRepository
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private static readonly object CacheLockObject = new object();

        private SemaphoreSlim semaphoreSlim = new SemaphoreSlim(1);

        private static IWebAppRepository _webAppRepo;

        private FsDashboardEngine _dashboardEngine;

        //private static Dictionary<string, string> _fsdbConfig;

        private bool _autoUpdateCache;

        private bool _updating = false;

        private long _autoUpdateRateSec = 60;

        private Timer _timer = new Timer();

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
                        var saveDb = _webAppRepo.SaveDbChanges();
                        Logger.DebugFormat("UpdateCache SaveChange: #{0} changed", saveDb.RecordsAffected);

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
                    this.StopUpdateCache();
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

        #endregion

        public static Dictionary<string, string> FsDbConfig => _webAppRepo.GetFsDashboardConfigCache();

        public static ExpandoObject FsDbConfigObject  =>  _webAppRepo.GetFsDashboardConfigObject();

        public static readonly Version Version = Assembly.GetEntryAssembly().GetName().Version;

    }
}