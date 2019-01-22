using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsDashboard.Model;
using FsWeb.Models;
using FsWeb.Repository.FsDashboard.ExtraData;
using FsWeb.Repository.Nagios.Helpers;
using FSHelper.Nagios.Model;
using FSHelper.Nagios.Repository;
using FSHelper.Repo.SqLite;

namespace FsWeb.Repository
{
    public partial class FsDashboardRepository
    {

        private readonly ConcurrentDictionary<string, bool> _nagiosHealthRunning =
            new ConcurrentDictionary<string, bool>();

        private ISqLiteCacheRepository _nagiosSqliteCache = new SqLiteCacheRepository();
        public async Task<FsDbHealthStateList> GetAllNagiosHealthStateAsync()
        {
            if (!_webAppRepo.FsModules
                .Exists(w => w.ModuleName == _webAppRepo.NagiosModule && w.IsEnabled))
                return new FsDbHealthStateList();
            //https://stackoverflow.com/questions/8001748/parallel-foreach-with-adding-to-list
            //var healthStateList = new FsDbHealthStateList();
            var healthStateBag = new ConcurrentBag<FsDbHealthState>();
            var allConnectors = _webAppRepo
                .GetAllNagiosConfigsInMemory()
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
                    var data = GetNagiosHealthStateFromRuntime(c) ?? new FsDbHealthStateList();
                    data.AsParallel().ForAll(i => healthStateBag.Add(i));
                    //lock (healthStateList)
                    //{
                    //    healthStateList.AddRange(data);
                    //}
                }));
            }
            catch (Exception exp)
            {
                Logger.Error("GetAllNagiosHealthStateAsync: Error", exp);
            }


            //return healthStateList;
            return new FsDbHealthStateList(healthStateBag.ToList()) ;
        }

        private FsDbHealthStateList GetNagiosHealthStateFromRuntime(NagiosConnectorConfiguration config)
        {

            if (_configuration.AutoUpdateCache)
            {
                return fsHealthStateCache.GetRuntimeData<FsDbHealthStateList>(config.ConfigId() + ".AllHealthState")??
                    _sqLiteCache.GetLast<FsDbHealthStateList>(
                    config.ConfigId() + ".AllHealthState"
                    );

                //return _cacheData.GetOrSetRuntimeData(() => GetNagiosFsDbHealthStateList(config),
                //    config.ConfigId() + ".AllHealthState");
            }
            return fsHealthStateCache.GetOrUpdateRuntimeData(() => GetNagiosFsDbHealthStateList(config),
                config.ConfigId() + ".AllHealthState");
        }

        private FsDbHealthStateList GetNagiosHealthStateFromSqLite(NagiosConnectorConfiguration config)
        {
           
            if (_configuration.AutoUpdateCache)
            {
                Logger.Debug("GetNagiosHealthStateFromSqLite: GetLast");
                return _sqLiteCache.GetLast(() => { return UpdateNagiosHealthStateSqLite(config); }
                    , config.ConfigId() + ".AllHealthState"
                    ) ?? new FsDbHealthStateList();
            }

            return UpdateNagiosHealthStateSqLite(config);
        }

        private FsDbHealthStateList UpdateNagiosHealthStateSqLite(NagiosConnectorConfiguration config)
        {
            if (_configuration.UseSqLiteCache)
            {
                return _sqLiteCache.GetOrSet(() =>
                {
                    return GetNagiosFsDbHealthStateList(config);
                }
                    , config.ConfigId() + ".AllHealthState"
                    , config.CacheRepoTime()
                    );
            }
            return GetNagiosFsDbHealthStateList(config);
        }
        
        public FsDbHealthStateList GetNagiosFsDbHealthStateList(NagiosConnectorConfiguration config)
        {
            var lastData = new FsDbHealthStateList();
            if (!config.IsComplete())
            {
                Logger.Info("GetNagiosFsDbHealthStateList: Config not Complete:" + config.ConfigId());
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
                if (_nagiosHealthRunning.ContainsKey(config.ConfigId()) || config.CacheStatusTime > DateTime.Now)
                {
                    Logger.Debug($"GetNagiosFsDbHealthStateList: return from Runtime. CacheTime:{config.CacheStatusTime}");
                    //already running return runtime data. or in cachetime.
                    //var data = _cacheData.GetRuntimeData<FsDbHealthStateList>(config.ConfigId() + ".AllHealthState")??
                    var data =  _sqLiteCache.GetLast(() => new FsDbHealthStateList(),
                    config.ConfigId() + ".AllHealthState"
                    );

                    Logger.Debug($"GetNagiosFsDbHealthStateList - GetlastData: {config.ConfigId()}: {data?.Count} ");
                    return data;
                }
            }
            catch (Exception exp)
            {
                Logger.Error($"GetNagiosFsDbHealthStateList: GetRuntimeData Error?", exp);
                lastData = _sqLiteCache.GetLast(() => new FsDbHealthStateList(),
                    config.ConfigId() + ".AllHealthState"
                    );
                Logger.Info($"GetNagiosFsDbHealthStateList: No Data Get from sqLite. #{lastData?.Count}");
                return lastData;
            }

            //Logger.Debug(
            //   $"UpdateNagiosHealthStateSqLite: Update: {config.ConfigId + "UpdateNagiosHealthStateSqLite"}");
            try
            {

                _nagiosHealthRunning.TryAdd(config.ConfigId(), true);
                var nagiosConfig = config.ToNagiosConfiguration();
                using (var repo = new NagiosRepository(nagiosConfig))
                {
                    //get Default Filter

                    config.CacheStatusTime = DateTime.Now.Add(nagiosConfig.CacheDatabaseTime);
                    var filters = new List<NagiosServiceStateFilter>();

                    var repoData = repo.GetAllServiceData;

                    var fsData = repoData?.ToFsDbHealthStateList(nagiosConfig).FillExtraData(GetAllExtraDataList());

                    config.LastUpdateTime = DateTime.Now;

                    if (fsData != null && fsData.Any())
                    {
                        config.NumberOfStatus = fsData.Count;
                        config.LastStatusTime = fsData.Max(m => m.ModificationTime);
                        config.NumberOfRetry = 0;
                        config.CanConnect = true;
                        config.StatusOperationMessage = repo.RepoOperationStatus.Message
                            + $"Cache Until: {config.CacheStatusTime.ToString("MM/dd HH:mm:ss")}\n";
                        config.ExceptionMessage =
                            repo.RepoOperationStatus.ExceptionMessage.Add(
                                repo.RepoOperationStatus.ExceptionInnerMessage);
                        _webAppRepo.UpdateAllConfigurationInMemory(config);

                        Logger.Debug(
                            $"UpdateNagiosHealthStateSqLite: {config.ConfigId()} Return {fsData.Count} cacheUntil: {config.CacheStatusTime}");
                        repo.Dispose();
                        return fsData;
                    }
                    config.CacheStatusTime = DateTime.Now.AddSeconds(20);
                    config.NumberOfStatus = 0;
                    config.StatusOperationMessage = "No Data Return.";
                    config.NumberOfRetry++;
                    Logger.Warn("GetNagiosFsDbHealthStateList: no data:" + config.ConfigId());
                    config.StatusOperationMessage = repo.RepoOperationStatus.Message;
                    config.ExceptionMessage =
                        repo.RepoOperationStatus.ExceptionMessage.Add(repo.RepoOperationStatus.ExceptionInnerMessage);
                    Logger.Debug(
                        $"GetNagiosFsDbHealthStateList: From {config.ConfigId()}: # {fsData?.Count} Memory Cache Until: {config.CacheStatusTime}");

                    Logger.Warn($"GetNagiosFsDbHealthStateList: Repo State: {repo.RepoOperationStatus.ToJson()}");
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

                Logger.Error("GetNagiosFsDbHealthStateList: Error." + config.ConfigId(), exp);
            }
            finally
            {
                bool running;
                _nagiosHealthRunning.TryRemove(config.ConfigId(), out running);
            }
            _webAppRepo.UpdateAllConfigurationInMemory(config);
            lastData = _sqLiteCache.GetLast(() => new FsDbHealthStateList(),
               config.ConfigId() + ".AllHealthstate"
               );
            Logger.Info($"GetNagiosFsDbHealthStateList: No Data Get from sqLite. #{lastData?.Count}");
            return lastData;
        }

        public async Task UpdateAllNagiosHealthStateAsync()
        {
            if (!_webAppRepo.FsModules
                     .Exists(w => w.ModuleName == _webAppRepo.NagiosModule && w.IsEnabled))
                return;
            var allConnectors = _webAppRepo
                .GetAllNagiosConfigsInMemory()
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
                c => {
                    var returnData = GetNagiosFsDbHealthStateList(c);
                    if (returnData != null && returnData.Any())
                    {
                        fsHealthStateCache.GetOrUpdateRuntimeData(() => returnData,
                             c.ConfigId() + ".AllHealthState");

                        SaveFsDbHealthStateSqLite(
                             c.ConfigId(),
                             c.CacheRepoTime(),
                             returnData);
                    }
                }));
            }
            catch (Exception exp)
            {
                Logger.Error("UpdateAllNagiosHealthStateAsync: Error", exp);
            }
           
        }
    }
}