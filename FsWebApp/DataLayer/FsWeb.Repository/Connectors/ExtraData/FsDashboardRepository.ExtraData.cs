using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsHelper.ExtraData.Model;
using FsHelper.ExtraData.Repository;
using FsWeb.Models;

namespace FsWeb.Repository
{
    public partial class FsDashboardRepository
    {
        private static readonly ICache fsExtraDataCache = new InMemoryCache("FsExtraDataCache");
        private static readonly string extraDataMemoryKey = ".AllExtraData";

        private readonly ConcurrentDictionary<string, bool> _extraDataRunning =
            new ConcurrentDictionary<string, bool>();


        public List<CacheInformation> GetExtraDataCacheStatus()
        {
            //return _dashboardEngine.GetCacheStatus();
            var cacheInfo = new List<CacheInformation>();
            
            cacheInfo.AddRange(
                fsExtraDataCache.CacheStatus()
                );
            return cacheInfo.OrderBy(o => o.DataId).ToList();
        }

        public List<CacheInformation> CleanExtraDataCache()
        {
            fsExtraDataCache.CleanCache();
            _webAppRepo
                .GetAllExtraDataConfiguations()
                .Where(w => w.Active
                           )
                .ToList()
                .ForEach(i =>
                {
                    i.CacheDataTime = DateTime.MinValue;
                    _webAppRepo.UpdateAllConfigurationInMemory(i);
                });
            //reset cache
            return GetExtraDataCacheStatus();
        }

        public ExtraDataList GetAllExtraDataList()
        {
            return GetAllExtraDataAsync().Result;
        }

        public async Task<ExtraDataList> GetAllExtraDataAsync()
        {
            return await GetAllExtraDataAsync(new CancellationToken());
        }

        private async Task<ExtraDataList> GetAllExtraDataAsync(CancellationToken ct)
        {
            var resultBag = new ConcurrentBag<ExtraDataFormat>();
            try
            {
                var allConnectors = _webAppRepo.GetAllExtraDataConfiguations()
                    .Where(w => w.Active)
                    .ToList();
                try
                {
                    await Task.Run(() => Parallel.ForEach(
                        allConnectors, c =>
                        {
                            var data = GetExtraDataListFromRuntime(c) ?? new ExtraDataList();
                            data.AsParallel().ForAll(i => resultBag.Add(i));
                        }
                        ), ct);
                }
                catch (Exception exp)
                {
                    Logger.Error($"GetAllExtraDataAsync: error", exp);
                }
                return new ExtraDataList(resultBag.ToList());
            }
            catch (Exception exp)
            {
                Logger.Error("GetAllExtraDataAsync: error", exp);
            }
            return new ExtraDataList();
        }

        public ExtraDataList GetExtraDataListFromRuntime(GeneralConnectorConfiguation config)
        {
            if (_configuration.AutoUpdateCache)
            {
                return fsExtraDataCache.GetRuntimeData<ExtraDataList>(config.ConfigId() + extraDataMemoryKey) ??
                       _sqLiteCache.GetLast<ExtraDataList>(config.ConfigId() + extraDataMemoryKey);
            }
            return fsExtraDataCache.GetOrUpdateRuntimeData(() => GetExtraDataList(config),
                config.ConfigId() + extraDataMemoryKey);
        }

        public ExtraDataList GetExtraDataList(GeneralConnectorConfiguation config)
        {
            var lastData = new ExtraDataList();
            try
            {
                if (_extraDataRunning.ContainsKey(config.ConfigId()) || config.CacheDataTime > DateTime.Now)
                {
                    Logger.Debug($"GetExtraDataList: return from runtime. CacheTime:{config.CacheDataTime}");
                    var data = fsExtraDataCache.GetRuntimeData<ExtraDataList>(config.ConfigId() + extraDataMemoryKey);
                    Logger.Debug($"GetExtraDataList: GetLastData From runtime {config.ConfigId()} = #{data?.Count}");
                    return data;
                }
            }
            catch (Exception exp)
            {
                Logger.Error($"GetExtraDataList: GetRuntimeData Error?", exp);
                lastData = _sqLiteCache.GetLast(() => new ExtraDataList(), config.ConfigId() + extraDataMemoryKey);
                Logger.Info($"GetExtraDataList: From sqLite. #{lastData?.Count}");
                return lastData;
            }
            try
            {
                _extraDataRunning.TryAdd(config.ConfigId(), true);

                using (var repo = new ExtraDataRepository())
                {
                    repo.AddConfig(config.Config);
                    config.CacheDataTime = DateTime.Now.AddMinutes(config.CacheDataMinute);
                    var repoData = repo.GetExtraAllData();
                    config.LastUpdateTime = DateTime.Now;
                    if (repoData != null && repoData.Any())
                    {
                        config.NumberOfData = repoData.Count;
                        config.LastDataTime = DateTime.Now;
                        config.NumberOfRetry = 0;
                        config.CanConnect = true;
                        config.StatusOperationMessage =
                            $"{repo.RepoOperationStaus.Message} Cache Until: {config.CacheDataTime.ToString("MM/dd HH:mm:ss")}";
                        config.ExceptionMessage =
                            repo.RepoOperationStaus.ExceptionMessage.Add(repo.RepoOperationStaus.ExceptionInnerMessage);
                        _webAppRepo.UpdateAllConfigurationInMemory(config);
                        Logger.Debug(
                            $"GetExtraDataList: {config.ConfigId()} Return #{repoData.Count} CacheUntil: {config.CacheDataTime}");
                        repo.Dispose();
                        return repoData;
                    }
                    config.CacheDataTime = DateTime.Now.AddSeconds(20);
                    config.NumberOfData = 0;
                    config.StatusOperationMessage = $"No Data Return.";
                    config.NumberOfRetry++;
                    Logger.Warn($"GetExtraDataList: no data {config.ConfigId()} Cache Until: {config.CacheDataTime}");
                    config.StatusOperationMessage = repo.RepoOperationStaus.Message;
                    config.ExceptionMessage =
                        repo.RepoOperationStaus.ExceptionMessage.Add(repo.RepoOperationStaus.ExceptionInnerMessage);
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

                Logger.Error($"GetExtraDataList: {config.ConfigId()} Error.", exp);
            }
            finally
            {
                bool running;
                _extraDataRunning.TryRemove(config.ConfigId(), out running);
            }
            _webAppRepo.UpdateAllConfigurationInMemory(config);
            lastData = fsExtraDataCache.GetRuntimeData<ExtraDataList>(config.ConfigId() + extraDataMemoryKey);
            return lastData;
        }

        public async Task UpdateAllExtraDataListAsync()
        {

            var allConnectors =  _webAppRepo
                .GetAllExtraDataConfiguations()
                .Where(w => w.Active
                            && w.CacheDataTime <= DateTime.Now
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
                        var returnData = GetExtraDataList(c);
                        if (returnData != null && returnData.Any())
                        {
                            fsExtraDataCache.GetOrUpdateRuntimeData(() => returnData, c.ConfigId() + extraDataMemoryKey);
                            //save to sqlite??
                            SaveExtraDataListSqLite(c.ConfigId() + extraDataMemoryKey, c.CacheDataMinute, returnData);
                        }
                    }
                    ));
            }
            catch (Exception ex)
            {
                Logger.Error($"UpdateAllExtraDataListAsync: Error", ex);
            }
        }
    }
}