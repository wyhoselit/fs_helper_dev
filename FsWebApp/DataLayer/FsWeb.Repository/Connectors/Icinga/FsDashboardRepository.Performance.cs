using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsDashboard.Model;
using FsWeb.Models;
using FsWeb.Repository.Connectors.Icinga.Helpers;
using FsWeb.Repository.FsDashboard.ExtraData;
using FSHelper.Icinga.Model;
using FSHelper.Icinga.Repository;

namespace FsWeb.Repository
{
    public partial class FsDashboardRepository
    {
        private readonly ConcurrentDictionary<string, bool> _icingaPerfRunning =
            new ConcurrentDictionary<string, bool>();
        public async Task<FsDbPerformanceList> GetAllIcingaPerformanceAsync()
        {
            if (!_webAppRepo.FsModules
                .Exists(w => w.ModuleName == _webAppRepo.IcingaModule && w.IsEnabled))
                return new FsDbPerformanceList();

            //var perfList = new FsDbPerformanceList();
            var perfBag = new ConcurrentBag<FsDbPerformance>();
            var allConnectors = _webAppRepo
                .GetAllIcingaConnectorConfiguations()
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
                    var data = GetIcingaPerformanceFromRuntime(c) ?? new FsDbPerformanceList();
                    data.AsParallel().ForAll(i => perfBag.Add(i));
                    //lock (perfList)
                    //{
                    //    perfList.AddRange(data);
                    //}
                }));

            }
            catch (Exception exp)
            {
                Logger.Error("GetAllIcingaPerformanceAsync: Error", exp);
            }

            //return perfList;
            return new FsDbPerformanceList(perfBag.ToList());
        }

        private FsDbPerformanceList GetIcingaPerformanceFromRuntime(IcingaConnectorConfiguration config)
        {
            if (_configuration.AutoUpdateCache)
            {
                return fsPerfCache.GetRuntimeData<FsDbPerformanceList>(config.ConfigId() + ".AllPerformance") ??
                    _sqLiteCache.GetLast<FsDbPerformanceList>(
                    config.ConfigId() + ".AllPerformance"
                    );

                //return _cacheData.GetOrSetRuntimeData(() => GetIcingaFsDbPerformanceList(config),
                //    config.ConfigId() + ".AllPerformance");
            }
            return fsPerfCache.GetOrUpdateRuntimeData(() => GetIcingaFsDbPerformanceList(config),
                config.ConfigId() + ".AllPerformance");
        }

        //private FsDbPerformanceList GetIcingaPerformanceFromSqLite(IcingaConnectorConfiguration config)
        //{
        //    if (_configuration.AutoUpdateCache)
        //    {
        //        Logger.Debug("GetIcingaPerformanceFromSqLite: GetLast");
        //        return _sqLiteCache.GetLast(() => { return UpdateIcingaPerformanceSqLite(config); }
        //            , config.ConfigId() + ".AllPerformance"
        //            ) ?? new FsDbPerformanceList();
        //    }

        //    return UpdateIcingaPerformanceSqLite(config) ?? new FsDbPerformanceList();
        //}

        //public FsDbPerformanceList UpdateIcingaPerformanceSqLite(IcingaConnectorConfiguration config)
        //{
        //    if (_configuration.UseSqLiteCache)
        //    {

        //        return _sqLiteCache.GetOrSet(() => { return GetIcingaFsDbPerformanceList(config); }
        //            , config.ConfigId() + ".AllPerformance"
        //            , TimeSpan.FromMinutes(config.CacheDatabaseMinute) 
        //            ) ?? new FsDbPerformanceList();
        //    }
        //    return GetIcingaFsDbPerformanceList(config) ?? new FsDbPerformanceList();
        //}

        //public FsDbPerformanceList SaveIcingaPerformanceSqLite(IcingaConnectorConfiguration config,
        //    FsDbPerformanceList data)
        //{
        //    if (_configuration.UseSqLiteCache)
        //    {
        //        return _sqLiteCache.GetOrSet(() => data
        //        , config.ConfigId() + ".AllPerformance"
        //        ,TimeSpan.FromMinutes(config.CacheDatabaseMinute) 
        //        ) ?? new FsDbPerformanceList();
        //    }
        //    return data;
        //}

        public FsDbPerformanceList GetIcingaFsDbPerformanceList(IcingaConnectorConfiguration config)
        {
            var lastData = new FsDbPerformanceList();
            if (!config.IsComplete)
            {
                Logger.Info("GetIcingaFsDbPerformanceList: Config not Complete:" + config.ConfigId());
                config.NumberOfPerformance = 0;
                config.CacheStatusTime = DateTime.Now;
                config.CanConnect = false;
                config.Message = "Config not Complete.";
                config.NumberOfRetry++;
                _webAppRepo.UpdateAllConfigurationInMemory(config.ToGeneralConnectorConfiguation());
                return lastData;
            }

            try
            {
                if (_icingaPerfRunning.ContainsKey(config.ConfigId()) ||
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

                    Logger.Debug($"GetIcingaFsDbPerformanceList - GetLastData: {config.ConfigId()}: {data?.Count} ");
                    return data;
                }
            }
            catch (Exception exp)
            {
                Logger.Error($"GetIcingaFsDbPerformanceList: GetRuntimeData Error?", exp);
                lastData = _sqLiteCache.GetLast(() =>
                    new FsDbPerformanceList()
                    , config.ConfigId() + ".AllPerformance"
                    //, config.CacheRepoTime()
                    );

                Logger.Info($"GetIcingaFsDbPerformanceList: No Data Get from sqLite. #{lastData?.Count}");
                return lastData;
            }
            //Logger.Debug(
            //    $"UpdateIcingaPerformanceSqLite: Update: {config.ConfigId + "UpdateIcingaPerformanceSqLite"}");
            try
            {
                _icingaPerfRunning.TryAdd(config.ConfigId(), true);
                var icingaConfig = config.ToIcingaConfiguration();
                using (var repo = new IcingaRepository(icingaConfig))
                {
                    config.CachePerformanceTime = DateTime.Now.Add(icingaConfig.CacheDatabaseTime);
                    //get Default Filter
                    var filters = new List<IcingaServiceStateFilter>();
                    var defaultFilter = Path.Combine(
                            _webAppRepo.Configuration.WebAppRepositoryDbPath.GetFolder(),
                            "Icinga", "default_perf.json"
                        );


                    //Logger.Debug($"GetIcingaFsDbPerformanceList: defaultFilter={defaultFilter}");
                    if (File.Exists(defaultFilter))
                    {
                        try
                        {
                            var readFilter = defaultFilter
                                            .ReadJsonFile<List<IcingaServiceStateFilter>>();
                            if (readFilter.Any())
                            {
                                filters.AddRange(readFilter);
                            }
                        }
                        catch (Exception exp)
                        {
                            Logger.Warn($"GetIcingaFsDbPerformanceList: {defaultFilter} to json error",exp);
                        }
                    }
                    else
                    {
                        if (!Directory.Exists(defaultFilter.GetFolder()))
                        {
                            Directory.CreateDirectory(defaultFilter.GetFolder());
                        }
                        filters.WriteJsonFile(defaultFilter);
                    }
                    var thisDefaultFilter = Path.Combine(
                           _webAppRepo.Configuration.WebAppRepositoryDbPath.GetFolder(),
                           "Icinga",
                           config.ConfigId() + "_perf.json"
                       );


                    //Logger.Debug($"GetIcingaFsDbPerformanceList: defaultFilter={defaultFilter}");
                    if (File.Exists(thisDefaultFilter))
                    {
                        try
                        {
                            var readFilter = thisDefaultFilter
                                                .ReadJsonFile<List<IcingaServiceStateFilter>>();
                            if (readFilter.Any())
                            {
                                filters.AddRange(readFilter);
                            }
                        }
                        catch (Exception exp)
                        {
                            Logger.Warn($"GetIcingaFsDbPerformanceList: {thisDefaultFilter} to json error", exp);
                        }
                    }
                    var repoData = repo.GetPerformanceRawViews(filters);
                    

                    var fsData = repoData?.ToFsDbPerformanceList(icingaConfig).FillExtraData(GetAllExtraDataList());
                    config.LastUpdateTime = DateTime.Now;

                    if (fsData != null && fsData.Any())
                    {
                        config.NumberOfPerformance = fsData.Count;
                        config.LastPerformanceTime = fsData.Max(m => m.ModificationTime);
                        config.NumberOfRetry = 0;
                        config.CanConnect = true;
                        config.PerformanceOperationMessage = repo.RepoOperationStatus.Message 
                            + $"Cache Until: {config.CachePerformanceTime.ToString("MM/dd HH:mm:ss")}\n";
                        config.ExceptionMessage =
                            repo.RepoOperationStatus.ExceptionMessage.Add(
                                repo.RepoOperationStatus.ExceptionInnerMessage);
                        _webAppRepo.UpdateAllConfigurationInMemory(config.ToGeneralConnectorConfiguation());
                        Logger.Debug(
                            $"GetIcingaFsDbPerformanceList: {config.ConfigId()} Return {fsData.Count} cacheUntil: {config.CachePerformanceTime}");
                        repo.Dispose();
                        return fsData;
                    }

                    config.CachePerformanceTime = DateTime.Now.AddSeconds(20);
                    config.NumberOfPerformance = 0;
                    config.PerformanceOperationMessage = "No Data Return.";
                    config.NumberOfRetry++;
                    Logger.Warn($"GetIcingaFsDbPerformanceList: no data: {config.ConfigId()} \n" +
                                $" {repo.RepoOperationStatus.ToJson()}");
                    config.PerformanceOperationMessage = repo.RepoOperationStatus.Message;
                    config.ExceptionMessage =
                        repo.RepoOperationStatus.ExceptionMessage.Add(repo.RepoOperationStatus.ExceptionInnerMessage);
                    Logger.Debug(
                        $"GetIcingaFsDbPerformanceList: From {config.ConfigId()}: # {fsData?.Count} Memory Cache Until: {config.CacheStatusTime}");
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

                Logger.Error("GetIcingaFsDbPerformanceList: Error." + config.ConfigId(), exp);
            }
            finally
            {
                bool running;
                _icingaPerfRunning.TryRemove(config.ConfigId(), out running);
            }
            _webAppRepo.UpdateAllConfigurationInMemory(config.ToGeneralConnectorConfiguation());

            // get from sqlite;
            lastData = _sqLiteCache.GetLast(() => new FsDbPerformanceList()
                , config.ConfigId() + ".AllPerformance"
                //, config.CacheRepoTime()
                );

            Logger.Info($"GetIcingaFsDbPerformanceList: No Data Get from sqLite. #{lastData?.Count}");
            return lastData;
        }

        public async Task UpdateAllIcingaPerformanceAsync()
        {
            if (!_webAppRepo.FsModules
                     .Exists(w => w.ModuleName == _webAppRepo.IcingaModule && w.IsEnabled))
                return;
            //var perfList = new FsDbPerformanceList();
            var allConnectors = _webAppRepo
                .GetAllIcingaConnectorConfiguations()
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
                    var returnData = GetIcingaFsDbPerformanceList(c);
                   if (returnData != null && returnData.Any())
                   {
                       fsPerfCache.GetOrUpdateRuntimeData(() => returnData,
                           c.ConfigId() + ".AllPerformance");
                        //save it to sqlite.
                        SaveFsDbPerformanceListSqLite(c.ConfigId(),
                          TimeSpan.FromMinutes(c.CacheDatabaseMinute) ,
                           returnData);
                   }
               }));
            }
            catch (Exception exp)
            {
                Logger.Error("UpdateAllIcingaPerformanceAsync: Error", exp);
            }
           
        }
    }
}