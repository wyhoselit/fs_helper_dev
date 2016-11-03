using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsDashboard.Model;
using FsWeb.Models;
using FsWeb.Repository.Scom.Helpers;
using FSHelper.Scom.Model;
using FSHelper.Scom.Repository;

namespace FsWeb.Repository
{
    public partial class FsDashboardRepository
    {
        public async Task<FsDbHealthStateList> GetAllScomHealthStateAsync()
        {
            var healthStateList = new FsDbHealthStateList();
            var allConnectors = _webAppRepo
                .GetAllScomConnectorConfigurations()
                .Where(w => w.Active
                            && w.CollectHealthState
                )
                .ToList();
            await Task.Run(() => Parallel.ForEach(allConnectors, c =>
            {
                var data = GetScomHealthStateFromSqLite(c);
                lock (healthStateList)
                {
                    healthStateList.AddRange(data);
                }
            }));

            return healthStateList;
        }

        public FsDbHealthStateList GetScomHealthStateFromSqLite(ScomConnectorConfiguration config)
        {
            var data = new FsDbHealthStateList();
            if (!config.IsComplete)
            {
                Logger.Info("GetScomHealthStateFromSqLite: Config not Complete:" + config.ConfigId());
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
                Logger.Debug("GetScomHealthStateFromSqLite: GetLast");
                var cacheData = _sqLiteCache.GetLast(() => { return UpdateScomHealthState(config); }
                    , config.ConfigId()
                    );
                return cacheData ?? data;
            }
            
             return UpdateScomHealthState(config);
            
        }

        public async Task<FsDbHealthStateList> UpdateAllScomHealthStateAsync()
        {
            var healthStateList = new FsDbHealthStateList();
            var allConnectors = _webAppRepo
                .GetAllScomConnectorConfigurations()
                .Where(w => w.Active
                            && w.CollectHealthState
                            && (
                            w.NumberOfRetry < 30
                            || DateTime.Now.Subtract(w.LastUpdateTime).TotalMinutes >= 5 //wait 5min and try again
                            )
                )
                .ToList();
            await Task.Run(() => Parallel.ForEach(allConnectors, c =>
            {
                var data = UpdateScomHealthState(c);
                lock (healthStateList)
                {
                    healthStateList.AddRange(data);
                }
            }));

            return healthStateList;
        }

        public FsDbHealthStateList UpdateScomHealthState(ScomConnectorConfiguration config)
        {
            return _sqLiteCache.GetOrSet(() =>
            {
                try
                {
                    var scomConfig = config.ToScomConfiguration();
                    using (var repo = new ScomRepository(scomConfig))
                    {
                        //get Default Filter
                        var filters = new List<ScomHealthStateDataFilter>();

                        var repoData = AsyncHelper.RunSync(() => repo.GetHealthStateDataViewsAsync(filters));
                        var scomData = repoData?.ToFsDbHealthStateList(scomConfig);

                        config.CacheStatusTime = DateTime.Now.Add(scomConfig.CacheDatabaseTime);
                        config.LastUpdateTime = DateTime.Now;

                        if (scomData.IsNotNull() && scomData.Any())
                        {
                            config.NumberOfStatus = scomData.Count;
                            config.LastStatusTime = scomData.Max(m => m.ModificationTime);
                            config.NumberOfRetry = 0;
                            config.CanConnect = true;
                            config.Message = "";
                            config.ExceptionMessage = "";
                            _webAppRepo.UpdateAllConfigurationInMemory(config);
                            Logger.Debug($"UpdateScomHealthState:{config.ConfigId()} Return {scomData.Count} cacheUntil: {config.CachePerformanceTime}");
                            return scomData;
                        }
                        config.NumberOfStatus = 0;
                        config.Message = "No Data Return.";
                        config.NumberOfRetry++;
                        Logger.Warn("UpdateScomHealthState no data:" + config.ConfigId());
                        config.Message += repo.RepoOperationStatus.Message;
                        config.ExceptionMessage = repo.RepoOperationStatus.ExceptionMessage;
                        Logger.Debug(
                            $"UpdateScomHealthState From {config.ConfigId()}: # {scomData?.Count} Memory Cache Until: {config.CacheStatusTime}");

                        Logger.Warn($"UpdateScomHealthState: Repo State: {repo.RepoOperationStatus.ToJson()}");

                        return scomData;
                    }
                }
                catch (Exception exp)
                {
                    Logger.Error("UpdateScomHealthState: Error", exp);
                    config.LastUpdateTime = DateTime.Now;
                    config.NumberOfStatus = 0;
                    config.CanConnect = false;
                    config.NumberOfRetry++;
                    config.Message += "Exception: " + exp.Message;
                    config.ExceptionMessage += exp.Message;

                    Logger.Error("UpdateScomHealthState Error." + config.ConfigId(), exp);
                }

                return null;
            }
                , config.ConfigId()
                , _configuration.CacheRepoTime
                );
        }
    }
}