using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsDashboard.Model;
using FsHelper.Netiq.Model;
using FsHelper.Netiq.Repository;
using FsWeb.Models;
using FsWeb.Repository.Connectors.Netiq.Helpers;

namespace FsWeb.Repository
{
    public partial class FsDashboardRepository
    {
        public async Task<FsDbPerformanceList> GetAllNetIQPerformanceAsync()
        {
            var perfList = new FsDbPerformanceList();
            var allConnectors = _webAppRepo
                .GetAllNetiqConnectorConfigurations()
                .Where(w => w.Active
                            && w.CollectPerformance
                )
                .ToList();
            await Task.Run(() => Parallel.ForEach(allConnectors,
                new ParallelOptions {MaxDegreeOfParallelism = MaxParallel},
                c =>
                {
                    var data = GetNetIQPerformanceFromSqLite(c);
                    lock (perfList)
                    {
                        perfList.AddRange(data);
                    }
                }));

            return perfList;
        }

        private FsDbPerformanceList GetNetIQPerformanceFromSqLite(NetiqConnectorConfiguration config)
        {
            var data = new FsDbPerformanceList();
            if (!config.IsComplete)
            {
                Logger.Info("GetNetIQPerformanceFromSqLite: Config not Complete:" + config.ConfigId());
                config.NumberOfStatus = 0;
                config.CacheStatusTime = DateTime.Now;
                config.CanConnect = false;
                config.Message = "Config not Complete.";
                config.NumberOfRetry++;
                _webAppRepo.UpdateAllConfigurationInMemory(config);
                return data;
            }
            var fsdbConfig = _webAppRepo.GetFsDashboardConfig();
            var autoUpdateCache = (fsdbConfig.ContainsKey("AutoUpdateCache")
                                   && fsdbConfig["AutoUpdateCache"].Convert<bool>());
            if (autoUpdateCache)
            {
                Logger.Debug("GetNetIQPerformanceFromSqLite: GetLast");
                var cacheData = _sqLiteCache.GetLast(() => { return UpdateNetIQPerformanceSqLite(config); }
                    , config.ConfigId() + "UpdateNetIQPerformanceSqLite"
                    );
                return cacheData ?? data;
            }

            return UpdateNetIQPerformanceSqLite(config);
        }

        public FsDbPerformanceList UpdateNetIQPerformanceSqLite(NetiqConnectorConfiguration config)
        {
            return _sqLiteCache.GetOrSet(() =>
            {
                //Logger.Debug(
                //    $"UpdateNetIQPerformanceSqLite: Update: {config.ConfigId() + "UpdateNetIQPerformanceSqLite"}");
                try
                {
                    var netiqConfig = config.ToNetiqConfiguration();
                    using (var repo = new NetiqRepository(netiqConfig))
                    {
                        //get Default Filter
                        var filters = new List<NetiqPerformanceDataFilter>();

                        var repoData = AsyncHelper.RunSync(() => repo.GetPerformanceDataViewsAsync(filters));
                        var repoHealthData =
                            AsyncHelper.RunSync(
                                () => repo.GetHealthStateDataViewsAsync(new List<NetiqHealthStateDataFilter>()));

                        var fsData = repoData?.ToFsDbPerformanceList(repoHealthData, netiqConfig);


                        config.CachePerformanceTime = DateTime.Now.Add(netiqConfig.CacheDatabaseTime);
                        config.LastUpdateTime = DateTime.Now;

                        if (fsData != null && fsData.Any())
                        {
                            config.NumberOfPerformance = fsData.Count;
                            config.LastPerformanceTime = fsData.Max(m => m.ModificationTime);
                            config.NumberOfRetry = 0;
                            config.CanConnect = true;
                            config.Message = repo.RepoOperationStatus.Message;
                            config.ExceptionMessage =
                                repo.RepoOperationStatus.ExceptionMessage.Add(
                                    repo.RepoOperationStatus.ExceptionInnerMessage);
                            _webAppRepo.UpdateAllConfigurationInMemory(config);
                            Logger.Debug(
                                $"UpdateNetIQPerformanceSqLite:{config.ConfigId()} Return {fsData.Count} cacheUntil: {config.CachePerformanceTime}");
                            return fsData;
                        }
                        config.NumberOfPerformance = 0;
                        config.Message = "No Data Return.";
                        config.NumberOfRetry++;
                        Logger.Warn("UpdateNetIQPerformanceSqLite: no data:" + config.ConfigId());
                        Logger.Warn($"UpdateNetIQPerformanceSqLite: Repo State: {repo.RepoOperationStatus.ToJson()}");
                        config.Message = repo.RepoOperationStatus.Message;
                        config.ExceptionMessage =
                            repo.RepoOperationStatus.ExceptionMessage.Add(repo.RepoOperationStatus.ExceptionInnerMessage);
                        Logger.Debug(
                            $"UpdateNetIQPerformanceSqLite From {config.ConfigId()}: # {fsData?.Count} Memory Cache Until: {config.CacheStatusTime}");
                    }
                }
                catch (Exception exp)
                {
                    config.LastUpdateTime = DateTime.Now;
                    config.NumberOfStatus = 0;
                    config.CanConnect = false;
                    config.NumberOfRetry++;
                    config.Message = "Exception: " + exp.Message;
                    config.ExceptionMessage = exp.InnerException?.Message;

                    Logger.Error("UpdateNetIQPerformanceSqLite: Error." + config.ConfigId(), exp);
                }
                _webAppRepo.UpdateAllConfigurationInMemory(config);
                return null;
            }
                , config.ConfigId() + "UpdateNetIQPerformanceSqLite"
                , config.CacheRepoTime()
                );
        }

        public async Task UpdateAllNetIQPerformanceAsync()
        {
            var allConnectors = _webAppRepo
                .GetAllNetiqConnectorConfigurations()
                .Where(w => w.Active
                            && w.CollectPerformance
                            && (
                                w.NumberOfRetry < 30
                                || DateTime.Now.Subtract(w.LastUpdateTime).TotalMinutes >= 5 //wait 5min and try again
                                )
                )
                .ToList();
            await Task.Run(() => Parallel.ForEach(allConnectors,
                new ParallelOptions {MaxDegreeOfParallelism = MaxParallel},
                c => { UpdateNetIQPerformanceSqLite(c); }));
        }
    }
}