using System;
using System.Reflection;
using System.Threading.Tasks;
using System.Timers;
using Foreshow.Helper;
using Foreshow.Helper.Model;

namespace FsWeb.Repository
{
    public partial class FsDashboardRepository
    {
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

                        //var cacheSec = _dashboardEngine.Configuration.CacheRepoTime.TotalSeconds;
                        //if (cacheSec > 30) cacheSec -= 30;
                        //Logger.Debug("UpdateCache: with cache sec:" + cacheSec);
                        //var perfTask =
                        //_dashboardEngine.GetFsDbPerformanceUpdateAsync();
                        var perfTask = UpdateFsDbPerformanceAsync();

                        //var stateTask =
                        //_dashboardEngine.GetFsDbHealthStateFromUpdateAsync();
                        var stateTask = UpdateFsDbHealthStateAsync();

                        var alertTask = UpdateFsDbAlertAsync();

                        Task.WhenAll(perfTask, stateTask, alertTask);

                        // skip save every update.
                        var checkTime = _autoUpdateRateSec*3;
                        if (_saveDbTime.IsNull() ||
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

        #endregion
    }
}