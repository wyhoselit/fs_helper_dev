using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsDashboard.Model;
using FsWeb.Models;
using FsWeb.Repository.Connectors.Icinga.Helpers;
using FsWeb.Repository.FsDashboard.ExtraData;
using FSHelper.Icinga.Repository;

namespace FsWeb.Repository
{
    public partial class FsDashboardRepository
    {
        private readonly ConcurrentDictionary<string, bool> _icingaHealthRunning =
            new ConcurrentDictionary<string, bool>();

        public async Task<FsDbHealthStateList> GetAllIcingaHealthStateAsync()
        {
            
            if (!_webAppRepo.FsModules
                .Exists(w => w.ModuleName == _webAppRepo.IcingaModule && w.IsEnabled))
                return new FsDbHealthStateList();
            //https://stackoverflow.com/questions/8001748/parallel-foreach-with-adding-to-list
            //var healthStateList = new FsDbHealthStateList();
            var healthStateBag = new ConcurrentBag<FsDbHealthState>();

            var allConnectors = _webAppRepo
                .GetAllIcingaConnectorConfiguations()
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
                        var data = GetIcingaHealthStateFromRuntime(c) ?? new FsDbHealthStateList();
                        data.AsParallel().ForAll(i => healthStateBag.Add(i));
                        //lock (healthStateList)
                        //{
                        //    healthStateList.AddRange(data);
                        //}
                    }));
            }
            catch (Exception exp)
            {
                Logger.Error("GetAllIcingaHealthStateAsync: Error", exp);
            }


            //return healthStateList;
            return new FsDbHealthStateList(healthStateBag.ToList());
        }

        private FsDbHealthStateList GetIcingaHealthStateFromRuntime(IcingaConnectorConfiguration config)
        {
            if (_configuration.AutoUpdateCache)
            {
                return fsHealthStateCache.GetRuntimeData<FsDbHealthStateList>(config.ConfigId() + ".AllHealthState") ??
                       _sqLiteCache.GetLast<FsDbHealthStateList>(
                           config.ConfigId() + ".AllHealthState"
                           );

                //return _cacheData.GetOrSetRuntimeData(() => GetIcingaFsDbHealthStateList(config),
                //    config.ConfigId() + ".AllHealthState");
            }
            return fsHealthStateCache.GetOrUpdateRuntimeData(() => GetIcingaFsDbHealthStateList(config),
                config.ConfigId() + ".AllHealthState");
        }

        //private FsDbHealthStateList GetIcingaHealthStateFromSqLite(IcingaConnectorConfiguration config)
        //{
        //    if (_configuration.AutoUpdateCache)
        //    {
        //        Logger.Debug("GetIcingaHealthStateFromSqLite: GetLast");
        //        return _sqLiteCache.GetLast(() => { return UpdateIcingaHealthStateSqLite(config); }
        //            , config.ConfigId() + ".AllHealthState"
        //            ) ?? new FsDbHealthStateList();
        //    }

        //    return UpdateIcingaHealthStateSqLite(config);
        //}

        //private FsDbHealthStateList UpdateIcingaHealthStateSqLite(IcingaConnectorConfiguration config)
        //{
        //    if (_configuration.UseSqLiteCache)
        //    {
        //        return _sqLiteCache.GetOrSet(() => { return GetIcingaFsDbHealthStateList(config); }
        //            , config.ConfigId() + ".AllHealthState"
        //            , TimeSpan.FromMinutes(config.CacheDatabaseMinute)
        //            );
        //    }
        //    return GetIcingaFsDbHealthStateList(config);
        //}

        public FsDbHealthStateList GetIcingaFsDbHealthStateList(IcingaConnectorConfiguration config)
        {
            var lastData = new FsDbHealthStateList();
            if (!config.IsComplete)
            {
                Logger.Info("GetIcingaFsDbHealthStateList: Config not Complete:" + config.ConfigId());
                config.NumberOfStatus = 0;
                config.CacheStatusTime = DateTime.Now;
                config.CanConnect = false;
                config.Message = "Config not Complete.";
                config.NumberOfRetry++;
                _webAppRepo.UpdateAllConfigurationInMemory(config.ToGeneralConnectorConfiguation());
                return lastData;
            }

            try
            {
                if (_icingaHealthRunning.ContainsKey(config.ConfigId()) || config.CacheStatusTime > DateTime.Now)
                {
                    Logger.Debug(
                        $"GetIcingaFsDbHealthStateList: return from Runtime. CacheTime:{config.CacheStatusTime}");
                    //already running return runtime data. or in cachetime.
                    //var data = _cacheData.GetRuntimeData<FsDbHealthStateList>(config.ConfigId() + ".AllHealthState")??
                    var data = _sqLiteCache.GetLast(() => new FsDbHealthStateList(),
                        config.ConfigId() + ".AllHealthState"
                        );

                    Logger.Debug($"GetIcingaFsDbHealthStateList - GetlastData: {config.ConfigId()}: {data?.Count} ");
                    return data;
                }
            }
            catch (Exception exp)
            {
                Logger.Error($"GetIcingaFsDbHealthStateList: GetRuntimeData Error?", exp);
                lastData = _sqLiteCache.GetLast(() => new FsDbHealthStateList(),
                    config.ConfigId() + ".AllHealthState"
                    );
                Logger.Info($"GetIcingaFsDbHealthStateList: No Data Get from sqLite. #{lastData?.Count}");
                return lastData;
            }

            //Logger.Debug(
            //   $"UpdateIcingaHealthStateSqLite: Update: {config.ConfigId + "UpdateIcingaHealthStateSqLite"}");
            try
            {
                _icingaHealthRunning.TryAdd(config.ConfigId(), true);
                var icingaConfig = config.ToIcingaConfiguration();
                using (var repo = new IcingaRepository(icingaConfig))
                {
                    //get Default Filter

                    config.CacheStatusTime = DateTime.Now.Add(icingaConfig.CacheDatabaseTime);
                    var repoData = repo.GetAllServiceData;

                    var fsData = repoData?.ToFsDbHealthStateList(icingaConfig).FillExtraData(GetAllExtraDataList());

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
                        _webAppRepo.UpdateAllConfigurationInMemory(config.ToGeneralConnectorConfiguation());

                        Logger.Debug(
                            $"UpdateIcingaHealthStateSqLite: {config.ConfigId()} Return {fsData.Count} cacheUntil: {config.CacheStatusTime}");
                        repo.Dispose();
                        return fsData;
                    }
                    config.CacheStatusTime = DateTime.Now.AddSeconds(20);
                    config.NumberOfStatus = 0;
                    config.StatusOperationMessage = "No Data Return.";
                    config.NumberOfRetry++;
                    Logger.Warn("GetIcingaFsDbHealthStateList: no data:" + config.ConfigId());
                    config.StatusOperationMessage = repo.RepoOperationStatus.Message;
                    config.ExceptionMessage =
                        repo.RepoOperationStatus.ExceptionMessage.Add(repo.RepoOperationStatus.ExceptionInnerMessage);
                    Logger.Debug(
                        $"GetIcingaFsDbHealthStateList: From {config.ConfigId()}: # {fsData?.Count} Memory Cache Until: {config.CacheStatusTime}");

                    Logger.Warn($"GetIcingaFsDbHealthStateList: Repo State: {repo.RepoOperationStatus.ToJson()}");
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

                Logger.Error("GetIcingaFsDbHealthStateList: Error." + config.ConfigId(), exp);
            }
            finally
            {
                bool running;
                _icingaHealthRunning.TryRemove(config.ConfigId(), out running);
            }
            _webAppRepo.UpdateAllConfigurationInMemory(config.ToGeneralConnectorConfiguation());
            lastData = _sqLiteCache.GetLast(() => new FsDbHealthStateList(),
                config.ConfigId() + ".AllHealthstate"
                );
            Logger.Info($"GetIcingaFsDbHealthStateList: No Data Get from sqLite. #{lastData?.Count}");
            return lastData;
        }

        public async Task UpdateAllIcingaHealthStateAsync()
        {
            if (!_webAppRepo.FsModules
                  .Exists(w => w.ModuleName == _webAppRepo.IcingaModule && w.IsEnabled))
                return;
            
                var allConnectors = _webAppRepo
                .GetAllIcingaConnectorConfiguations()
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
                        var returnData = GetIcingaFsDbHealthStateList(c);
                        if (returnData != null && returnData.Any())
                        {
                            fsHealthStateCache.GetOrUpdateRuntimeData(() => returnData,
                                c.ConfigId() + ".AllHealthState");

                            SaveFsDbHealthStateSqLite(
                                c.ConfigId(),
                                TimeSpan.FromMinutes(c.CacheDatabaseMinute),
                                returnData);
                        }
                    }));
            }
            catch (Exception exp)
            {
                Logger.Error("UpdateAllIcingaHealthStateAsync: Error", exp);
            }
        }
    }
}