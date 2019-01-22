using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsDashboard.Model;
using FsWeb.Models;
using FsWeb.Repository.FsDashboard.ExtraData;
using FsWeb.Repository.Scom.Helpers;
using FSHelper.Repo.SqLite;
using FSHelper.Scom.Model;
using FSHelper.Scom.Repository;

namespace FsWeb.Repository
{
    public partial class FsDashboardRepository
    {
        private readonly ConcurrentDictionary<string, bool> _scomPerfRunning =
            new ConcurrentDictionary<string, bool>();

        private ISqLiteCacheRepository _scomSqliteCache = new SqLiteCacheRepository();
        public async Task<FsDbPerformanceList> GetAllScomPerformanceAsync()
        {
            if (!_webAppRepo.FsModules
                .Exists(w => w.ModuleName == _webAppRepo.ScomModule && w.IsEnabled))
                return new FsDbPerformanceList();
            //var perfList = new FsDbPerformanceList();
            var resultBag = new ConcurrentBag<FsDbPerformance>();
            var allConnectors = _webAppRepo
                .GetAllScomConnectorConfigurationsInMemory()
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
                   var data = GetScomPerformanceFromRuntime(c) ?? new FsDbPerformanceList();
                   data.AsParallel().ForAll(i => resultBag.Add(i));

                   //lock (perfList)
                   //{
                   //    perfList.AddRange(data);
                   //}
               }));

            }
            catch (Exception exp)
            {
                Logger.Error("GetAllScomPerformanceAsync: Error", exp);
            }

            //return perfList;
            return new FsDbPerformanceList(resultBag.ToArray());
        }

        private FsDbPerformanceList GetScomPerformanceFromRuntime(ScomConnectorConfiguration config)
        {
            if (_configuration.AutoUpdateCache)
            {
                return fsPerfCache.GetRuntimeData<FsDbPerformanceList>(config.ConfigId() + ".AllPerformance") ?? _sqLiteCache.GetLast<FsDbPerformanceList>(config.ConfigId() + ".AllPerformance");

                //return _cacheData.GetOrSetRuntimeData(() => GetScomFsDbPerformanceList(config), config.ConfigId() + ".AllPerformance");
            }
            return fsPerfCache.GetOrUpdateRuntimeData(() => GetScomFsDbPerformanceList(config),
                config.ConfigId() + ".AllPerformance");
        }

        private FsDbPerformanceList GetScomPerformanceFromSqLite(ScomConnectorConfiguration config)
        {
            var data = new FsDbPerformanceList();

            if (_configuration.AutoUpdateCache)
            {
                Logger.Debug("GetScomPerformanceFromSqLite: GetLast");
                var cacheData = _sqLiteCache.GetLast(() => { return UpdateScomPerformanceSqLite(config); }
                    , config.ConfigId() + "UpdateScomPerformanceSqLite"
                    );
                return cacheData ?? data;
            }

            return UpdateScomPerformanceSqLite(config);
        }

        public FsDbPerformanceList UpdateScomPerformanceSqLite(ScomConnectorConfiguration config)
        {
            if (_configuration.UseSqLiteCache)
            {
            return _sqLiteCache.GetOrSet(() => { return GetScomFsDbPerformanceList(config); }
                , config.ConfigId() + ".AllPerformance"
                , config.CacheRepoTime()
                ); 
            }
            return GetScomFsDbPerformanceList(config);
        }

        public FsDbPerformanceList SaveScomPerformanceSqLite(ScomConnectorConfiguration config, FsDbPerformanceList data)
        {
            if (_configuration.UseSqLiteCache)
            {
                return _sqLiteCache.GetOrSet(() => data
                , config.ConfigId() + ".AllPerformance"
                , config.CacheRepoTime()
                );
            }
            return data;
        }

        public FsDbPerformanceList GetScomFsDbPerformanceList(ScomConnectorConfiguration config)
        {
            var lastData = new FsDbPerformanceList();
            if (!config.IsComplete)
            {
                Logger.Info("GetScomFsDbPerformanceList: Config not Complete:" + config.ConfigId());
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
                if (_scomPerfRunning.ContainsKey(config.ConfigId()) ||
                    config.CachePerformanceTime > DateTime.Now)
                {
                    //Logger.Debug($"GetNetiqFsDbPerformanceList: return from Runtime. CacheTime:{config.CachePerformanceTime}");
                    //already running return runtime data. or in cachetime.
                    //var data = _cacheData.GetRuntimeData<FsDbPerformanceList>(config.ConfigId() + ".AllPerformance")??
                        var data = _sqLiteCache.GetLast(() =>
                    new FsDbPerformanceList()
                    , config.ConfigId() + ".AllPerformance"
                    //, config.CacheRepoTime()
                    ); ;

                    Logger.Debug($"GetScomFsDbPerformanceList - GetLastdata: {config.ConfigId()}: {data?.Count} ");
                    return data;
                }
            }
            catch (Exception exp)
            {
                Logger.Error($"GetScomFsDbPerformanceList: GetRuntimeData Error?", exp);
                lastData = _sqLiteCache.GetLast(() =>
                    new FsDbPerformanceList()
                    , config.ConfigId() + ".AllPerformance"
                    //, config.CacheRepoTime()
                    );

                Logger.Info($"GetScomFsDbPerformanceList: No Data Get from sqLite. #{lastData?.Count}");
                return lastData;
            }


            //Logger.Debug($"UpdateScomPerformanceSqLite: Update: {config.ConfigId() + "UpdateScomPerformanceSqLite"}");
            try
            {
                _scomPerfRunning.TryAdd(config.ConfigId(), true);
                var scomConfig = config.ToScomConfiguration();
                using (var repo = new ScomRepository(scomConfig))
                {
                    //get Default Filter

                    config.CachePerformanceTime = DateTime.Now.Add(scomConfig.CacheDatabaseTime);

                    var filters = new List<ScomPerformanceDataFilter>();

                    var repoData = repo.GetPerformanceDataViewsAsync(filters).Result;
                    var scomData = repoData?.ToFsDbPerformanceList(scomConfig).FillExtraData(GetAllExtraDataList());

                    config.LastUpdateTime = DateTime.Now;

                    if (scomData.IsNotNull() && scomData.Any())
                    {
                        config.NumberOfPerformance = scomData.Count;
                        config.LastPerformanceTime = scomData.Max(m => m.ModificationTime);
                        config.NumberOfRetry = 0;
                        config.CanConnect = true;
                        config.PerformanceOperationMessage = repo.RepoOperationStatus.Message
                            + $"Cache Until: {config.CachePerformanceTime.ToString("MM/dd HH:mm:ss")}\n";
                        config.ExceptionMessage =
                            repo.RepoOperationStatus.ExceptionMessage.Add(
                                repo.RepoOperationStatus.ExceptionInnerMessage);
                        _webAppRepo.UpdateAllConfigurationInMemory(config);
                        Logger.Debug(
                            $"GetScomFsDbPerformanceList: {config.ConfigId()} Return {scomData?.Count} cacheUntil: {config.CachePerformanceTime}");
                        repo.Dispose();
                        return scomData;
                    }

                    config.CachePerformanceTime = DateTime.Now.AddSeconds(20);
                    config.NumberOfPerformance = 0;
                    config.PerformanceOperationMessage = "Performance: No Data Return.";
                    config.NumberOfRetry++;
                    Logger.Warn("GetScomFsDbPerformanceList: no data:" + config.ConfigId());
                    Logger.Warn($"GetScomFsDbPerformanceList: Repo State: {repo.RepoOperationStatus.ToJson()}");
                    config.PerformanceOperationMessage = repo.RepoOperationStatus.Message;
                    config.ExceptionMessage =
                        repo.RepoOperationStatus.ExceptionMessage.Add(repo.RepoOperationStatus.ExceptionInnerMessage);
                    Logger.Debug(
                        $"GetScomFsDbPerformanceList: From {config.ConfigId()}: # {scomData?.Count} Memory Cache Until: {config.CacheStatusTime}");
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
                //System.NullReferenceException: Object reference not set to an instance of an object.
                //at FsWeb.Repository.FsDashboardRepository.<> c__DisplayClass77_0.< UpdateScomPerformanceSqLite > b__0()
                //             System.NullReferenceException: ¨Ã¥¼±Nª«¥ó°Ñ¦Ò³]©w¬°ª«¥óªº°õ¦æ­ÓÅé¡C
                //©ó FsWeb.Repository.FsDashboardRepository.<> c__DisplayClass77_0.< UpdateScomPerformanceSqLite > b__0()

                Logger.Error("GetScomFsDbPerformanceList: Error." + config.ConfigId(), exp);
            }
            finally
            {
                bool running;
                _scomPerfRunning.TryRemove(config.ConfigId(), out running);
            }
            _webAppRepo.UpdateAllConfigurationInMemory(config);

            // get from sqlite;
            lastData = _sqLiteCache.GetLast(() => new FsDbPerformanceList()
                , config.ConfigId() + ".AllPerformance"
                //, config.CacheRepoTime()
                );

            Logger.Info($"GetScomFsDbPerformanceList: No Data Get from sqLite. #{lastData?.Count}");
            return lastData;
        }

        public async Task UpdateAllScomPerformanceAsync()
        {
            if (!_webAppRepo.FsModules
                     .Exists(w => w.ModuleName == _webAppRepo.ScomModule && w.IsEnabled))
                return;
            var allConnectors = _webAppRepo
                .GetAllScomConnectorConfigurationsInMemory()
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
                    var returnData = GetScomFsDbPerformanceList(c);
                    if (returnData != null && returnData.Any())
                    {
                        fsPerfCache.GetOrUpdateRuntimeData(() => returnData,
                            c.ConfigId() + ".AllPerformance");
                        //save it to sqlite.
                        SaveScomPerformanceSqLite(c, returnData);
                    }
                }));
            }
            catch (Exception exp)
            {
                Logger.Error("UpdateAllScomPerformanceAsync Error", exp);
            }
            
        }
    }
}