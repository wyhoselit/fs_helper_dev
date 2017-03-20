using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsDashboard.Model;
using FsWeb.Models;
using FsWeb.Repository.Nagios.Helpers;
using FSHelper.Nagios.Model;
using FSHelper.Nagios.Repository;

namespace FsWeb.Repository
{
    public partial class FsDashboardRepository
    {
        public async Task<FsDbPerformanceList> GetAllNagiosPerformanceAsync()
        {
            var perfList = new FsDbPerformanceList();
            var allConnectors = _webAppRepo
                .GetAllNagiosConfigs()
                .Where(w => w.Active
                            && w.CollectPerformance
                )
                .ToList();
            await Task.Run(() => Parallel.ForEach(allConnectors,
                new ParallelOptions {MaxDegreeOfParallelism = MaxParallel},
                c =>
                {
                    var data = GetNagiosPerformanceFromSqLite(c);
                    lock (perfList)
                    {
                        perfList.AddRange(data);
                    }
                }));

            return perfList;
        }

        private FsDbPerformanceList GetNagiosPerformanceFromSqLite(NagiosConnectorConfiguration config)
        {
            var data = new FsDbPerformanceList();
            if (!config.IsComplete())
            {
                Logger.Info("GetNagiosPerformanceFromSqLite: Config not Complete:" + config.ConfigId);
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
                Logger.Debug("GetNagiosPerformanceFromSqLite: GetLast");
                var cacheData = _sqLiteCache.GetLast(() => { return UpdateNagiosPerformanceSqLite(config); }
                    , config.ConfigId + "UpdateNagiosPerformanceSqLite"
                    );
                return cacheData ?? data;
            }

            return UpdateNagiosPerformanceSqLite(config);
        }

        public FsDbPerformanceList UpdateNagiosPerformanceSqLite(NagiosConnectorConfiguration config)
        {
            return _sqLiteCache.GetOrSet(() =>
            {
                //Logger.Debug(
                //    $"UpdateNagiosPerformanceSqLite: Update: {config.ConfigId + "UpdateNagiosPerformanceSqLite"}");
                try
                {
                    var nagiosConfig = config.ToNagiosConfiguration();
                    using (var repo = new NagiosRepository(nagiosConfig))
                    {
                        //get Default Filter
                        var filters = new List<NagiosServiceStateFilter>();
                        var repoData = repo.GetPerformanceRawViews(filters);

                        var fsData = repoData?.ToFsDbPerformanceList(nagiosConfig);

                        config.CachePerformanceTime = DateTime.Now.Add(nagiosConfig.CacheDatabaseTime);
                        config.LastUpdateTime = DateTime.Now;

                        if (fsData != null && fsData.Any())
                        {
                            config.NumberOfPerformance = fsData.Count;
                            config.LastPerformanceTime = fsData.Max(m => m.ModificationTime);
                            config.NumberOfRetry = 0;
                            config.CanConnect = true;
                            config.Message = repo.RepoOperationStatus.Message;
                            config.ExceptionMessage =
                                repo.RepoOperationStatus.ExceptionMessage.Add(
                                    repo.RepoOperationStatus.ExceptionInnerMessage);
                            _webAppRepo.UpdateAllConfigurationInMemory(config);
                            Logger.Debug(
                                $"UpdateNagiosPerformanceSqLite: {config.ConfigId} Return {fsData.Count} cacheUntil: {config.CachePerformanceTime}");
                            return fsData;
                        }
                        config.NumberOfPerformance = 0;
                        config.Message = "No Data Return.";
                        config.NumberOfRetry++;
                        Logger.Warn($"UpdateNagiosPerformanceSqLite: no data: {config.ConfigId} \n" +
                                    $" {repo.RepoOperationStatus.ToJson()}");
                        config.Message = repo.RepoOperationStatus.Message;
                        config.ExceptionMessage =
                            repo.RepoOperationStatus.ExceptionMessage.Add(repo.RepoOperationStatus.ExceptionInnerMessage);
                        Logger.Debug(
                            $"UpdateNagiosPerformanceSqLite: From {config.ConfigId}: # {fsData?.Count} Memory Cache Until: {config.CacheStatusTime}");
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

                    Logger.Error("UpdateNagiosPerformanceSqLite: Error." + config.ConfigId, exp);
                }
                _webAppRepo.UpdateAllConfigurationInMemory(config);
                return null;
            }
                , config.ConfigId + "UpdateNagiosPerformanceSqLite"
                , config.CacheRepoTime()
                );
        }

        public async Task UpdateAllNagiosPerformanceAsync()
        {
            //var perfList = new FsDbPerformanceList();
            var allConnectors = _webAppRepo
                .GetAllNagiosConfigs()
                .Where(w => w.Active
                            && w.CollectPerformance
                            && (
                                w.NumberOfRetry < 30
                                || DateTime.Now.Subtract(w.LastUpdateTime).TotalMinutes >= 5 //wait 5min and try again
                                )
                )
                .ToList();
            await Task.Run(() => Parallel.ForEach(allConnectors,
                new ParallelOptions {MaxDegreeOfParallelism = MaxParallel},
                c => { UpdateNagiosPerformanceSqLite(c); }));
        }
    }
}