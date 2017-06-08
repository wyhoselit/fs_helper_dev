using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsDashboard.Model.ViewModel;

namespace FsWeb.Status.Engine
{
    public partial class WebAppHelper
    {
        private readonly ConcurrentDictionary<string, StatusUrlFormat> _fsWebUpdateList =
            new ConcurrentDictionary<string, StatusUrlFormat>(StringComparer.Ordinal);

        private readonly ConcurrentDictionary<string, bool> _fsWebRunningList =
            new ConcurrentDictionary<string, bool>();

        public void CacheUrlClean()
        {
            _fsWebUpdateList.Clear();
        }

        public void CacheUrl(string[] cacheIds)
        {
            foreach (var id in cacheIds)
            {
                CacheUrl(id);
            }
        }

        public void CacheUrl(string cacheId)
        {
            var statusUrl = new StatusUrlFormat(_baseUrl, cacheId.Trim());
            if (_fsWebUpdateList.ContainsKey(statusUrl.GetRequestId()))
            {
                return; //already in update list;
            }
            _fsWebUpdateList[statusUrl.GetRequestId()] = statusUrl;
        }

        public void UpdateCache()
        {
            UpdateCache(_fsWebUpdateList);
        }

        public void UpdateCache(ConcurrentDictionary<string, StatusUrlFormat>  fsWebUpdateList)
        {
            if(fsWebUpdateList == null ||  fsWebUpdateList.Count == 0)
            {
                Logger.Debug("UpdateCache: no updatelist");
                return;
            }
            var updateTimer = DateRange.StartFrom(DateTime.Now);
            //Logger.Debug($"UpdateCache: Call");
            //call fswebapp update and update cache.
            //var maxParallel = fsWebUpdateList.Count;
            //using (var semaphore = new SemaphoreSlim(maxParallel))
            //{
                var tasks = fsWebUpdateList.Select(async s =>
                {
                    if (!_fsWebRunningList.ContainsKey(s.Key))
                    {
                        //http://dotnetpattern.com/csharp-concurrentdictionary
                        _fsWebRunningList.TryAdd(s.Key, true);
                        //await semaphore.WaitAsync();

                        try
                        {
                            //Logger.Debug($"UpdateCache: UpdateCache: {s.Key}");
                            
                            var returnValue =
                                await s.Value.GetUrl().GetAsyncOperationStatus(s.Value.GetQuery(), timeoutSec: 400);
                            if (returnValue.Status)
                            {
                                _cacheData.GetOrUpdateRuntimeData(
                                    () => returnValue, s.Key);

                                //FsWebCacheData.AddOrUpdate(s.Key, returnValue, (key,oldValue) => returnValue);
                                Logger.Debug($"UpdateCache: Data Update: {s.Key}: Return - {returnValue.Status}");
                            }
                            else
                            {
                                Logger.Info($"UpdateCache: Problem: {s.Key}:  {returnValue.ToJsonNullIgnore()}");
                            }
                            //var returnValue = _cacheData.Set(
                            //    () => s.Value.GetUrl().GetAsyncOperationStatus(s.Value.GetQuery()).Result,
                            //    s.Key,
                            //    TimeSpan.FromMinutes(WebApiCacheSec),
                            //    traceLog: true
                            //    );
                            //var returnValue = await _cacheData.SetAsync(async
                            //    () => await s.Value.GetUrl().GetAsyncOperationStatus(s.Value.GetQuery()),
                            //    s.Key,
                            //    TimeSpan.FromMinutes(WebApiCacheSec),
                            //    new CancellationToken(),
                            //    traceLog: true
                            //    );
                            //Logger.Debug($"_timer_UpdateCache: {s.Key}: Return - {returnValue.Data}");
                        }
                        finally
                        {
                            bool running;
                            _fsWebRunningList.TryRemove(s.Key, out running);
                            //semaphore.Release();
                        }
                    }
                    else
                    {
                        Logger.Debug(
                            $"UpdateCache: passed: {s.Key} is alreadly running.");
                    }
                });

                Task.WaitAll(tasks.ToArray());
            //}
            updateTimer.End = DateTime.Now;
            Logger.Debug($"UpdateCache: Completed {updateTimer} @# of update: {_fsWebRunningList.Count} @ cache Count: {_cacheData.CacheStatus().Count} ");
        }

    }
}
