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
        public async Task<FsDbHealthStateList> GetAllNetIQHealthStateAsync()
        {
            var healthStateList = new FsDbHealthStateList();
            var allConnectors = _webAppRepo
                .GetAllNetiqConnectorConfigurations()
                .Where(w => w.Active
                            && w.CollectHealthState
                )
                .ToList();
            await Task.Run(() => Parallel.ForEach(allConnectors,
                new ParallelOptions {MaxDegreeOfParallelism = MaxParallel},
                c =>
                {
                    var data = GetNetIQHealthStateFromSqLite(c);
                    lock (healthStateList)
                    {
                        healthStateList.AddRange(data);
                    }
                }));

            return healthStateList;
        }

        private FsDbHealthStateList GetNetIQHealthStateFromSqLite(NetiqConnectorConfiguration config)
        {
            var data = new FsDbHealthStateList();
            if (!config.IsComplete)
            {
                Logger.Info("GetNetIQHealthStateFromSqLite: Config not Complete:" + config.ConfigId());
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
                Logger.Debug("GetNetIQHealthStateFromSqLite: GetLast");
                var cacheData = _sqLiteCache.GetLast(() => { return UpdateNetIQHealthStateSqLite(config); }
                    , config.ConfigId() + "UpdateNetIQHealthStateSqLite"
                    );
                return cacheData ?? data;
            }

            return UpdateNetIQHealthStateSqLite(config);
        }

        private FsDbHealthStateList UpdateNetIQHealthStateSqLite(NetiqConnectorConfiguration config)
        {
            return _sqLiteCache.GetOrSet(() =>
            {
                //Logger.Debug($"UpdateNetIQHealthStateSqLite: Update: {config.ConfigId() + "UpdateNetIQHealthStateSqLite"}");
                try
                {
                    var netiqConfig = config.ToNetiqConfiguration();
                    using (var repo = new NetiqRepository(netiqConfig))
                    {
                        //get Default Filter
                        var filters = new List<NetiqHealthStateDataFilter>();

                        var repoData = AsyncHelper.RunSync(() => repo.GetHealthStateDataViewsAsync(filters));
                        var fsData = repoData?.ToFsDbHealthStateList(netiqConfig);

                        config.CacheStatusTime = DateTime.Now.Add(netiqConfig.CacheDatabaseTime);
                        config.LastUpdateTime = DateTime.Now;

                        if (fsData != null && fsData.Any())
                        {
                            config.NumberOfStatus = fsData.Count;
                            config.LastStatusTime = fsData.Max(m => m.ModificationTime);
                            config.NumberOfRetry = 0;
                            config.CanConnect = true;
                            config.Message = repo.RepoOperationStatus.Message;
                            config.ExceptionMessage =
                                repo.RepoOperationStatus.ExceptionMessage.Add(
                                    repo.RepoOperationStatus.ExceptionInnerMessage);
                            _webAppRepo.UpdateAllConfigurationInMemory(config);
                            Logger.Debug(
                                $"UpdateNetIQHealthStateSqLite: {config.ConfigId()} Return {fsData.Count} cacheUntil: {config.CacheStatusTime}");
                            return fsData;
                        }
                        config.NumberOfStatus = 0;
                        config.Message = "No Data Return.";
                        config.NumberOfRetry++;
                        Logger.Warn("UpdateNetIQHealthStateSqLite: no data:" + config.ConfigId());
                        Logger.Warn($"UpdateNetIQHealthStateSqLite: Repo State: {repo.RepoOperationStatus.ToJson()}");
                        config.Message = repo.RepoOperationStatus.Message;
                        config.ExceptionMessage =
                            repo.RepoOperationStatus.ExceptionMessage.Add(repo.RepoOperationStatus.ExceptionInnerMessage);
                        Logger.Debug(
                            $"UpdateNetIQHealthStateSqLite: From {config.ConfigId()}: # {fsData?.Count} Memory Cache Until: {config.CacheStatusTime}");

                        Logger.Warn($"UpdateNetIQHealthStateSqLite: Repo State: {repo.RepoOperationStatus.ToJson()}");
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

                    Logger.Error("UpdateNetIQHealthStateSqLite: Error." + config.ConfigId(), exp);
                }
                _webAppRepo.UpdateAllConfigurationInMemory(config);
                return null;
            }
                , config.ConfigId() + "UpdateNetIQHealthStateSqLite"
                , config.CacheRepoTime()
                );
        }

        public async Task UpdateAllNetIqHealthStateAsync()
        {
            var allConnectors = _webAppRepo
                .GetAllNetiqConnectorConfigurations()
                .Where(w => w.Active
                            && w.CollectHealthState
                            && (
                                w.NumberOfRetry < 30
                                || DateTime.Now.Subtract(w.LastUpdateTime).TotalMinutes >= 5 //wait 5min and try again
                                )
                )
                .ToList();
            await Task.Run(() => Parallel.ForEach(allConnectors,
                new ParallelOptions {MaxDegreeOfParallelism = MaxParallel},
                c => { UpdateNetIQHealthStateSqLite(c); }));
        }
    }
}