using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsDashboard.Model;
using FsWeb.Models;
using FsWeb.Repository.Connectors.Scom.Helpers;
using FsWeb.Repository.FsDashboard.ExtraData;
using FsWeb.Repository.Scom.Helpers;
using FSHelper.Scom.Model;
using FSHelper.Scom.Repository;

namespace FsWeb.Repository
{
    public partial class FsDashboardRepository
    {
        private readonly ConcurrentDictionary<string, bool> _scomHealthRunning =
            new ConcurrentDictionary<string, bool>();

        public async Task<FsDbHealthStateList> GetAllScomHealthStateAsync()
        {
            return await GetAllScomHealthStateAsync(new CancellationToken());
        }

        public async Task<FsDbHealthStateList> GetAllScomHealthStateAsync(CancellationToken ct)
        {
            if (!_webAppRepo.FsModules
                   .Exists(w => w.ModuleName == _webAppRepo.ScomModule && w.IsEnabled))
                return new FsDbHealthStateList();
            //var healthStateList = new FsDbHealthStateList();
            var resultBag = new ConcurrentBag<FsDbHealthState>();
            try
            {
                var allConnectors = _webAppRepo
                    .GetAllScomConnectorConfigurationsInMemory()
                    .Where(w => w.Active
                                && w.CollectHealthState
                    )
                    .ToList();
                try
                {
                    await Task.Run(() => Parallel.ForEach(allConnectors,
                        //new ParallelOptions {MaxDegreeOfParallelism = MaxParallel},
                        c =>
                        {
                            var data = GetScomHealthStateFromRuntime(c) ?? new FsDbHealthStateList();
                            //Logger.Debug(
                            //    $"GetAllScomHealthStateAsync: {c.ScomDbDataSource}: {c.ScomDbDatabase} Get: {data.Count}");
                            data.AsParallel().ForAll(i => resultBag.Add(i));
                            //lock (healthStateList)
                            //{
                            //    healthStateList.AddRange(data);
                            //}
                        }), ct);
                    //ct.ThrowIfCancellationRequested();
                }
                catch (Exception exp)
                {
                    Logger.Error("GetAllScomHealthStateAsync: Error", exp);
                }

                //return healthStateList;
                return new FsDbHealthStateList(resultBag.ToList());
            }
            catch (Exception exp)
            {
                Logger.Error("GetAllScomHealthStateAsync: error", exp);
            }
            return new FsDbHealthStateList();
        }

        private FsDbHealthStateList GetScomHealthStateFromRuntime(ScomConnectorConfiguration config)
        {
            if (_configuration.AutoUpdateCache)
            {
                return fsHealthStateCache.GetRuntimeData<FsDbHealthStateList>(config.ConfigId() + ".AllHealthState") ??
                       _sqLiteCache.GetLast<FsDbHealthStateList>(config.ConfigId() + ".AllHealthState");

                //return _cacheData.GetOrSetRuntimeData(() => GetScomFsDbHealthStateList(config),                    config.ConfigId() + ".AllHealthState");
            }
            return fsHealthStateCache.GetOrUpdateRuntimeData(() => GetScomFsDbHealthStateList(config),
                config.ConfigId() + ".AllHealthState");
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
            if (_configuration.AutoUpdateCache)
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
            if (_configuration.UseSqLiteCache)
            {
                return _sqLiteCache.GetOrSet(() => { return GetScomFsDbHealthStateList(config); }
                    , config.ConfigId() + ".AllHealthstate"
                    , config.CacheRepoTime()
                    );
            }
            return GetScomFsDbHealthStateList(config);
        }

        private FsDbHealthStateList SaveScomHealthStateListSqlite(ScomConnectorConfiguration config,
            FsDbHealthStateList data)
        {
            if (data == null)
            {
                return new FsDbHealthStateList();
            }
            if (_configuration.UseSqLiteCache)
            {
                return _sqLiteCache.GetOrSet(() => data,
                    config.ConfigId() + ".AllHealthState",
                    config.CacheRepoTime());
            }
            return data;
        }

        public FsDbHealthStateList GetScomFsDbHealthStateList(ScomConnectorConfiguration config)
        {
            var lastData = new FsDbHealthStateList();
            if (!config.IsComplete)
            {
                Logger.Info("GetScomFsDbHealthStateList: Config not Complete:" + config.ConfigId());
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
                if (_scomHealthRunning.ContainsKey(config.ConfigId()) || config.CacheStatusTime > DateTime.Now)
                {
                    Logger.Debug($"GetScomFsDbHealthStateList: return from Runtime. CacheTime:{config.CacheStatusTime}");
                    //already running return runtime data. or in cachetime.
                    //var data = _cacheData.GetRuntimeData<FsDbHealthStateList>(config.ConfigId() + ".AllHealthState") ??
                    var data = _sqLiteCache.GetLast(() => new FsDbHealthStateList(),
                        config.ConfigId() + ".AllHealthState"
                        );

                    Logger.Debug($"GetScomFsDbHealthStateList - GetLastData: {config.ConfigId()}: {data?.Count} ");
                    return data;
                }
            }
            catch (Exception exp)
            {
                Logger.Error($"GetScomFsDbHealthStateList: GetRuntimeData Error?", exp);
                lastData = _sqLiteCache.GetLast(() => new FsDbHealthStateList(),
                    config.ConfigId() + ".AllHealthState"
                    );
                Logger.Info($"GetScomFsDbHealthStateList: No Data Get from sqLite. #{lastData?.Count}");
                return lastData;
            }


            //Logger.Debug($"UpdateScomHealthStateSqLite: Update: {config.ConfigId() + "UpdateScomHealthStateSqLite"}");
            try
            {
                _scomHealthRunning.TryAdd(config.ConfigId(), true);
                var scomConfig = config.ToScomConfiguration();
                using (var repo = new ScomRepository(scomConfig))
                {
                    //get Default Filter
                    var filters = new List<ScomHealthStateDataFilter>();

                    config.CacheStatusTime = DateTime.Now.Add(scomConfig.CacheDatabaseTime);
                    var repoData = repo.GetHealthStateDataViewsAsync(filters).Result;
                    var fsData = repoData?.ToFsDbHealthStateList(scomConfig).FillExtraData(GetAllExtraDataList());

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
                        Logger.Debug(
                            $"GetScomFsDbHealthStateList: {config.ConfigId()} Return {fsData.Count} cacheUntil: {config.CacheStatusTime}");
                        repo.Dispose();
                        return fsData;
                    }

                    config.CacheStatusTime = DateTime.Now.AddSeconds(20);
                    config.NumberOfStatus = 0;
                    config.StatusOperationMessage = "HealthState: No Data Return.";
                    config.NumberOfRetry++;
                    Logger.Warn("GetScomFsDbHealthStateList: no data:" + config.ConfigId());
                    config.StatusOperationMessage = repo.RepoOperationStatus.Message;
                    config.ExceptionMessage =
                        repo.RepoOperationStatus.ExceptionMessage.Add(repo.RepoOperationStatus.ExceptionInnerMessage);
                    Logger.Debug(
                        $"GetScomFsDbHealthStateList: From {config.ConfigId()}: # {fsData?.Count} Memory Cache Until: {config.CacheStatusTime}");

                    Logger.Warn($"GetScomFsDbHealthStateList: Repo State: {repo.RepoOperationStatus.ToJson()}");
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
                //             System.NullReferenceException: ¨Ã¥¼±Nª«¥ó°Ñ¦Ò³]©w¬°ª«¥óªº°õ¦æ­ÓÅé¡C
                //©ó FsWeb.Repository.FsDashboardRepository.<> c__DisplayClass73_0.< UpdateScomHealthStateSqLite > b__0()

                Logger.Error("GetScomFsDbHealthStateList: Error." + config.ConfigId(), exp);
            }
            finally
            {
                bool running;
                _scomHealthRunning.TryRemove(config.ConfigId(), out running);
            }
            _webAppRepo.UpdateAllConfigurationInMemory(config);
            lastData = _sqLiteCache.GetLast(() => new FsDbHealthStateList(),
                config.ConfigId() + ".AllHealthstate");

            Logger.Info($"GetScomFsDbHealthStateList: No Data Get from sqLite. #{lastData?.Count}");
            return lastData;
        }

        public async Task UpdateAllScomHealthStateAsync()
        {
            if (!_webAppRepo.FsModules
                     .Exists(w => w.ModuleName == _webAppRepo.ScomModule && w.IsEnabled))
                return;
            var allConnectors = _webAppRepo
                .GetAllScomConnectorConfigurationsInMemory()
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
                    //new ParallelOptions {MaxDegreeOfParallelism = MaxParallel},
                    c =>
                    {
                        var returnData = GetScomFsDbHealthStateList(c);
                        if (returnData != null && returnData.Any())
                        {
                            fsHealthStateCache.GetOrUpdateRuntimeData(() => returnData,
                                c.ConfigId() + ".AllHealthState");
                            SaveScomHealthStateListSqlite(c, returnData);
                        }
                    }));
            }
            catch (Exception exp)
            {
                Logger.Error("UpdateAllScomHealthStateAsync: Error", exp);
            }
        }
    }
}