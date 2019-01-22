using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsDashboard.Model;
using FsHelper.Netiq.Model;
using FsHelper.Netiq.Repository;
using FsWeb.Models;
using FsWeb.Repository.Connectors.Netiq.Helpers;
using FsWeb.Repository.FsDashboard.ExtraData;

namespace FsWeb.Repository
{
    public partial class FsDashboardRepository
    {
        //private static readonly object netiqRepoLock = new object();

        private readonly ConcurrentDictionary<string, bool> _netiqHealthRunning =
            new ConcurrentDictionary<string, bool>();

        public async Task<FsDbHealthStateList> GetAllNetIqHealthStateAsync()
        {
            if (!_webAppRepo.FsModules
                   .Exists(w => w.ModuleName == _webAppRepo.NetiqModule && w.IsEnabled))
                return new FsDbHealthStateList();
            //var healthStateList = new FsDbHealthStateList();
            var resultBag = new ConcurrentBag<FsDbHealthState>();
            try
            {
                var allConnectors = _webAppRepo
                    .GetAllNetiqConnectorConfigurationsInMemory()
                    .Where(w => w.Active
                                && w.CollectHealthState
                    )
                    .ToList();

                await Task.Run(() => Parallel.ForEach(allConnectors,
                    //new ParallelOptions { MaxDegreeOfParallelism = MaxParallel },
                    c =>
                    {
                        var data = GetNetiqHealthStateFromRuntime(c) ?? new FsDbHealthStateList();
                        data.AsParallel().ForAll(i => resultBag.Add(i));
                        //lock (healthStateList)
                        //{
                        //    healthStateList.AddRange(data);
                        //}
                    }));
            }
            catch (Exception exp)
            {
                Logger.Error("GetAllNetIQHealthStateAsync: error", exp);
            }

            //return healthStateList;
            return new FsDbHealthStateList(resultBag.ToList());
        }

        private FsDbHealthStateList GetNetiqHealthStateFromRuntime(NetiqConnectorConfiguration config)
        {
            if (_configuration.AutoUpdateCache)
            {
                return fsHealthStateCache.GetRuntimeData<FsDbHealthStateList>(config.ConfigId() + ".AllHealthState") ??
                       _sqLiteCache.GetLast<FsDbHealthStateList>(config.ConfigId() + ".AllHealthState");

                //return _cacheData.GetOrSetRuntimeData(() => GetNetiqFsDbHealthStateList(config),
                //    config.ConfigId() + ".AllHealthState");
            }
            return fsHealthStateCache.GetOrUpdateRuntimeData(() => GetNetiqFsDbHealthStateList(config),
                config.ConfigId() + ".AllHealthState");
        }

        private FsDbHealthStateList GetNetIQHealthStateFromSqLite(NetiqConnectorConfiguration config)
        {
            if (_configuration.AutoUpdateCache)
            {
                Logger.Debug("GetNetIQHealthStateFromSqLite: GetLast");
                var cacheData = _sqLiteCache.GetLast(() => { return UpdateNetiqHealthStateSqLite(config); }
                    , config.ConfigId() + ".AllHealthstate"
                    );
                return cacheData ?? new FsDbHealthStateList();
            }

            return UpdateNetiqHealthStateSqLite(config);
        }

        private FsDbHealthStateList UpdateNetiqHealthStateSqLite(NetiqConnectorConfiguration config)
        {
            if (_configuration.UseSqLiteCache)
            {
                return _sqLiteCache.GetOrSet(() => { return GetNetiqFsDbHealthStateList(config); }
                    , config.ConfigId() + ".AllHealthstate"
                    , config.CacheRepoTime()
                    );
            }
            return GetNetiqFsDbHealthStateList(config) ?? new FsDbHealthStateList();
        }

        private FsDbHealthStateList SaveNetiqHealthStateSqLite(NetiqConnectorConfiguration config,
            FsDbHealthStateList data)
        {
            if (data == null)
            {
                return new FsDbHealthStateList();
            }
            if (_configuration.UseSqLiteCache)
            {
                return _sqLiteCache.GetOrSet(() => data
                    , config.ConfigId() + ".AllHealthstate"
                    , config.CacheRepoTime()
                    );
            }
            return data;
        }

        public FsDbHealthStateList GetNetiqFsDbHealthStateList(NetiqConnectorConfiguration config)
        {
            var lastData = new FsDbHealthStateList();
            if (!config.IsComplete)
            {
                Logger.Info("GetNetiqFsDbHealthStateList: Config not Complete:" + config.ConfigId());
                config.NumberOfStatus = 0;
                config.CacheStatusTime = DateTime.Now;
                config.CanConnect = false;
                config.Message = "Config not Complete.";
                config.NumberOfRetry++;
                _webAppRepo.UpdateAllConfigurationInMemory(config);
                return lastData;
            }
            try
            {
                if (_netiqHealthRunning.ContainsKey(config.ConfigId()) || config.CacheStatusTime > DateTime.Now)
                {
                    Logger.Debug($"GetNetiqFsDbHealthStateList: return from Runtime. CacheTime:{config.CacheStatusTime}");
                    //already running return runtime data. or in cachetime.
                    //var data = _cacheData.GetRuntimeData<FsDbHealthStateList>(config.ConfigId() + ".AllHealthState")?? 
                    var data = _sqLiteCache.GetLast(() => new FsDbHealthStateList(),
                        config.ConfigId() + ".AllHealthState"
                        );

                    Logger.Debug($"GetNetiqFsDbHealthStateList - Get LastData: {config.ConfigId()}: {data?.Count} ");
                    return data;
                }
            }
            catch (Exception exp)
            {
                Logger.Error($"GetNetiqFsDbHealthStateList: GetRuntimeData Error?", exp);
                lastData = _sqLiteCache.GetLast(() => new FsDbHealthStateList(),
                    config.ConfigId() + ".AllHealthState"
                    );
                Logger.Info($"GetNetiqFsDbHealthStateList: No Data Get from sqLite. #{lastData?.Count}");
                return lastData;
            }

            //Logger.Info($"GetNetiqFsDbHealthStateList: Call For {config.ConfigId()}");
            //lock (netiqRepoLock)
            //{
            try
            {
                _netiqHealthRunning.TryAdd(config.ConfigId(), true);
                var netiqConfig = config.ToNetiqConfiguration();

                //Logger.Info(
                //    $"GetNetiqFsDbHealthStateList: For {config.ConfigId()}, netiqConfig: {netiqConfig.GetConfigId()}");

                using (var repo = new NetiqRepository(netiqConfig))
                {
                    //Logger.Info(
                    //    $"GetNetiqFsDbHealthStateList: For {config.ConfigId()}, netiqConfig: {netiqConfig.GetConfigId()}, repo: {repo.NetiqConfiguration.GetConfigId()}");

                    //get Default Filter
                    var filters = new List<NetiqHealthStateDataFilter>();
                    //update time first may be db delay update time.
                    config.CacheStatusTime = DateTime.Now.Add(netiqConfig.CacheDatabaseTime);

                    var repoData = repo.GetHealthStateDataViewsAsync(filters).Result;
                    var fsData = repoData?.ToFsDbHealthStateList(netiqConfig).FillExtraData(GetAllExtraDataList());

                    config.LastUpdateTime = DateTime.Now;

                    if (fsData != null && fsData.Any())
                    {
                        config.NumberOfStatus = fsData.Count;
                        config.LastStatusTime = fsData.Max(m => m.ModificationTime);
                        config.NumberOfRetry = 0;
                        config.CanConnect = true;
                        config.StatusOperationMessage = repo.RepoOperationStatus.Message
                                                        +
                                                        $"Cache Until: {config.CacheStatusTime.ToString("MM/dd HH:mm:ss")}\n";
                        config.ExceptionMessage =
                            repo.RepoOperationStatus.ExceptionMessage.Add(
                                repo.RepoOperationStatus.ExceptionInnerMessage);
                        _webAppRepo.UpdateAllConfigurationInMemory(config);
                        Logger.Info(
                            $"GetNetiqFsDbHealthStateList: {config.ConfigId()} Return {fsData.Count} cacheUntil: {config.CacheStatusTime}");
                        repo.Dispose();
                        return fsData;
                    }

                    config.CacheStatusTime = DateTime.Now.AddSeconds(20);
                    config.NumberOfStatus = 0;
                    config.StatusOperationMessage = "No Data Return.";
                    config.NumberOfRetry++;
                    Logger.Warn("GetNetiqFsDbHealthStateList: no data:" + config.ConfigId());
                    Logger.Warn($"GetNetiqFsDbHealthStateList: Repo State: {repo.RepoOperationStatus.ToJson()}");
                    config.StatusOperationMessage = repo.RepoOperationStatus.Message;
                    config.ExceptionMessage =
                        repo.RepoOperationStatus.ExceptionMessage.Add(repo.RepoOperationStatus.ExceptionInnerMessage);
                    Logger.Debug(
                        $"GetNetiqFsDbHealthStateList: From {config.ConfigId()}: # {fsData?.Count} Memory Cache Until: {config.CacheStatusTime}");

                    Logger.Warn($"GetNetiqFsDbHealthStateList: Repo State: {repo.RepoOperationStatus.ToJson()}");
                    repo.Dispose();
                }
            }
            catch (Exception exp)
            {
                config.CacheStatusTime = DateTime.Now.AddSeconds(20);
                config.LastUpdateTime = DateTime.Now;
                config.NumberOfStatus = 0;
                config.CanConnect = false;
                config.NumberOfRetry++;
                config.StatusOperationMessage = "Exception: " + exp.Message;
                config.ExceptionMessage = exp.InnerException?.Message;

                Logger.Error("GetNetiqFsDbHealthStateList: Error." + config.ConfigId(), exp);
            }
            finally
            {
                bool running;
                _netiqHealthRunning.TryRemove(config.ConfigId(), out running);
            }
            //}

            _webAppRepo.UpdateAllConfigurationInMemory(config);
            lastData = _sqLiteCache.GetLast(() => new FsDbHealthStateList(),
                config.ConfigId() + ".AllHealthstate"
                );
            Logger.Info($"GetNetiqFsDbHealthStateList: No Data Get from sqLite. #{lastData?.Count}");
            return lastData;
        }

        public async Task UpdateAllNetIqHealthStateAsync()
        {
            if (!_webAppRepo.FsModules
                     .Exists(w => w.ModuleName == _webAppRepo.NetiqModule && w.IsEnabled))
                return;
            var allConnectors = _webAppRepo
                .GetAllNetiqConnectorConfigurationsInMemory()
                .Where(w => w.Active
                            && w.CollectHealthState
                            && w.CacheStatusTime <= DateTime.Now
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
                        //update Runtime data.
                        //Logger.Debug($"UpdateAllNetIqHealthStateAsync: {c.ConfigId()}");
                        var returnData = GetNetiqFsDbHealthStateList(c);
                        if (returnData != null && returnData.Any())
                        {
                            fsHealthStateCache.GetOrUpdateRuntimeData(() => returnData,
                                c.ConfigId() + ".AllHealthState");

                            SaveFsDbHealthStateSqLite(c.ConfigId(),
                                c.CacheRepoTime(),
                                returnData
                                );
                        }
                    }));
            }
            catch (Exception exp)
            {
                Logger.Error("UpdateAllNetIqHealthStateAsync: error", exp);
            }
        }
    }
}