using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsDashboard.Model;
using FsWeb.Models;
using FsWeb.Repository.Scom.Helpers;
using FSHelper.Scom.Model;
using FSHelper.Scom.Repository;

namespace FsWeb.Repository
{
    public partial class FsDashboardRepository
    {
        public async Task<FsDbPerformanceList> GetAllScomPerformanceAsync()
        {
            var perfList = new FsDbPerformanceList();
            var allConnectors = _webAppRepo
                .GetAllScomConnectorConfigurations()
                .Where(w => w.Active
                            && w.CollectPerformance
                )
                .ToList();
            await Task.Run(() => Parallel.ForEach(allConnectors,
                new ParallelOptions {MaxDegreeOfParallelism = MaxParallel},
                c =>
                {
                    var data = GetScomPerformanceFromSqLite(c);
                    lock (perfList)
                    {
                        perfList.AddRange(data);
                    }
                }));

            return perfList;
        }

        private FsDbPerformanceList GetScomPerformanceFromSqLite(ScomConnectorConfiguration config)
        {
            var data = new FsDbPerformanceList();
            if (!config.IsComplete)
            {
                Logger.Info("GetScomPerformanceFromSqLite: Config not Complete:" + config.ConfigId());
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
            return _sqLiteCache.GetOrSet(() =>
            {
                //Logger.Debug($"UpdateScomPerformanceSqLite: Update: {config.ConfigId() + "UpdateScomPerformanceSqLite"}");
                try
                {
                    var scomConfig = config.ToScomConfiguration();
                    using (var repo = new ScomRepository(scomConfig))
                    {
                        //get Default Filter
                        var filters = new List<ScomPerformanceDataFilter>();

                        var repoData = AsyncHelper.RunSync(() => repo.GetPerformanceDataViewsAsync(filters));
                        var scomData = repoData?.ToFsDbPerformanceList(scomConfig);

                        config.CachePerformanceTime = DateTime.Now.Add(scomConfig.CacheDatabaseTime);
                        config.LastUpdateTime = DateTime.Now;

                        if (scomData.IsNotNull() && scomData.Any())
                        {
                            config.NumberOfPerformance = scomData.Count;
                            config.LastPerformanceTime = scomData.Max(m => m.ModificationTime);
                            config.NumberOfRetry = 0;
                            config.CanConnect = true;
                            config.Message = repo.RepoOperationStatus.Message;
                            config.ExceptionMessage =
                                repo.RepoOperationStatus.ExceptionMessage.Add(
                                    repo.RepoOperationStatus.ExceptionInnerMessage);
                            _webAppRepo.UpdateAllConfigurationInMemory(config);
                            Logger.Debug(
                                $"UpdateScomPerformanceSqLite: {config.ConfigId()} Return {scomData?.Count} cacheUntil: {config.CachePerformanceTime}");
                            return scomData;
                        }
                        config.NumberOfPerformance = 0;
                        config.Message = "Performance: No Data Return.";
                        config.NumberOfRetry++;
                        Logger.Warn("UpdateScomPerformanceSqLite: no data:" + config.ConfigId());
                        Logger.Warn($"UpdateScomPerformanceSqLite: Repo State: {repo.RepoOperationStatus.ToJson()}");
                        config.Message = repo.RepoOperationStatus.Message;
                        config.ExceptionMessage =
                            repo.RepoOperationStatus.ExceptionMessage.Add(repo.RepoOperationStatus.ExceptionInnerMessage);
                        Logger.Debug(
                            $"UpdateScomPerformanceSqLite: From {config.ConfigId()}: # {scomData?.Count} Memory Cache Until: {config.CacheStatusTime}");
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
                    //System.NullReferenceException: Object reference not set to an instance of an object.
                    //at FsWeb.Repository.FsDashboardRepository.<> c__DisplayClass77_0.< UpdateScomPerformanceSqLite > b__0()
                    //             System.NullReferenceException: ¨Ã¥¼±Nª«¥ó°Ñ¦Ò³]©w¬°ª«¥óªº°õ¦æ­ÓÅé¡C
                    //©ó FsWeb.Repository.FsDashboardRepository.<> c__DisplayClass77_0.< UpdateScomPerformanceSqLite > b__0()

                    Logger.Error("UpdateScomPerformanceSqLite: Error." + config.ConfigId(), exp);
                }
                _webAppRepo.UpdateAllConfigurationInMemory(config);
                return null;
            }
                , config.ConfigId() + "UpdateScomPerformanceSqLite"
                , config.CacheRepoTime()
                );
        }

        public async Task UpdateAllScomPerformanceAsync()
        {
            var allConnectors = _webAppRepo
                .GetAllScomConnectorConfigurations()
                .Where(w => w.Active
                            && w.CollectPerformance
                            && (
                                w.NumberOfRetry < 30
                                || DateTime.Now.Subtract(w.LastUpdateTime).TotalMinutes >= 5 //wait 5min and try again
                                )
                )
                .ToList();
            await Task.Run(() => Parallel.ForEach(allConnectors,
                new ParallelOptions { MaxDegreeOfParallelism = MaxParallel },
                c => { UpdateScomPerformanceSqLite(c); }));
        }
    }
}