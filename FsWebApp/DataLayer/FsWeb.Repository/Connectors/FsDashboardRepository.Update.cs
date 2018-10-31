using System;
using System.Threading.Tasks;
using System.Timers;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsDashboard.Model;
using FsHelper.ExtraData.Model;

namespace FsWeb.Repository
{
    public partial class FsDashboardRepository
    {
        private bool _updatingAlert;
        private bool _updatingHealthState;
        private bool _updatingPerformance;
        private bool _updatingExtraData;

        //private static readonly object CacheLockPerformance = new object();
        //private static readonly object CacheLockHealthState = new object();
        //private static readonly object CacheLockAlert = new object();
        //private void UpdateConfig()
        //{
        //    lock (CacheLockObject)
        //    {
        //        var fsdbConfig = _webAppRepo.GetFsDashboardConfig();
        //        _autoUpdateCache = (fsdbConfig.ContainsKey("AutoUpdateCache")
        //                            && fsdbConfig["AutoUpdateCache"].Convert<bool>());
        //        if (fsdbConfig.ContainsKey("AutoUpdateRateSec"))
        //        {
        //            long updateRate;
        //            fsdbConfig["AutoUpdateRateSec"].TryParseOrDefault(out updateRate);
        //            if (updateRate > 1)
        //            {
        //                if (_autoUpdateRateSec != updateRate)
        //                {
        //                    _autoUpdateRateSec = updateRate;
        //                    //reset timer;
        //                }
        //            }
        //        }
        //    }
        //}

        #region updateCache

        private void _timer_PerformanceElapsed(object sender, ElapsedEventArgs e)
        {
            UpdatePerformanceCache();
        }

        private void _timer_HealthStateElapsed(object sender, ElapsedEventArgs e)
        {
            UpdateHealthStateCache();
        }

        private void _timer_AlertElapsed(object sender, ElapsedEventArgs e)
        {
            UpdateAlertCache();
        }

        private void _timer_ExtraDataElapsed(object sender, ElapsedEventArgs e)
        {
            UpdateExtraDataCache();
        }


        public OperationStatus UpdatePerformanceCache()
        {
            var optStatus = new OperationStatus {Status = true};
            if (!_updatingPerformance)
            {
                try
                {
                    var updateTimer = DateRange.StartFrom(DateTime.Now);
                    //check update time > 

                    //lock (CacheLockObject)
                    //{
                    _updatingPerformance = true;

                    var perfTask = UpdateFsDbPerformanceAsync();

                    Task.WhenAll(perfTask);
                    updateTimer.End = DateTime.Now;
                    Logger.Debug($"UpdatePerformanceCache: Span {updateTimer}");
                    // skip save every update.
                    var checkTime = _configuration.AutoUpdateRate.TotalSeconds*3;
                    if (_saveDbTime.IsNull() ||
                        DateTime.Now.Subtract(_saveDbTime).TotalSeconds > checkTime
                        )
                    {

                        //var saveDb = _webAppRepo.SaveDbChanges();
                        //if (saveDb.Status)
                        //{
                        //    _saveDbTime = DateTime.Now;
                        //}
                        //Logger.DebugFormat("UpdatePerformanceCache: SaveChange: #{0} changed", saveDb.RecordsAffected);
                    }

                    //}
                    return optStatus;
                }
                catch (Exception exp)
                {
                    //todo: known bugs
                    //System.Data.Entity.Core.EntityException: The underlying provider failed on Open. --->System.InvalidOperationException: Connection was closed, statement was terminated
                    Logger.Error("UpdatePerformanceCache Problem.", exp);
                    return OperationStatus.CreateFromException("UpdatePerformanceCache Problem.", exp);
                }
                finally
                {
                    _updatingPerformance = false;
                }
            }
            return optStatus;
        }

        public OperationStatus UpdateHealthStateCache()
        {
            var optStatus = new OperationStatus {Status = true};
            if (!_updatingHealthState)
            {
                try
                {
                    var updateTimer = DateRange.StartFrom(DateTime.Now);
                    _updatingHealthState = true;

                    var stateTask = UpdateFsDbHealthStateAsync();

                    Task.WhenAll(stateTask);

                    updateTimer.End = DateTime.Now;
                    Logger.Debug($"UpdateHealthStateCache: Span {updateTimer}");

                    // skip save every update.
                    var checkTime = _configuration.AutoUpdateRate.TotalSeconds*3;
                    if (_saveDbTime.IsNull() ||
                        DateTime.Now.Subtract(_saveDbTime).TotalSeconds > checkTime
                        )
                    {
                        //var saveDb = _webAppRepo.SaveDbChanges();
                        //if (saveDb.Status)
                        //{
                        //    _saveDbTime = DateTime.Now;
                        //}
                        //Logger.DebugFormat("UpdateHealthStateCache SaveChange: #{0} changed", saveDb.RecordsAffected);
                    }


                    return optStatus;
                }
                catch (Exception exp)
                {
                    //todo: known bugs
                    //System.Data.Entity.Core.EntityException: The underlying provider failed on Open. --->System.InvalidOperationException: Connection was closed, statement was terminated

                    Logger.Error("UpdateHealthStateCache Problem.", exp);
                    return OperationStatus.CreateFromException("UpdateCache Problem.", exp);
                }
                finally
                {
                    _updatingHealthState = false;
                }
            }
            return optStatus;
        }


        public OperationStatus UpdateExtraDataCache()
        {
            var optStatus = new OperationStatus { Status = true };
            if (!_updatingExtraData)
            {
                try
                {
                    var updateTimer = DateRange.StartFrom(DateTime.Now);
                    _updatingExtraData = true;

                    var stateTask = UpdateAllExtraDataListAsync();

                    Task.WhenAll(stateTask);

                    updateTimer.End = DateTime.Now;
                    Logger.Debug($"UpdateExtraDataCache: Span {updateTimer}");

                    // skip save every update.
                    var checkTime = _configuration.AutoUpdateRate.TotalSeconds * 3;
                    if (_saveDbTime.IsNull() ||
                        DateTime.Now.Subtract(_saveDbTime).TotalSeconds > checkTime
                        )
                    {
                        //var saveDb = _webAppRepo.SaveDbChanges();
                        //if (saveDb.Status)
                        //{
                        //    _saveDbTime = DateTime.Now;
                        //}
                        //Logger.DebugFormat("UpdateHealthStateCache SaveChange: #{0} changed", saveDb.RecordsAffected);
                    }


                    return optStatus;
                }
                catch (Exception exp)
                {
                    //todo: known bugs
                    //System.Data.Entity.Core.EntityException: The underlying provider failed on Open. --->System.InvalidOperationException: Connection was closed, statement was terminated

                    Logger.Error("UpdateExtraDataCache Problem.", exp);
                    return OperationStatus.CreateFromException("UpdateCache Problem.", exp);
                }
                finally
                {
                    _updatingExtraData = false;
                }
            }
            return optStatus;
        }

        public OperationStatus UpdateAlertCache()
        {
            var optStatus = new OperationStatus {Status = true};
            if (!_updatingAlert)
            {
                try
                {
                    var updateTimer = DateRange.StartFrom(DateTime.Now);
                    _updatingAlert = true;

                    var alertTask = UpdateFsDbAlertAsync();

                    Task.WhenAll(alertTask);

                    updateTimer.End = DateTime.Now;
                    Logger.Debug($"UpdateAlertCache: Span {updateTimer}");
                    // skip save every update.
                    var checkTime = _configuration.AutoUpdateRate.TotalSeconds*3;
                    if (_saveDbTime.IsNull() ||
                        DateTime.Now.Subtract(_saveDbTime).TotalSeconds > checkTime
                        )
                    {
                        //var saveDb = _webAppRepo.SaveDbChanges();
                        //if (saveDb.Status)
                        //{
                        //    _saveDbTime = DateTime.Now;
                        //}
                        //Logger.DebugFormat("UpdateAlertCache SaveChange: #{0} changed", saveDb.RecordsAffected);
                    }


                    return optStatus;
                }
                catch (Exception exp)
                {
                    //todo: known bugs
                    //System.Data.Entity.Core.EntityException: The underlying provider failed on Open. --->System.InvalidOperationException: Connection was closed, statement was terminated

                    Logger.Error("UpdateAlertCache Problem.", exp);
                    return OperationStatus.CreateFromException("UpdateAlertCache Problem.", exp);
                }
                finally
                {
                    _updatingAlert = false;
                }
            }
            return optStatus;
        }

        public void StartUpdateCache()
        {
            lock (CacheLockObject)
            {
                //UpdateConfig();

                StopUpdateCache();

                if (_configuration.AutoUpdateCache)
                {
                    _timerPerformance.Interval = _configuration.AutoUpdateRate.TotalMilliseconds;
                    _timerPerformance.Start();
                    _timerHealthState.Interval = _configuration.AutoUpdateRate.TotalMilliseconds;
                    _timerHealthState.Start();
                    _timerAlert.Interval = _configuration.AutoUpdateRate.TotalMilliseconds;
                    _timerAlert.Start();
                    _timerExtraData.Interval = _configuration.AutoUpdateRate.TotalMilliseconds;
                    _timerExtraData.Start(); 
                   
                }
            }
        }

        public void StopUpdateCache()
        {
            lock (CacheLockObject)
            {
                if (_timerPerformance.Enabled) _timerPerformance.Stop();
                if (_timerHealthState.Enabled) _timerHealthState.Stop();
                if (_timerAlert.Enabled) _timerAlert.Stop();
                if(_timerExtraData.Enabled ) _timerExtraData.Stop(); 
            }
        }

        public FsDbHealthStateList SaveFsDbHealthStateSqLite(string configId,
            TimeSpan cacheRepoTime,
            FsDbHealthStateList data)
        {
            if (data == null)
            {
                return new FsDbHealthStateList();
            }
            if (_configuration.UseSqLiteCache)
            {
                return _sqLiteCache.GetOrSet(() => data
                    , configId + ".AllHealthstate"
                    , cacheRepoTime
                    );
            }
            return data;
        }

        public FsDbPerformanceList SaveFsDbPerformanceListSqLite(string configId,
            TimeSpan cacheRepoTime,
            FsDbPerformanceList data)
        {
            if (data == null)
            {
                return new FsDbPerformanceList();
            }
            if (_configuration.UseSqLiteCache)
            {
                return _sqLiteCache.GetOrSet(() => data
                    , configId + ".AllPerformance"
                    , cacheRepoTime
                    );
            }
            return data;
        }

        public ExtraDataList SaveExtraDataListSqLite(string configId,
            float cacheDataTime,
            ExtraDataList data)
        {
            if (data == null)
            {
                return new ExtraDataList();
            }
            if (_configuration.UseSqLiteCache)
            {
                return _sqLiteCache.GetOrSet(() => data
                    , configId
                    , TimeSpan.FromMinutes(cacheDataTime) 
                    );
            }
            return data;
        }


        #endregion
    }
}