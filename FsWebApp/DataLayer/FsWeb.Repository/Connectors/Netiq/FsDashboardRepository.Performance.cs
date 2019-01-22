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
        private readonly ConcurrentDictionary<string, bool> _netiqPerfRunning =
            new ConcurrentDictionary<string, bool>();

        public async Task<FsDbPerformanceList> GetAllNetiqPerformanceAsync()
        {
            if (!_webAppRepo.FsModules
                .Exists(w => w.ModuleName == _webAppRepo.NetiqModule && w.IsEnabled))
                return new FsDbPerformanceList();
            //var perfList = new FsDbPerformanceList();
            var resultBag = new ConcurrentBag<FsDbPerformance>();
            var allConnectors = _webAppRepo
                .GetAllNetiqConnectorConfigurationsInMemory()
                .Where(w => w.Active
                            && w.CollectPerformance
                )
                .ToList();
            try
            {
                await Task.Run(() => Parallel.ForEach(allConnectors,
                    //new ParallelOptions {MaxDegreeOfParallelism = MaxParallel},
                    c =>
                    {
                        var data = GetNetiqPerformanceFromRuntime(c) ?? new FsDbPerformanceList();
                        data.AsParallel().ForAll(i => resultBag.Add(i));
                        //lock (perfList)
                        //{
                        //    perfList.AddRange(data);
                        //}
                    }));
            }
            catch (Exception exp)
            {
                Logger.Error("GetAllNetiqPerformanceAsync", exp);
            }

            //return perfList;
            return new FsDbPerformanceList(resultBag.ToList());
        }

        private FsDbPerformanceList GetNetiqPerformanceFromRuntime(NetiqConnectorConfiguration config)
        {
            if (_configuration.AutoUpdateCache)
            {
                return fsPerfCache.GetRuntimeData<FsDbPerformanceList>(config.ConfigId() + ".AllPerformance") ??
                       _sqLiteCache.GetLast<FsDbPerformanceList>(config.ConfigId() + ".AllPerformance");
                //return _cacheData.GetOrSetRuntimeData(() => GetNetiqFsDbPerformanceList(config),config.ConfigId() + ".AllPerformance");
            }
            return fsPerfCache.GetOrUpdateRuntimeData(() => GetNetiqFsDbPerformanceList(config),
                config.ConfigId() + ".AllPerformance");
        }

        private FsDbPerformanceList GetNetiqPerformanceFromSqLite(NetiqConnectorConfiguration config)
        {
            if (_configuration.AutoUpdateCache)
            {
                Logger.Debug("GetNetIQPerformanceFromSqLite: GetLast");
                return _sqLiteCache.GetLast(() => { return UpdateNetiqPerformanceSqLite(config); }
                    , config.ConfigId() + "AllPerformance"
                    ) ?? new FsDbPerformanceList();
            }

            return UpdateNetiqPerformanceSqLite(config) ?? new FsDbPerformanceList();
        }

        public FsDbPerformanceList UpdateNetiqPerformanceSqLite(NetiqConnectorConfiguration config)
        {
            if (_configuration.UseSqLiteCache)
            {
                return _sqLiteCache.GetOrSet(() =>
                {
                    //Logger.Debug(
                    //    $"UpdateNetIQPerformanceSqLite: Update: {config.ConfigId() + "UpdateNetIQPerformanceSqLite"}");
                    return GetNetiqFsDbPerformanceList(config);
                }
                    , config.ConfigId() + ".AllPerformance"
                    , config.CacheRepoTime()
                    );
            }
            return GetNetiqFsDbPerformanceList(config) ?? new FsDbPerformanceList();
        }

        public FsDbPerformanceList SaveNetiqPerformanceSqLite(NetiqConnectorConfiguration config,
            FsDbPerformanceList data)
        {
            if (data.IsNull())
            {
                return new FsDbPerformanceList();
            }
            if (_configuration.UseSqLiteCache)
            {
                return _sqLiteCache.GetOrSet(() => data
                , config.ConfigId() + ".AllPerformance"
                , config.CacheRepoTime()
                ) ?? new FsDbPerformanceList();
            }
            return data;
        }

        public FsDbPerformanceList GetNetiqFsDbPerformanceList(NetiqConnectorConfiguration config)
        {
            var lastData = new FsDbPerformanceList();
            if (!config.IsComplete)
            {
                Logger.Info("GetNetiqFsDbPerformanceList: Config not Complete:" + config.ConfigId());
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
                if (_netiqPerfRunning.ContainsKey(config.ConfigId()) ||
                    config.CachePerformanceTime > DateTime.Now)
                {
                    //Logger.Debug($"GetNetiqFsDbPerformanceList: return from Runtime. CacheTime:{config.CachePerformanceTime}");
                    //already running return runtime data. or in cachetime.
                    //var data = _cacheData.GetRuntimeData<FsDbPerformanceList>(config.ConfigId() + ".AllPerformance")?? 
                    var data = _sqLiteCache.GetLast(() =>
                        new FsDbPerformanceList()
                        , config.ConfigId() + ".AllPerformance"
                        //, config.CacheRepoTime()
                        );

                    Logger.Debug($"GetNetiqFsDbPerformanceList - GetLastdata: {config.ConfigId()}: {data?.Count} ");
                    return data;
                }
            }
            catch (Exception exp)
            {
                Logger.Error($"GetNetiqFsDbPerformanceList: GetRuntimeData Error?", exp);
                lastData = _sqLiteCache.GetLast(() =>
                    new FsDbPerformanceList()
                    , config.ConfigId() + ".AllPerformance"
                    //, config.CacheRepoTime()
                    );

                Logger.Info($"GetNetiqFsDbPerformanceList: No Data Get from sqLite. #{lastData?.Count}");
                return lastData;
            }


            try
            {
                _netiqPerfRunning.TryAdd(config.ConfigId(), true);

                var netiqConfig = config.ToNetiqConfiguration();
                using (var repo = new NetiqRepository(netiqConfig))
                {
                    //get Default Filter
                    var filters = new List<NetiqPerformanceDataFilter>();

                    config.CachePerformanceTime = DateTime.Now.Add(netiqConfig.CacheDatabaseTime);

                    var repoData = repo.GetPerformanceDataViewsAsync(filters).Result;
                    var repoHealthData =
                        repo.GetHealthStateDataViewsAsync(new List<NetiqHealthStateDataFilter>()).Result;

                    var fsData = repoData?.ToFsDbPerformanceList(repoHealthData, netiqConfig).FillExtraData(GetAllExtraDataList());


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
                            repo.RepoOperationStatus.ExceptionMessage.Add(
                                repo.RepoOperationStatus.ExceptionInnerMessage);
                        _webAppRepo.UpdateAllConfigurationInMemory(config);

                        Logger.Info(
                            $"GetNetiqFsDbPerformanceList: {config.ConfigId()} Return {fsData.Count} cacheUntil: {config.CachePerformanceTime}");
                        repo.Dispose();
                        return fsData;
                    }
                    config.CachePerformanceTime = DateTime.Now.AddSeconds(20);
                    config.NumberOfPerformance = 0;
                    config.PerformanceOperationMessage = "No Data Return.";
                    config.NumberOfRetry++;
                    Logger.Warn("GetNetiqFsDbPerformanceList: no data:" + config.ConfigId());
                    Logger.Warn($"GetNetiqFsDbPerformanceList: Repo State: {repo.RepoOperationStatus.ToJson()}");
                    config.PerformanceOperationMessage = repo.RepoOperationStatus.Message;
                    config.ExceptionMessage =
                        repo.RepoOperationStatus.ExceptionMessage.Add(repo.RepoOperationStatus.ExceptionInnerMessage);
                    Logger.Debug(
                        $"GetNetiqFsDbPerformanceList From {config.ConfigId()}: # {fsData?.Count} Memory Cache Until: {config.CacheStatusTime}");
                    repo.Dispose();
                }
            }
            catch (Exception exp)
            {
                config.CachePerformanceTime = DateTime.Now.AddSeconds(20);
                config.LastUpdateTime = DateTime.Now;
                config.NumberOfPerformance = 0;
                config.CanConnect = false;
                config.NumberOfRetry++;
                config.PerformanceOperationMessage = "Exception: " + exp.Message;
                config.ExceptionMessage = exp.InnerException?.Message;

                Logger.Error("GetNetiqFsDbPerformanceList: Error." + config.ConfigId(), exp);
            }
            finally
            {
                bool running;
                _netiqPerfRunning.TryRemove(config.ConfigId(), out running);
            }
            _webAppRepo.UpdateAllConfigurationInMemory(config);
            // get from sqlite;
            lastData = _sqLiteCache.GetLast(() => new FsDbPerformanceList()
                , config.ConfigId() + ".AllPerformance"
                //, config.CacheRepoTime()
                );

            Logger.Info($"GetNetiqFsDbPerformanceList: No Data Get from sqLite. #{lastData?.Count}");
            return lastData;
        }

        public async Task UpdateAllNetiqPerformanceAsync()
        {
            if (!_webAppRepo.FsModules
                     .Exists(w => w.ModuleName == _webAppRepo.NagiosModule && w.IsEnabled))
                return;
            var allConnectors = _webAppRepo
                .GetAllNetiqConnectorConfigurationsInMemory()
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
                    //new ParallelOptions {MaxDegreeOfParallelism = MaxParallel},
                    c =>
                    {
                        //update Runtime.//update Runtime data.
                        var returnData = GetNetiqFsDbPerformanceList(c);
                        if (returnData != null && returnData.Any())
                        {
                            fsPerfCache.GetOrUpdateRuntimeData(() => returnData,
                                c.ConfigId() + ".AllPerformance");
                            //save it to sqlite.
                            SaveFsDbPerformanceListSqLite(c.ConfigId(),
                                c.CacheRepoTime()
                                , returnData);
                        }
                    }));
            }
            catch (Exception exp)
            {
                Logger.Error("UpdateAllNetiqPerformanceAsync: Error", exp);
            }
        }
    }
}