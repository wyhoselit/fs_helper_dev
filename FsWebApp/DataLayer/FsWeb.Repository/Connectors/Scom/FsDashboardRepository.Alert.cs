using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsDashboard.Model;
using FsWeb.Models;
using FsWeb.Repository.Connectors.Scom.Helpers;
using FsWeb.Repository.Scom.Helpers;
using FSHelper.Scom.Repository;

namespace FsWeb.Repository
{
    public partial class FsDashboardRepository
    {
        public async Task<FsDbAlertList> GetAllScomAlertAsync()
        {
            //var dataList = new FsDbAlertList();
            var resultBag = new ConcurrentBag<FsDbAlert>();
            var allConnectors = _webAppRepo
                .GetAllScomConnectorConfigurationsInMemory()
                .Where(w => w.Active
                            && w.CollectAlert
                )
                .ToList();
            try
            {
                await Task.Run(() => Parallel.ForEach(allConnectors,
                //new ParallelOptions {MaxDegreeOfParallelism = MaxParallel},
                c =>
                {
                    var data = GetScomAlertFromSqLite(c);
                    data.AsParallel().ForAll(i => resultBag.Add(i));
                    //lock (dataList)
                    //{
                    //    if (data != null)
                    //        dataList.AddRange(data);
                    //}
                }));

            }
            catch (Exception exp)
            {
                Logger.Error("GetAllScomAlertAsync: Error", exp);
            }

            //return dataList;
            return new FsDbAlertList(resultBag.ToList());
        }

        private FsDbAlertList GetScomAlertFromSqLite(ScomConnectorConfiguration config)
        {
            var data = new FsDbAlertList();
            if (!config.IsComplete)
            {
                Logger.Info("GetScomAlertFromSqLite: Config not Complete:" + config.ConfigId());
                config.NumberOfAlert = 0;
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
                Logger.Debug("GetScomAlertFromSqLite: GetLast");
                var cacheData = _sqLiteCache.GetLast(() => { return UpdateScomAlertSqLite(config); }
                    , config.ConfigId() + "+GetScomAlertFromSqLite"
                    );
                return cacheData ?? data;
            }

            return UpdateScomAlertSqLite(config);
        }

        private FsDbAlertList UpdateScomAlertSqLite(ScomConnectorConfiguration config)
        {
            return _sqLiteCache.GetOrSet(() =>
            {
                //Logger.Debug($"UpdateScomHealthStateSqLite: Update: {config.ConfigId() + "UpdateScomHealthStateSqLite"}");
                try
                {
                    var scomConfig = config.ToScomConfiguration();
                    using (var repo = new ScomRepository(scomConfig))
                    {
                        //get Default Filter
                        //var filters = new List<ScomAlertDataFilter>();

                        config.CacheAlertTime = DateTime.Now.Add(scomConfig.CacheDatabaseTime);

                        var repoData = repo.GetAllAlertDataViewsFromDbAsync().Result;

                        var fsData = repoData?.ToFsDbAlertList(scomConfig);

                        config.LastUpdateTime = DateTime.Now;

                        if (fsData != null && fsData.Any())
                        {
                            config.NumberOfAlert = fsData.Count;
                            config.LastStatusTime = fsData.Max(m => m.ModificationTime);
                            config.NumberOfRetry = 0;
                            config.CanConnect = true;
                            config.Message = repo.RepoOperationStatus.Message
                            + $"Cache Until: {config.CacheAlertTime.ToString("MM/dd HH:mm:ss")}\n";
                            config.ExceptionMessage =
                                repo.RepoOperationStatus.ExceptionMessage.Add(
                                    repo.RepoOperationStatus.ExceptionInnerMessage);
                            _webAppRepo.UpdateAllConfigurationInMemory(config);
                            Logger.Debug(
                                $"UpdateScomAlertSqLite: {config.ConfigId()} Return {fsData.Count} cacheUntil: {config.CacheStatusTime}");
                            repo.Dispose();
                            return fsData;
                        }
                        config.NumberOfAlert = 0;
                        config.Message = "Alert: No Data Return.";
                        config.NumberOfRetry++;
                        Logger.Warn("UpdateScomAlertSqLite: no data:" + config.ConfigId());
                        config.Message = repo.RepoOperationStatus.Message;
                        config.ExceptionMessage =
                            repo.RepoOperationStatus.ExceptionMessage.Add(repo.RepoOperationStatus.ExceptionInnerMessage);
                        Logger.Debug(
                            $"UpdateScomAlertSqLite: From {config.ConfigId()}: # {fsData?.Count} Memory Cache Until: {config.CacheStatusTime}");

                        Logger.Warn($"UpdateScomAlertSqLite: Repo State: {repo.RepoOperationStatus.ToJson()}");
                        repo.Dispose();
                    }
                }
                catch (Exception exp)
                {
                    config.LastUpdateTime = DateTime.Now;
                    config.NumberOfAlert = 0;
                    config.CanConnect = false;
                    config.NumberOfRetry++;
                    config.Message = "Exception: " + exp.Message;
                    config.ExceptionMessage = exp.InnerException?.Message;

                    Logger.Error("UpdateScomAlertSqLite: Error." + config.ConfigId(), exp);
                }
                _webAppRepo.UpdateAllConfigurationInMemory(config);
                return null;
            }
                , config.ConfigId() + "+GetScomAlertFromSqLite"
                , config.CacheRepoTime()
                );
        }

        public async Task UpdateAllScomAlertAsync()
        {
            if (!_webAppRepo.FsModules
                     .Exists(w => w.ModuleName == _webAppRepo.ScomModule && w.IsEnabled))
                return;
            var allConnectors = _webAppRepo
                .GetAllScomConnectorConfigurationsInMemory()
                .Where(w => w.Active
                            && w.CollectAlert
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
               c => { UpdateScomAlertSqLite(c); }));
            }
            catch (Exception exp)
            {
                Logger.Error("UpdateAllScomAlertAsync: Error", exp);
            }
           
        }
    }
}