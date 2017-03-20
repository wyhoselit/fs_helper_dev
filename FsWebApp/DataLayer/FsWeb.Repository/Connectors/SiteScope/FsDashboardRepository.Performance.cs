using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsDashboard.Model;
using FsHelper.SiteScope.Repository;
using FsWeb.Models;
using FsWeb.Repository.SiteScope.Helpers;

namespace FsWeb.Repository
{
    public partial class FsDashboardRepository
    {
        public async Task<FsDbPerformanceList> GetAllSiteScopePerformanceAsync()
        {
            var perfList = new FsDbPerformanceList();
            var allConnectors = _webAppRepo
                .GetAllSitescopeConnectorConfigurations()
                .Where(w => w.Active
                            && w.CollectPerformance
                )
                .ToList();
            await Task.Run(() => Parallel.ForEach(allConnectors,
                new ParallelOptions { MaxDegreeOfParallelism = MaxParallel }, 
                c =>
            {
                var data = GetSiteScopePerformanceFromSqLite(c);
                lock (perfList)
                {
                    perfList.AddRange(data);
                }
            }));

            return perfList;
        }

        private IEnumerable<FsDbPerformance> GetSiteScopePerformanceFromSqLite(SitescopeConnectorConfiguration config)
        {
            var data = new FsDbPerformanceList();
            if (!config.IsComplete)
            {
                Logger.Info("GetSiteScopePerformanceFromSqLite: Config not Complete:" + config.ConfigId());
                config.NumberOfStatus = 0;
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
                    , config.ConfigId()+ "UpdateSitescopePerformanceSqLite"
                    );
                return cacheData ?? data;
            }

            return UpdateSitescopePerformanceSqLite(config);
        }

        public FsDbPerformanceList UpdateSitescopePerformanceSqLite(SitescopeConnectorConfiguration config)
        {
            return _sqLiteCache.GetOrSet(() =>
            {
                Logger.Debug($"UpdateSitescopePerformanceSqLite: Update: {config.ConfigId() + "UpdateSitescopePerformanceSqLite"}");
                try
                {
                    var sitescopeConfig = config.ToSiteScopeConfiguration();
                    var repo = new SiteScopeRepository(sitescopeConfig);

                    //get Default Filter

                    var repoData = repo.GetLastData();

                    var fsData = repoData?.ToFsDbPerformanceList(config);

                    config.CachePerformanceTime = DateTime.Now.Add(TimeSpan.FromMinutes(config.CacheDatabaseMinute));
                    config.LastUpdateTime = DateTime.Now;

                    if (fsData != null && fsData.Any())
                    {
                        config.NumberOfPerformance = fsData.Count;
                        config.LastPerformanceTime = fsData.Max(m => m.ModificationTime);
                        config.NumberOfRetry = 0;
                        config.CanConnect = true;
                        config.Message = repo.RepoOperationStatus.Message;
                        config.ExceptionMessage = repo.RepoOperationStatus.ExceptionMessage.Add(repo.RepoOperationStatus.ExceptionInnerMessage);
                        _webAppRepo.UpdateAllConfigurationInMemory(config);
                        Logger.Debug(
                            $"UpdateSitescopePerformanceSqLite: {config.ConfigId()} Return {fsData.Count} cacheUntil: {config.CachePerformanceTime}");
                        return fsData;
                    }
                    config.NumberOfPerformance = 0;
                    config.Message = "No Data Return.";
                    config.NumberOfRetry++;
                    Logger.Warn("UpdateSitescopePerformanceSqLite: no data:" + config.ConfigId());
                    Logger.Warn($"UpdateSitescopePerformanceSqLite: Repo State: {repo.RepoOperationStatus.ToJson()}");
                    config.Message = repo.RepoOperationStatus.Message;
                    config.ExceptionMessage = repo.RepoOperationStatus.ExceptionMessage.Add(repo.RepoOperationStatus.ExceptionInnerMessage);
                    Logger.Debug(
                        $"UpdateSitescopePerformanceSqLite: From {config.ConfigId()}: # {fsData?.Count} Memory Cache Until: {config.CacheStatusTime}");
                    
                }
                catch (Exception exp)
                {
                    config.LastUpdateTime = DateTime.Now;
                    config.NumberOfStatus = 0;
                    config.CanConnect = false;
                    config.NumberOfRetry++;
                    config.Message = "Exception: " + exp.Message;
                    config.ExceptionMessage = exp.InnerException?.Message;

                    Logger.Error("UpdateSitescopePerformanceSqLite: Error." + config.ConfigId(), exp);
                }
                _webAppRepo.UpdateAllConfigurationInMemory(config);
                return null;
            }
                , config.ConfigId() + "UpdateSitescopePerformanceSqLite"
                , config.CacheRepoTime()
                );
        }

        public async Task UpdateAllSitescopePerformanceAsync()
        {
            var allConnectors = _webAppRepo
                .GetAllSitescopeConnectorConfigurations()
                .Where(w => w.Active
                            && w.CollectPerformance
                            && (
                                w.NumberOfRetry < 30
                                || DateTime.Now.Subtract(w.LastUpdateTime).TotalMinutes >= 5 //wait 5min and try again
                                )
                )
                .ToList();
            await Task.Run(() => Parallel.ForEach(allConnectors,
                new ParallelOptions { MaxDegreeOfParallelism = MaxParallel }, 
                c => { UpdateSitescopePerformanceSqLite(c); }));
        }
    }
}