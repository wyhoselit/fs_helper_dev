using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsDashboard.Model;
using FsWeb.Models;
using FsWeb.Repository.Connectors.Scom.Helpers;
using FsWeb.Repository.Scom.Helpers;
using FSHelper.Scom.Model;
using FSHelper.Scom.Repository;

namespace FsWeb.Repository
{
    public partial class FsDashboardRepository
    {
        public async Task<FsDbHealthStateList> GetAllScomHealthStateAsync()
        {
            return await GetAllScomHealthStateAsync(new CancellationToken());
        }

        public async Task<FsDbHealthStateList> GetAllScomHealthStateAsync(CancellationToken ct)
        {
            var healthStateList = new FsDbHealthStateList();

            try
            {
                var allConnectors = _webAppRepo
                    .GetAllScomConnectorConfigurations()
                    .Where(w => w.Active
                                && w.CollectHealthState
                    )
                    .ToList();
                await Task.Run(() => Parallel.ForEach(allConnectors,
                    new ParallelOptions {MaxDegreeOfParallelism = MaxParallel},
                    c =>
                    {
                        var data = GetScomHealthStateFromSqLite(c);
                        lock (healthStateList)
                        {
                            healthStateList.AddRange(data);
                        }
                    }), ct);
                ct.ThrowIfCancellationRequested();
                return healthStateList;
            }
            catch (Exception exp)
            {
                Logger.Error("GetAllScomHealthStateAsync: error", exp);
                return healthStateList;
            }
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
                _webAppRepo.UpdateAllConfigurationInMemory(config);
                return data;
            }
            var fsdbConfig = _webAppRepo.GetFsDashboardConfig();
            var autoUpdateCache = (fsdbConfig.ContainsKey("AutoUpdateCache")
                                   && fsdbConfig["AutoUpdateCache"].Convert<bool>());
            if (autoUpdateCache)
            {
                Logger.Debug("GetScomHealthStateFromSqLite: GetLast");
                var cacheData = _sqLiteCache.GetLast(() => { return UpdateScomHealthStateSqLite(config); }
                    , config.ConfigId() + "UpdateScomHealthStateSqLite"
                    );
                return cacheData ?? data;
            }

            return UpdateScomHealthStateSqLite(config);
        }

        public FsDbHealthStateList UpdateScomHealthStateSqLite(ScomConnectorConfiguration config)
        {
            return _sqLiteCache.GetOrSet(() =>
            {
                //Logger.Debug($"UpdateScomHealthStateSqLite: Update: {config.ConfigId() + "UpdateScomHealthStateSqLite"}");
                try
                {
                    var scomConfig = config.ToScomConfiguration();
                    using (var repo = new ScomRepository(scomConfig))
                    {
                        //get Default Filter
                        var filters = new List<ScomHealthStateDataFilter>();

                        var repoData = AsyncHelper.RunSync(() => repo.GetHealthStateDataViewsAsync(filters));
                        var fsData = repoData?.ToFsDbHealthStateList(scomConfig);

                        config.CacheStatusTime = DateTime.Now.Add(scomConfig.CacheDatabaseTime);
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
                                $"UpdateScomHealthStateSqLite: {config.ConfigId()} Return {fsData.Count} cacheUntil: {config.CacheStatusTime}");
                            return fsData;
                        }
                        config.NumberOfStatus = 0;
                        config.Message = "HealthState: No Data Return.";
                        config.NumberOfRetry++;
                        Logger.Warn("UpdateScomHealthStateSqLite: no data:" + config.ConfigId());
                        config.Message = repo.RepoOperationStatus.Message;
                        config.ExceptionMessage =
                            repo.RepoOperationStatus.ExceptionMessage.Add(repo.RepoOperationStatus.ExceptionInnerMessage);
                        Logger.Debug(
                            $"UpdateScomHealthStateSqLite: From {config.ConfigId()}: # {fsData?.Count} Memory Cache Until: {config.CacheStatusTime}");

                        Logger.Warn($"UpdateScomHealthStateSqLite: Repo State: {repo.RepoOperationStatus.ToJson()}");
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
                    //             System.NullReferenceException: ¨Ã¥¼±Nª«¥ó°Ñ¦Ò³]©w¬°ª«¥óªº°õ¦æ­ÓÅé¡C
                    //©ó FsWeb.Repository.FsDashboardRepository.<> c__DisplayClass73_0.< UpdateScomHealthStateSqLite > b__0()

                    Logger.Error("UpdateScomHealthStateSqLite: Error." + config.ConfigId(), exp);
                }
                _webAppRepo.UpdateAllConfigurationInMemory(config);
                return null;
            }
                , config.ConfigId() + "UpdateScomHealthStateSqLite"
                , config.CacheRepoTime()
                );
        }

        public async Task UpdateAllScomHealthStateAsync()
        {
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
            await Task.Run(() => Parallel.ForEach(allConnectors,
                new ParallelOptions { MaxDegreeOfParallelism = MaxParallel }, 
                c => { UpdateScomHealthStateSqLite(c); }));
        }
    }
}