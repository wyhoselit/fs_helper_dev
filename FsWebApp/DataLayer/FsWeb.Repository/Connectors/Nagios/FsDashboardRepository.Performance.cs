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

namespace FsWeb.Repository
{
    public partial class FsDashboardRepository
    {
        private readonly ConcurrentDictionary<string, bool> _nagiosPerfRunning =
            new ConcurrentDictionary<string, bool>();

        public async Task<FsDbPerformanceList> GetAllNagiosPerformanceAsync()
        {
            if (!_webAppRepo.FsModules
                .Exists(w => w.ModuleName == _webAppRepo.NagiosModule && w.IsEnabled))
                return new FsDbPerformanceList();
            //var perfList = new FsDbPerformanceList();
            var perfBag = new ConcurrentBag<FsDbPerformance>();
            var allConnectors = _webAppRepo
                .GetAllNagiosConfigsInMemory()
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
                        var data = GetNagiosPerformanceFromRuntime(c) ?? new FsDbPerformanceList();
                        data.AsParallel().ForAll(i => perfBag.Add(i));
                        //lock (perfList)
                        //{
                        //    perfList.AddRange(data);
                        //}
                    }));
            }
            catch (Exception exp)
            {
                Logger.Error("GetAllNagiosPerformanceAsync: Error", exp);
            }

            //return perfList;
            return new FsDbPerformanceList(perfBag.ToList());
        }

        private FsDbPerformanceList GetNagiosPerformanceFromRuntime(NagiosConnectorConfiguration config)
        {
            if (_configuration.AutoUpdateCache)
            {
                return fsPerfCache.GetRuntimeData<FsDbPerformanceList>(config.ConfigId() + ".AllPerformance") ??
                       _sqLiteCache.GetLast<FsDbPerformanceList>(
                           config.ConfigId() + ".AllPerformance"
                           );

                //return _cacheData.GetOrSetRuntimeData(() => GetNagiosFsDbPerformanceList(config),
                //    config.ConfigId() + ".AllPerformance");
            }
            return fsPerfCache.GetOrUpdateRuntimeData(() => GetNagiosFsDbPerformanceList(config),
                config.ConfigId() + ".AllPerformance");
        }

        private FsDbPerformanceList GetNagiosPerformanceFromSqLite(NagiosConnectorConfiguration config)
        {
            if (_configuration.AutoUpdateCache)
            {
                Logger.Debug("GetNagiosPerformanceFromSqLite: GetLast");
                return _sqLiteCache.GetLast(() => { return UpdateNagiosPerformanceSqLite(config); }
                    , config.ConfigId() + ".AllPerformance"
                    ) ?? new FsDbPerformanceList();
            }

            return UpdateNagiosPerformanceSqLite(config) ?? new FsDbPerformanceList();
        }

        public FsDbPerformanceList UpdateNagiosPerformanceSqLite(NagiosConnectorConfiguration config)
        {
            if (_configuration.UseSqLiteCache)
            {
                return _sqLiteCache.GetOrSet(() => { return GetNagiosFsDbPerformanceList(config); }
                    , config.ConfigId() + ".AllPerformance"
                    , config.CacheRepoTime()
                    ) ?? new FsDbPerformanceList();
            }
            return GetNagiosFsDbPerformanceList(config) ?? new FsDbPerformanceList();
        }

        public FsDbPerformanceList SaveNagiosPerformanceSqLite(NagiosConnectorConfiguration config,
            FsDbPerformanceList data)
        {
            if (_configuration.UseSqLiteCache)
            {
                return _sqLiteCache.GetOrSet(() => data
                    , config.ConfigId() + ".AllPerformance"
                    , config.CacheRepoTime()
                    ) ?? new FsDbPerformanceList();
            }
            return data;
        }

        public FsDbPerformanceList GetNagiosFsDbPerformanceList(NagiosConnectorConfiguration config)
        {
            var lastData = new FsDbPerformanceList();
            if (!config.IsComplete())
            {
                Logger.Info("GetNagiosFsDbPerformanceList: Config not Complete:" + config.ConfigId());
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
                if (_nagiosPerfRunning.ContainsKey(config.ConfigId()) ||
                    config.CachePerformanceTime > DateTime.Now)
                {
                    //Logger.Debug($"GetNetiqFsDbPerformanceList: return from Runtime. CacheTime:{config.CachePerformanceTime}");
                    //already running return runtime data. or in cachetime.
                    //var data = _cacheData.GetRuntimeData<FsDbPerformanceList>(config.ConfigId() + ".AllPerformance") ?? 
                    var data = _sqLiteCache.GetLast(() =>
                        new FsDbPerformanceList()
                        , config.ConfigId() + ".AllPerformance"
                        //, config.CacheRepoTime()
                        );

                    Logger.Debug($"GetNagiosFsDbPerformanceList - GetLastData: {config.ConfigId()}: {data?.Count} ");
                    return data;
                }
            }
            catch (Exception exp)
            {
                Logger.Error($"GetNagiosFsDbPerformanceList: GetRuntimeData Error?", exp);
                lastData = _sqLiteCache.GetLast(() =>
                    new FsDbPerformanceList()
                    , config.ConfigId() + ".AllPerformance"
                    //, config.CacheRepoTime()
                    );

                Logger.Info($"GetNagiosFsDbPerformanceList: No Data Get from sqLite. #{lastData?.Count}");
                return lastData;
            }
            //Logger.Debug(
            //    $"UpdateNagiosPerformanceSqLite: Update: {config.ConfigId + "UpdateNagiosPerformanceSqLite"}");
            try
            {
                _nagiosPerfRunning.TryAdd(config.ConfigId(), true);
                var nagiosConfig = config.ToNagiosConfiguration();
                using (var repo = new NagiosRepository(nagiosConfig))
                {
                    config.CachePerformanceTime = DateTime.Now.Add(nagiosConfig.CacheDatabaseTime);
                    //get Default Filter
                    var filters = new List<NagiosServiceStateFilter>();
                    var repoData = repo.GetPerformanceRawViews(filters);

                    var fsData = repoData?.ToFsDbPerformanceList(nagiosConfig).FillExtraData(GetAllExtraDataList());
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
                        Logger.Debug(
                            $"GetNagiosFsDbPerformanceList: {config.ConfigId()} Return {fsData.Count} cacheUntil: {config.CachePerformanceTime}");
                        repo.Dispose();
                        return fsData;
                    }

                    config.CachePerformanceTime = DateTime.Now.AddSeconds(20);
                    config.NumberOfPerformance = 0;
                    config.PerformanceOperationMessage = "No Data Return.";
                    config.NumberOfRetry++;
                    Logger.Warn($"GetNagiosFsDbPerformanceList: no data: {config.ConfigId()} \n" +
                                $" {repo.RepoOperationStatus.ToJson()}");
                    config.PerformanceOperationMessage = repo.RepoOperationStatus.Message;
                    config.ExceptionMessage =
                        repo.RepoOperationStatus.ExceptionMessage.Add(repo.RepoOperationStatus.ExceptionInnerMessage);
                    Logger.Debug(
                        $"GetNagiosFsDbPerformanceList: From {config.ConfigId()}: # {fsData?.Count} Memory Cache Until: {config.CacheStatusTime}");
                    repo.Dispose();
                }
            }
            catch (Exception exp)
            {
                config.LastUpdateTime = DateTime.Now;
                config.NumberOfPerformance = 0;
                config.CanConnect = false;
                config.NumberOfRetry++;
                config.PerformanceOperationMessage = "Exception: " + exp.Message;
                config.ExceptionMessage = exp.InnerException?.Message;

                Logger.Error("GetNagiosFsDbPerformanceList: Error." + config.ConfigId(), exp);
            }
            finally
            {
                bool running;
                _nagiosPerfRunning.TryRemove(config.ConfigId(), out running);
            }
            _webAppRepo.UpdateAllConfigurationInMemory(config);

            // get from sqlite;
            lastData = _sqLiteCache.GetLast(() => new FsDbPerformanceList()
                , config.ConfigId() + ".AllPerformance"
                //, config.CacheRepoTime()
                );

            Logger.Info($"GetNagiosFsDbPerformanceList: No Data Get from sqLite. #{lastData?.Count}");
            return lastData;
        }

        public async Task UpdateAllNagiosPerformanceAsync()
        {
            if (!_webAppRepo.FsModules
                  .Exists(w => w.ModuleName == _webAppRepo.NagiosModule && w.IsEnabled))
                return;
            //var perfList = new FsDbPerformanceList();
            var allConnectors = _webAppRepo
                .GetAllNagiosConfigsInMemory()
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
                        var returnData = GetNagiosFsDbPerformanceList(c);
                        if (returnData != null && returnData.Any())
                        {
                            fsPerfCache.GetOrUpdateRuntimeData(() => returnData,
                                c.ConfigId() + ".AllPerformance");
                            //save it to sqlite.
                            SaveFsDbPerformanceListSqLite(c.ConfigId(),
                                c.CacheRepoTime(),
                                returnData);
                        }
                    }));
            }
            catch (Exception exp)
            {
                Logger.Error("UpdateAllNagiosPerformanceAsync: Error", exp);
            }
        }
    }
}