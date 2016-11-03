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
            await Task.Run(() => Parallel.ForEach(allConnectors, c =>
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
                return data;
            }
            var fsdbConfig = _webAppRepo.GetFsDashboardConfig();
            var autoUpdateCache = (fsdbConfig.ContainsKey("AutoUpdateCache")
                                   && fsdbConfig["AutoUpdateCache"].Convert<bool>());
            if (autoUpdateCache)
            {
                Logger.Debug("GetScomPerformanceFromSqLite: GetLast");
                var cacheData = _sqLiteCache.GetLast(() => { return UpdateScomPerformance(config); }
                    , config.ConfigId()
                    );
                return cacheData ?? data;
            }

            return UpdateScomPerformance(config);
        }

        public async Task<FsDbPerformanceList> UpdateAllScomPerformanceAsync()
        {
            var perfList = new FsDbPerformanceList();
            var allConnectors = _webAppRepo
                .GetAllScomConnectorConfigurations()
                .Where(w => w.Active
                            && w.CollectHealthState
                            && (
                                w.NumberOfRetry < 30
                                || DateTime.Now.Subtract(w.LastUpdateTime).TotalMinutes >= 5 //wait 5min and try again
                                )
                )
                .ToList();
            await Task.Run(() => Parallel.ForEach(allConnectors, c =>
            {
                var data = UpdateScomPerformance(c);
                lock (perfList)
                {
                    perfList.AddRange(data);
                }
            }));

            return perfList;
        }

        public FsDbPerformanceList UpdateScomPerformance(ScomConnectorConfiguration config)
        {
            return _sqLiteCache.GetOrSet(() =>
            {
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
                            config.Message = "";
                            config.ExceptionMessage = "";
                            _webAppRepo.UpdateAllConfigurationInMemory(config);
                            Logger.Debug(
                                $"UpdateScomPerformance:{config.ConfigId()} Return {scomData.Count} cacheUntil: {config.CachePerformanceTime}");
                            return scomData;
                        }
                        config.NumberOfPerformance = 0;
                        config.Message = "No Data Return.";
                        config.NumberOfRetry++;
                        Logger.Warn("UpdateScomPerformance no data:" + config.ConfigId());
                        Logger.Warn($"UpdateScomPerformance: Repo State: {repo.RepoOperationStatus.ToJson()}");
                        config.Message += repo.RepoOperationStatus.Message;
                        config.ExceptionMessage = repo.RepoOperationStatus.ExceptionMessage;
                        Logger.Debug(
                            $"UpdateScomPerformance From {config.ConfigId()}: # {scomData?.Count} Memory Cache Until: {config.CacheStatusTime}");

                        return scomData;
                    }
                }
                catch (Exception exp)
                {
                    Logger.Error("UpdateScomPerformance: Error", exp);
                    config.LastUpdateTime = DateTime.Now;
                    config.NumberOfStatus = 0;
                    config.CanConnect = false;
                    config.NumberOfRetry++;
                    config.Message += "Exception: " + exp.Message;
                    config.ExceptionMessage += exp.Message;

                    Logger.Error("UpdateScomPerformance Error." + config.ConfigId(), exp);
                }

                return null;
            }
                , config.ConfigId()
                , _configuration.CacheRepoTime
                );
        }
    }
}