using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsDashboard.Model;
using FsHelper.Zabbix.Repository;
using FsWeb.Models;
using FsWeb.Repository.Connectors.Zabbix.Helpers;
using FsWeb.Repository.FsDashboard.ExtraData;

namespace FsWeb.Repository
{
    public partial class FsDashboardRepository
    {
        private readonly ConcurrentDictionary<string, bool> _zabbixHealthRunning =
            new ConcurrentDictionary<string, bool>();

        public async Task<FsDbHealthStateList> GetAllZabbixHealthStateAsync()
        {
            return await GetAllZabbixHealthStateAsync(new CancellationToken());
        }

        public async Task<FsDbHealthStateList> GetAllZabbixHealthStateAsync(CancellationToken ct)
        {
            if (!_webAppRepo.FsModules
                     .Exists(w => w.ModuleName == _webAppRepo.ZabbixModule && w.IsEnabled))
                return new FsDbHealthStateList();
            //var healthStateList = new FsDbHealthStateList();
            var resultBag = new ConcurrentBag<FsDbHealthState>();
            try
            {
                var allConnectors = _webAppRepo
                    .GetAllZabbixConnectorConfigurationsInMemory()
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
                            var data = GetZabbixHealthStateFromRuntime(c) ?? new FsDbHealthStateList();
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
                    Logger.Error("GetAllZabbixHealthStateAsync: Error", exp);
                }

                //return healthStateList;
                return new FsDbHealthStateList(resultBag.ToList());
            }
            catch (Exception exp)
            {
                Logger.Error("GetAllZabbixHealthStateAsync: error", exp);
            }
            return new FsDbHealthStateList();
        }

        private FsDbHealthStateList GetZabbixHealthStateFromRuntime(ZabbixConnectorConfiguration config)
        {
            if (_configuration.AutoUpdateCache)
            {
                return fsHealthStateCache.GetRuntimeData<FsDbHealthStateList>(config.ConfigId() + ".AllHealthState") ??
                       _sqLiteCache.GetLast<FsDbHealthStateList>(config.ConfigId() + ".AllHealthState");

                //return fsHealthStateCache.GetOrSetRuntimeData(() => GetScomFsDbHealthStateList(config),                    config.ConfigId() + ".AllHealthState");
            }
            return fsHealthStateCache.GetOrUpdateRuntimeData(() => GetZabbixFsDbHealthStateList(config),
                config.ConfigId() + ".AllHealthState");
        }

        private FsDbHealthStateList GetZabbixFsDbHealthStateList(ZabbixConnectorConfiguration config)
        {
            var lastData = new FsDbHealthStateList();
            if (!config.IsComplete)
            {
                Logger.Info("GetZabbixFsDbHealthStateList: Config not Complete:" + config.ConfigId());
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
                if (_zabbixHealthRunning.ContainsKey(config.ConfigId()) || config.CacheStatusTime > DateTime.Now)
                {
                    Logger.Debug(
                        $"GetZabbixFsDbHealthStateList: return from Runtime. CacheTime:{config.CacheStatusTime}");
                    //already running return runtime data. or in cachetime.
                    //var data = fsHealthStateCache.GetRuntimeData<FsDbHealthStateList>(config.ConfigId() + ".AllHealthState") ??
                    var data = _sqLiteCache.GetLast(() => new FsDbHealthStateList(),
                        config.ConfigId() + ".AllHealthState"
                        );

                    Logger.Debug(
                        $"GetZabbixFsDbHealthStateList - GetLastData From sqLite: {config.ConfigId()}: {data?.Count} ");
                    return data;
                }
            }
            catch (Exception exp)
            {
                Logger.Error($"GetZabbixFsDbHealthStateList: GetRuntimeData Error?", exp);
                lastData = _sqLiteCache.GetLast(() => new FsDbHealthStateList(),
                    config.ConfigId() + ".AllHealthState"
                    );
                Logger.Info($"GetZabbixFsDbHealthStateList: No Data Get from sqLite. #{lastData?.Count}");
                return lastData;
            }


            //Logger.Debug($"UpdateScomHealthStateSqLite: Update: {config.ConfigId() + "UpdateScomHealthStateSqLite"}");
            try
            {
                _zabbixHealthRunning.TryAdd(config.ConfigId(), true);
                var zabbixConfig = config.ToZabbixConfiguration();

                using (var repo = new ZabbixRepository(zabbixConfig))
                {
                    //get Default Filter
                    //var filters = new List<ZabbixHealthStateDataFilter>();

                    //config.CacheStatusTime = DateTime.Now.Add(zabbixConfig.CacheDatabaseTime);
                    config.CacheStatusTime = DateTime.Now.AddMinutes(config.CacheDatabaseMinute);
                    var repoData = repo.GetAllHealhStateDataViewsAsync().Result;

                    var fsData = repoData?.ToFsDbHealthStateList(zabbixConfig).FillExtraData(GetAllExtraDataList());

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
                            $"GetZabbixFsDbHealthStateList: {config.ConfigId()} Return {fsData.Count} cacheUntil: {config.CacheStatusTime}");

                        repo.Dispose();
                        return fsData;
                    }

                    config.CacheStatusTime = DateTime.Now.AddSeconds(20);
                    config.NumberOfStatus = 0;
                    config.StatusOperationMessage = "HealthState: No Data Return.";
                    config.NumberOfRetry++;
                    Logger.Warn("GetZabbixFsDbHealthStateList: no data:" + config.ConfigId());
                    config.StatusOperationMessage = repo.RepoOperationStatus.Message;
                    config.ExceptionMessage =
                        repo.RepoOperationStatus.ExceptionMessage.Add(repo.RepoOperationStatus.ExceptionInnerMessage);
                    Logger.Debug(
                        $"GetZabbixFsDbHealthStateList: From {config.ConfigId()}: # {fsData?.Count} Memory Cache Until: {config.CacheStatusTime}");

                    Logger.Warn($"GetZabbixFsDbHealthStateList: Repo State: {repo.RepoOperationStatus.ToJson()}");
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

                Logger.Error("GetZabbixFsDbHealthStateList: Error." + config.ConfigId(), exp);
            }
            finally
            {
                bool running;
                _zabbixHealthRunning.TryRemove(config.ConfigId(), out running);
            }
            _webAppRepo.UpdateAllConfigurationInMemory(config);
            lastData = _sqLiteCache.GetLast(() => new FsDbHealthStateList(),
                config.ConfigId() + ".AllHealthstate");

            Logger.Info($"GetZabbixFsDbHealthStateList: No Data Get from sqLite. #{lastData?.Count}");
            return lastData;
        }

        public async Task UpdateAllZabbixHealthStateAsync()
        {
            if (!_webAppRepo.FsModules
                     .Exists(w => w.ModuleName == _webAppRepo.ZabbixModule && w.IsEnabled))
                return;
            var allConnectors = _webAppRepo
                .GetAllZabbixConnectorConfigurationsInMemory()
                .Where(w => w.Active
                            && w.CollectHealthState
                            && w.CacheStatusTime <= DateTime.Now
                            && (
                                w.NumberOfRetry < 30
                                || DateTime.Now.Subtract(w.LastUpdateTime).TotalMinutes >= 5
                                ))
                .ToList();
            try
            {
                await Task.Run(() => Parallel.ForEach(allConnectors,
                    c =>
                    {
                        var returnData = GetZabbixFsDbHealthStateList(c);
                        if (returnData != null && returnData.Any())
                        {
                            fsHealthStateCache.GetOrUpdateRuntimeData(() => returnData, c.ConfigId() + ".AllHealthState");
                            //save to sqlite??
                        }
                    }
                    ));
            }
            catch (Exception ex)
            {
                Logger.Error($"UpdateAllZabbixHealthStateAsync: Error", ex);
            }
        }
    }
}