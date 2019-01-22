using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsDashboard.Model;
using FsHelper.SiteScope.Repository;
using FsWeb.Models;
using FsWeb.Repository.FsDashboard.ExtraData;
using FsWeb.Repository.SiteScope.Helpers;

namespace FsWeb.Repository
{
    public partial class FsDashboardRepository
    {
        public async Task<FsDbPerformanceList> GetAllSiteScopePerformanceAsync()
        {
            if (!_webAppRepo.FsModules
                  .Exists(w => w.ModuleName == _webAppRepo.SitescopeModule && w.IsEnabled))
                return new FsDbPerformanceList();
            //var perfList = new FsDbPerformanceList();
            var resultBag = new ConcurrentBag<FsDbPerformance>();
            var allConnectors = _webAppRepo
                .GetAllSitescopeConnectorConfigurations()
                .Where(w => w.Active
                            && w.CollectPerformance
                )
                .ToList();
            try
            {
                await Task.Run(() => Parallel.ForEach(allConnectors,
                    //new ParallelOptions { MaxDegreeOfParallelism = MaxParallel }, 
                    c =>
                    {
                        var data = GetSiteScopePerformanceFromSqLite(c);
                        data.AsParallel().ForAll(i => resultBag.Add(i));
                        //lock (perfList)
                        //{
                        //    perfList.AddRange(data);
                        //}
                    }));
            }
            catch (Exception exp)
            {
                Logger.Error("GetAllSiteScopePerformanceAsync: Error", exp);
            }

            //return perfList;
            return new FsDbPerformanceList(resultBag.ToArray());
        }

        private FsDbPerformanceList GetSiteScopePerformanceFromRuntime(SitescopeConnectorConfiguration config)
        {
            if (_configuration.AutoUpdateCache)
            {
                return fsPerfCache.GetRuntimeData<FsDbPerformanceList>(config.ConfigId() + ".AllPerformance") ??
                       _sqLiteCache.GetLast<FsDbPerformanceList>(config.ConfigId() + ".AllPerformance");
                //return _cacheData.GetOrSetRuntimeData(() => GetNetiqFsDbPerformanceList(config),config.ConfigId() + ".AllPerformance");
            }
            return fsPerfCache.GetOrUpdateRuntimeData(() => GetSiteScopePerformanceList(config),
                config.ConfigId() + ".AllPerformance");
        }

        private IEnumerable<FsDbPerformance> GetSiteScopePerformanceFromSqLite(SitescopeConnectorConfiguration config)
        {
            var data = new FsDbPerformanceList();
            if (!config.IsComplete)
            {
                Logger.Info("GetSiteScopePerformanceFromSqLite: Config not Complete:" + config.ConfigId());
                config.NumberOfPerformance = 0;
                config.CacheStatusTime = DateTime.Now;
                config.CanConnect = false;
                config.Message = "Config not Complete.";
                config.NumberOfRetry++;
                return data;
            }
            var fsdbConfig = _webAppRepo.GetFsDashboardConfig();
            var autoUpdateCache = (fsdbConfig.ContainsKey("AutoUpdateCache")
                                   && fsdbConfig["AutoUpdateCache"].Convert<bool>());
            if (autoUpdateCache)
            {
                Logger.Debug("GetSiteScopePerformanceFromSqLite: GetLast");
                var cacheData = _sqLiteCache.GetLast(() => { return UpdateSitescopePerformanceSqLite(config); }
                    , config.ConfigId() + "UpdateSitescopePerformanceSqLite"
                    );
                return cacheData ?? data;
            }

            return UpdateSitescopePerformanceSqLite(config);
        }

        public FsDbPerformanceList GetSiteScopePerformanceList(SitescopeConnectorConfiguration config)
        {
            var lastData = new FsDbPerformanceList();
            if (!config.IsComplete)
            {
                Logger.Info("GetSiteScopePerformanceList: Config not Complete:" + config.ConfigId());
                config.NumberOfPerformance = 0;
                config.CacheStatusTime = DateTime.Now;
                config.CanConnect = false;
                config.Message = "Config not Complete.";
                config.NumberOfRetry++;
                _webAppRepo.UpdateAllConfigurationInMemory(config);
                return lastData;
            }

            try
            {
                config.CachePerformanceTime = DateTime.Now.Add(TimeSpan.FromMinutes(config.CacheDatabaseMinute));
                var sitescopeConfig = config.ToSiteScopeConfiguration();
                
                var repo = new SiteScopeRepository(sitescopeConfig);

                //get Default Filter

                var repoData = repo.GetLastData();
                
                var fsData = repoData?.ToFsDbPerformanceList(config).FillExtraData(GetAllExtraDataList());
                
                config.LastUpdateTime = DateTime.Now;

                if (fsData != null && fsData.Any())
                {
                    config.NumberOfPerformance = fsData.Count;
                    config.LastPerformanceTime = fsData.Max(m => m.ModificationTime);
                    config.NumberOfRetry = 0;
                    config.CanConnect = true;
                    config.PerformanceOperationMessage = repo.RepoOperationStatus.Message
                                                         +
                                                         $"Cache Until: {config.CachePerformanceTime.ToString("MM/dd HH:mm:ss")}\n";
                    config.ExceptionMessage =
                        repo.RepoOperationStatus.ExceptionMessage.Add(repo.RepoOperationStatus.ExceptionInnerMessage);
                    _webAppRepo.UpdateAllConfigurationInMemory(config);
                    Logger.Debug(
                        $"UpdateSitescopePerformanceSqLite: {config.ConfigId()} Return {fsData.Count} cacheUntil: {config.CachePerformanceTime}");
                    return fsData;
                }
                config.CachePerformanceTime = DateTime.Now.AddSeconds(20);
                config.NumberOfPerformance = 0;
                config.PerformanceOperationMessage = "No Data Return.";
                config.NumberOfRetry++;
                Logger.Warn("UpdateSitescopePerformanceSqLite: no data:" + config.ConfigId());
                Logger.Warn($"UpdateSitescopePerformanceSqLite: Repo State: {repo.RepoOperationStatus.ToJson()}");
                config.PerformanceOperationMessage = repo.RepoOperationStatus.Message;
                config.ExceptionMessage =
                    repo.RepoOperationStatus.ExceptionMessage.Add(repo.RepoOperationStatus.ExceptionInnerMessage);
                Logger.Debug(
                    $"UpdateSitescopePerformanceSqLite: From {config.ConfigId()}: # {fsData?.Count} Memory Cache Until: {config.CachePerformanceTime}");
            }
            catch (Exception exp)
            {
                config.CachePerformanceTime = DateTime.Now.AddSeconds(20);
                config.LastUpdateTime = DateTime.Now;
                config.NumberOfPerformance = 0;
                config.CanConnect = false;
                config.NumberOfRetry++;
                config.Message = "Exception: " + exp.Message;
                config.ExceptionMessage = exp.InnerException?.Message;

                Logger.Error("UpdateSitescopePerformanceSqLite: Error." + config.ConfigId(), exp);
            }
            _webAppRepo.UpdateAllConfigurationInMemory(config);
            return null;
        }

        public FsDbPerformanceList UpdateSitescopePerformanceSqLite(SitescopeConnectorConfiguration config)
        {
            return _sqLiteCache.GetOrSet(() =>
            {
                Logger.Debug(
                    $"UpdateSitescopePerformanceSqLite: Update: {config.ConfigId() + "UpdateSitescopePerformanceSqLite"}");
                return GetSiteScopePerformanceList(config);
            }
                , config.ConfigId() + "UpdateSitescopePerformanceSqLite"
                , config.CacheRepoTime()
                );
        }

        public async Task UpdateAllSitescopePerformanceAsync()
        {
            if (!_webAppRepo.FsModules
                     .Exists(w => w.ModuleName == _webAppRepo.SitescopeModule && w.IsEnabled))
                return;
            var allConnectors = _webAppRepo
                .GetAllSitescopeConnectorConfigurations()
                .Where(w => w.Active
                            && w.CollectPerformance
                            && w.CachePerformanceTime <= DateTime.Now
                            && (
                                w.NumberOfRetry < 30
                                || DateTime.Now.Subtract(w.LastUpdateTime).TotalMinutes >= 5 //wait 5min and try again
                                )
                )
                .ToList();
            try
            {
                await Task.Run(() => Parallel.ForEach(allConnectors,
                    //new ParallelOptions { MaxDegreeOfParallelism = MaxParallel }, 
                    c =>
                    {
                        var returnData = GetSiteScopePerformanceList(c);
                        if (returnData != null && returnData.Any())
                        {
                            fsPerfCache.GetOrUpdateRuntimeData(() => returnData, c.ConfigId() + ".AllPerformance");
                            SaveFsDbPerformanceListSqLite(c.ConfigId(), c.CacheRepoTime(), returnData);
                        }
                    }));
            }
            catch (Exception exp)
            {
                Logger.Error("UpdateAllSitescopePerformanceAsync Error", exp);
            }
        }
    }
}