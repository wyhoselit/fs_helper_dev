using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Timers;
using System.Windows;
using System.Windows.Threading;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsDashboard.Model.ViewModel;
using FsWeb.Status.Engine;
using FsWeb.Status.Engine.DataItemDescriptions;
using FsWeb.Status.Provider.DataItems;
using log4net;
using Opc.Ua;
using Status.Common.Diagnostics;
using Status.DataConnector.Common;
using Status.DataConnector.Interfaces;
using Status.Resources.StatusResources;
using Timer = System.Timers.Timer;

namespace FsWeb.Status.Provider
{

    #region

    #endregion

    public class FsWebProvider : DataProviderBase
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        //private bool _updating;

        public static readonly Version Version = typeof (FsWebProvider).Assembly.GetName().Version;
        private static readonly ICache _cacheData = new InMemoryCache(MethodBase.GetCurrentMethod().DeclaringType?.Name ?? "DefaultCache");
        //private static readonly ConcurrentDictionary<string, OperationStatus> _fsWebCacheData =
        //    new ConcurrentDictionary<string, OperationStatus>(StringComparer.Ordinal);

        private readonly List<string> _currentFunc = new List<string>();

        private readonly ConcurrentQueue<DataItemSubscription> _dataItemSubscriptions =
            new ConcurrentQueue<DataItemSubscription>();

        //private static readonly ConcurrentDictionary<string, DataItem> m_cacheMap = new ConcurrentDictionary<string, DataItem>(StringComparer.Ordinal);
        private readonly ConcurrentDictionary<string, StatusUrlFormat> _fsWebUpdateList =
            new ConcurrentDictionary<string, StatusUrlFormat>(StringComparer.Ordinal);

        /// <summary>
        ///     The _lock object.
        /// </summary>
        private readonly object _lockObject = new object();

        private readonly int _maxParallel = Convert.ToInt32(Math.Ceiling((Environment.ProcessorCount*0.75)*1.0));

        /// <summary>
        ///     The _timer.
        /// </summary>
        private readonly Timer _timer = new Timer();

        private readonly Timer _updateCacheTimer = new Timer();
        private bool _forceUpdate;

        /// <summary>
        ///     The _is suspended.
        /// </summary>
        private bool _isSuspended;

        //private DateTime _saveDbTime;
        //private SemaphoreSlim semaphoreSlim = new SemaphoreSlim(1);

        private FolderItemDescription _rootFolder;
        private uint _updateRate = 10;
        private uint _webApiCacheSec = 19;
        private string _webApiUrl;
        //https://msdn.microsoft.com/en-us/library/dd537607(v=vs.110).aspx
        //http://stackoverflow.com/questions/15067865/how-to-use-the-cancellationtoken-property
        //private CancellationToken cancelToken = new CancellationToken();
        // Create the token source.
        private CancellationTokenSource cts = new CancellationTokenSource();
        // worker thread
        /// <summary>
        ///     The m_ worker thread.
        /// </summary>
        private Thread m_WorkerThread;

        //https://binary-studio.com/2015/10/23/task-cancellation-in-c-and-things-you-should-know-about-it/
        private WebAppHelper webAppHelper;

        /// <summary>
        ///     The _root folder.
        /// </summary>
        //private FolderItemDescription _rootFolder;
        public FsWebProvider()
        {
            Logger.Info("FsWeb Provider Version: " + Version);
            //read config.
            try
            {
                _webApiUrl = WebAppHelper.GetWebUrlFromRegistry();
                webAppHelper = new WebAppHelper(_webApiUrl, (int) _webApiCacheSec, _cacheData)
                {
                    ForceUpdate = _forceUpdate,
                    IsUseCachedData = true
                    //,FsWebCacheData = _fsWebCacheData
                };

                Logger.Info($"FsWebProvider Init: {webAppHelper.ToJson()}");
            }
            catch (Exception exp)
            {
                Logger.Info("Init Error", exp);
            }

            Logger.Debug($"FsWebProvider:  maxParallel: {_maxParallel}");

            PropertyChanged += FsWebProvider_PropertyChanged;
            _timer.Elapsed += _timer_Elapsed;
            _updateCacheTimer.Elapsed += _timer_UpdateCache;
        }

        public uint WebApiCacheSec
        {
            get { return _webApiCacheSec; }
            set
            {
                if (value > 0)
                {
                    webAppHelper.CacheTime = TimeSpan.FromSeconds(_webApiCacheSec);
                    SetPropertyField("WebApiCacheSec", ref _webApiCacheSec, value);
                }
                else
                {
                    throw SResult.Create(
                        StatusCodes.BadInvalidArgument,
                        "Cache sec must greater than 0.",
                        value).Exception;
                }
            }
        }

        public uint UpdateRate
        {
            get { return _updateRate; }
            set
            {
                if (value > 0)
                {
                    SetPropertyField("UpdateRate", ref _updateRate, value);
                }
                else
                {
                    throw SResult.Create(
                        StatusCodes.BadInvalidArgument,
                        StatusStrings.UPDATERATE_SHOULD_BE_GREATER_THAN_ZERO,
                        value).Exception;
                }
            }
        }

        public string WebApiUrl
        {
            get { return _webApiUrl; }
            set
            {
                webAppHelper.BaseUrl = value;
                SetPropertyField("WebApiUrl", ref _webApiUrl, value);
            }
        }

        public bool ForceUpdate
        {
            get { return _forceUpdate; }
            set
            {
                webAppHelper.ForceUpdate = value;
                SetPropertyField("ForceUpdate", ref _forceUpdate, value);
            }
        }

        private void FsWebProvider_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            //webAppHelper = new WebAppHelper(_webApiUrl, (int) _webApiCacheSec);
            //webAppHelper.ForceUpdate = _forceUpdate;
            //Logger.Debug($"FsWebProvider_PropertyChanged: {webAppHelper.ToJson()}");
            //OnPropertyChanged(e.PropertyName);
        }

        private void _timer_UpdateCache(object sender, ElapsedEventArgs e)
        {
            if (_isSuspended)
            {
                Logger.Debug($"_timer_UpdateCache: Suspended. no need to Update.");
                return;
            }
            //webAppHelper.UpdateCache(_fsWebUpdateList);
            webAppHelper.UpdateCache();

            //Logger.Info($"_timer_UpdateCache: Completed {updateTimer} @ cache List: {_fsWebCacheData.Keys.ToJson()} ");
        }

        private void _timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            if (!_currentFunc.Exists(w => w == Id))
            {
                var updateTimer = DateRange.StartFrom(DateTime.Now);

                try
                {
                    if (_isSuspended)
                    {
                        Logger.Debug($"_timer_Elapsed: Suspended. no need to Update.");
                        return;
                    }
                    //if(Verbose)
                    //LogEvent($"_timer_Elapsed: {Id} : Call Update");
                    //Logger.Debug($"_timer_Elapsed: {Id} : Call Update");
                    lock (_currentFunc)
                    {
                        _currentFunc.Add(Id);
                    }

                    var changedItems = new List<IDataItem>();
                    //_updating = true;
                    lock (_lockObject)
                    {
                        //var changedQueueItems = new ConcurrentQueue<IDataItem>();
                        try
                        {
                            foreach (var itemSubsription in _dataItemSubscriptions)
                            {
                                if (Convert.ToInt32(itemSubsription.DesiredMonitoringMode) == 0) // disabled
                                {
                                    continue;
                                }

                                if (((FsDashboardItem) itemSubsription.DataItem).UpdateData())
                                {
                                    //todo: need onvalue change property
                                    //s.DataItem.TimeStamp = DateTime.Now; //not update may be delay

                                    changedItems.Add(itemSubsription.DataItem);
                                }
                            }

                            updateTimer.End = DateTime.Now;
                            var msg =
                                $"_timer_Elapsed: {Id} - # of DataChangeItems: {changedItems.Count}/T:{_dataItemSubscriptions.Count}  span: {updateTimer}";

                            //{
                            if (_isSuspended == false
                                && _dataItemSubscriptions.Any()
                                && changedItems.Any())
                            {
                                // fire the items changed event.
                                //Update to db.
                                //OnDataItemsChanged(changedItems);
                                //all dataitem to update.
                                OnDataItemsChanged(changedItems);
                                updateTimer.End = DateTime.Now;

                                Logger.Info($"{msg} StatusChanged: {updateTimer}");
                                LogEvent($"{msg} StatusChanged: {updateTimer}");
                            }
                            else
                            {
                                if (changedItems.Any())
                                    Logger.Warn($"{msg} StatusChanged: {updateTimer} Not Update");
                            }
                            //}
                            //await Task.Run(() => Parallel.ForEach(allConnectors, c =>
                            //{
                            //    var data = GetNetIQPerformanceFromSqLite(c);
                            //    lock (perfList)
                            //    {
                            //        perfList.AddRange(data);
                            //    }
                            //}));

                            //var tasks = _dataItemSubscriptions.Select(async s =>
                            //{
                            //    if (await UpdateDataAsync(s, cts.Token))
                            //    {
                            //        //todo: need onvalue change property
                            //        s.DataItem.TimeStamp = DateTime.Now;
                            //        changedItems.Add(s.DataItem);
                            //    }
                            //});
                            //Task.WhenAll(tasks);
                            //if (Verbose)
                            //LogEvent($"_timer_Elapsed: {Id} : Update Started");
                            //http://stackoverflow.com/questions/9290498/how-can-i-limit-parallel-foreach

                            //using (var semaphore = new SemaphoreSlim(maxParallel))
                            //{
                            //    var tasks = _dataItemSubscriptions.Select(async (s) =>
                            //    {
                            //        await semaphore.WaitAsync();
                            //        try
                            //        {
                            //            var data = await httpClient.GetStringAsync(url);
                            //            concurrentQueue.Enqueue(data);
                            //        }
                            //        finally
                            //        {
                            //            semaphore.Release();
                            //        }
                            //    });

                            //     Task.WhenAll(tasks.ToArray());
                            //}
                            //var updateTask = Task.Run(() => Parallel.ForEach(_dataItemSubscriptions,
                            //    new ParallelOptions {MaxDegreeOfParallelism = _maxParallel},
                            //    s =>
                            //    {
                            //        //Logger.Debug(
                            //            //$"_timer_Elapsed: {s.DataItem.Id} is updating? {((FsDashboardItem) s.DataItem).IsUpdating}");
                            //        //Logger.Debug($"_timer_Elapsed: threadId={Thread.CurrentThread.ManagedThreadId} "); ;
                            //        if (UpdateData(s))
                            //        {
                            //            //todo: need onvalue change property
                            //            //s.DataItem.TimeStamp = DateTime.Now; //not update may be delay
                            //            changedQueueItems.Enqueue(s.DataItem);
                            //        }
                            //    }));
                            //Task.WhenAll(updateTask);
                            //Parallel.ForEach(_dataItemSubscriptions,
                            //    new ParallelOptions {MaxDegreeOfParallelism = _maxParallel},
                            //    s =>
                            //    {
                            //        Logger.Debug(
                            //            $"_timer_Elapsed: {s.DataItem.Id} is updating? {((FsDashboardItem) s.DataItem).IsUpdating}");
                            //        //Logger.Debug($"_timer_Elapsed: threadId={Thread.CurrentThread.ManagedThreadId} "); ;
                            //        if (UpdateData(s))
                            //        {
                            //            //todo: need onvalue change property
                            //            //s.DataItem.TimeStamp = DateTime.Now; //not update may be delay
                            //            changedQueueItems.Enqueue(s.DataItem);
                            //        }
                            //    });
                            //var changedItems = changedQueueItems.ToList();

                            //updateTimer.End = DateTime.Now;
                            ////if (_isSuspended == false && _dataItemSubscriptions.Any())
                            ////{
                            //if (changedItems.Any())
                            //{
                            //    Logger.Info(
                            //        $"_timer_Elapsed: {Id} - # of DataChangeItems: {changedItems.Count}/T:{_dataItemSubscriptions.Count}  span: {updateTimer}");
                            //    LogEvent(
                            //        $"_timer_Elapsed: {Id} - # of DataChangeItems: {changedItems.Count}/T:{_dataItemSubscriptions.Count}  span:{updateTimer}");
                            //    // fire the items changed event.
                            //    //Update to db.
                            //    //OnDataItemsChanged(changedItems);
                            //    //all dataitem to update.
                            //    OnDataItemsChanged(changedItems.ToList());
                            //}
                            ////}
                        }
                        catch (Exception exp)
                        {
                            LogEvent($"_timer_Elapsed:{Id} {exp.Message}");
                            Logger.Error($"_timer_Elapsed: {Id}  Error Subscription.", exp);
                        }
                    }
                }
                catch (Exception exp)
                {
                    LogEvent($"_timer_Elapsed: {Id} {exp.Message}");
                    Logger.Error($"_timer_Elapsed Error: {Id} ", exp);
                }
                finally
                {
                    ////_updating = false;
                    lock (_currentFunc)
                    {
                        _currentFunc.Remove(Id);
                    }
                    updateTimer.End = DateTime.Now;

                    Logger.Debug($"_timer_Elapsed: {Id}  Completed: @ {updateTimer}");
                    //if (Verbose)
                    //LogEvent($"_timer_Elapsed: {Id} Completed.");
                }
            }
            else
            {
                //if (Verbose)
                LogEvent($"_timer_Elapsed: {Id} is updaing .. passed.");
                Logger.Debug($"_timer_Elapsed: Provider: {Id} is Updating.. , passed");
            }
        }

        private bool UpdateData(DataItemSubscription s)
        {
            if (Convert.ToInt32(s.DesiredMonitoringMode) == 0)
            {
                // disabled
                Logger.Debug($"UpdateData: {s.DataItem.Id} is not monitoring mode, passed");
                return false;
            }
            // -async?-
            //isUpdaing or diresire time not 
            if (((FsDashboardItem) s.DataItem).TimeElapsed
                && !((FsDashboardItem) s.DataItem).IsUpdating
                && _isSuspended == false)
            {
                var updateTimer = DateRange.StartFrom(DateTime.Now);
                if (((FsDashboardItem) s.DataItem).UpdateData())
                {
                    updateTimer.End = DateTime.Now;
                    Logger.Debug($"UpdateData: Update: {s.DataItem.Id} - getSpan {updateTimer}");
                    //var msg = $"UpdateData: Update: {s.DataItem.Id} - getSpan {updateTimer}";

                    ////update per subscription
                    //if (_isSuspended == false && _dataItemSubscriptions.Any(a => a.DataItem.Id == s.DataItem.Id))
                    //{
                    //    OnDataItemsChanged(new List<IDataItem>
                    //    {
                    //        s.DataItem
                    //    });

                    //    updateTimer.End = DateTime.Now;

                    //    Logger.Debug($"{msg}; StatusSpan: {updateTimer}");
                    //    return true;
                    //}
                    return true;
                }

                return false;
            }
            if (((FsDashboardItem) s.DataItem).IsUpdating &&
                !((FsDashboardItem) s.DataItem).TimeElapsed)
            {
                Logger.Debug(
                    $"UpdateData: {s.DataItem.Id} delay : isTime?:{((FsDashboardItem) s.DataItem).TimeElapsed}, isUpdating?:{((FsDashboardItem) s.DataItem).IsUpdating} isSuspended?:{_isSuspended},  passed");
            }
            return false;
        }

        //private async Task<bool> UpdateDataAsync(DataItemSubscription s, CancellationToken ct)
        //{
        //    if (Convert.ToInt32(s.DesiredMonitoringMode) == 0)
        //    {
        //        // disabled
        //        return false;
        //    }
        //    // async?
        //    //todo: if updating skip it.
        //    if (((FsDashboardItem)s.DataItem).TimeElapsed)
        //    {
        //        //Logger.Debug($"UpdateData: {s.DataItem.Id}");
        //        return await ((FsDashboardItem)s.DataItem).UpdateDataAsync();
        //    }
        //    return false;
        //}

        public override SResult Connect()
        {
            //Logger.Debug("Connecting.".Add("config"));
            LogEvent("Connect: Connecting");
            if (IsConnected == false)
            {
                LogEvent($"Connect: TimerStart: {_updateRate}s");
                Logger.Info($"Connect:{Id} TimerStart: {_updateRate}s");
                _updateCacheTimer.Interval = UpdateRate*900;
                _updateCacheTimer.Start();

                _timer.Interval = _updateRate*1000;
                _timer.Start();
            }

            IsConnected = true;
            return SResult.Good;
        }

        public override SResult Disconnect()
        {
            try
            {
                Logger.Debug($"Disconnect:{Id} Call");
                LogEvent("Disconnecting");
                IsConnected = false;
                //cts.Cancel();
                _timer.Stop();
                try
                {
                    if (_availableDataItems.IsNotNull() && _availableDataItems.Any())
                    {
                        _availableDataItems.Clear();
                    }
                }
                catch (Exception exp)
                {
                    Logger.Warn("AvailDataItems clear error".Add(exp.Message), exp);
                }
                try
                {
                    _dataItemSubscriptions.Clear();
                    _fsWebUpdateList.Clear();
                    webAppHelper.CacheUrlClean();
                    //var items = _dataItemSubscriptions.ToArray<DataItemSubscription>();
                    //Parallel.ForEach(items, item => { _dataItemSubscriptions.Remove(item); });
                }
                catch (Exception exp)
                {
                    Logger.Warn("DataItem subscription remove error.".Add(exp.Message), exp);
                }

                return SResult.Good;
            }
            catch (Exception exp)
            {
                Logger.Error(
                    "Disconnect exception".Add(
                        exp.Message
                        //_availableDataItems.ToJson(), 
                        //_dataItemSubscriptions.Select(s => new{ s.BrowsePath, s.DataItem, s.DataItem.Value}).ToJson()
                        ),
                    exp);
                return SResult.FromException(Severity.Error, "FSDashboardProvider", "Disconnect", exp);
            }
        }

        public override SResult Suspend()
        {
            LogEvent("Suspend: Call");
            Logger.Debug($"Suspend:{Id} Call");
            _isSuspended = true;
            return SResult.Good;
        }

        public override SResult Resume()
        {
            LogEvent("Resume: Call");
            _isSuspended = false;
            return SResult.Good;
        }

        public override SResult Browse()
        {
            if (_availableDataItems.Any())
            {
                return SResult.Good;
            }
            _rootFolder = WebAppStatusHelper.BrowseFolder();

            // the browse call populates the children of this DataItemDescription async
            m_WorkerThread = new Thread(WorkerThreadFunction);
            m_WorkerThread.Name = "Loading WebApi Descriptions"; // looks nice in Output window
            m_WorkerThread.Start();


            return SResult.Good;
        }

        private void WorkerThreadFunction()
        {
            Application.Current.Dispatcher.Invoke(
                DispatcherPriority.Normal,
                new Action(
                    delegate
                    {
                        lock (_lockObject)
                        {
                            _availableDataItems.Add(_rootFolder);
                        }
                    }));
        }

        public override SResult Subscribe(List<DataItemSubscription> itemSubscriptions)
        {
            LogEvent("Subscribe: Call");
            Logger.Info($"Subscribe: {Id} Call # of subscription: {itemSubscriptions.Count} ");

            foreach (var dataItemSubscription in itemSubscriptions)
            {
                var browsePath = dataItemSubscription.BrowsePath;
                webAppHelper.CacheUrl(browsePath);
                //var statusUrl = new StatusUrlFormat(_webApiUrl, browsePath.Trim());
                //_fsWebUpdateList[statusUrl.GetRequestId()] = statusUrl;
                //Logger.Debug("Subscribe: " + browsePath);
                dataItemSubscription.SResult = SResult.Good;

                IDataItem item = new FsDashboardItem(ref webAppHelper, browsePath);
                ((FsDashboardItem) item).UpdateRate = dataItemSubscription.DesiredUpdateRate;
                dataItemSubscription.DataItem = item;


                // todo: get Subscriptions and update all not by item.
                _dataItemSubscriptions.Enqueue(dataItemSubscription);

                // Update First Data
                //((FsDashboardItem) item).UpdateData();
            }
            Logger.Info($"Subscribe: _fsWebUpdateList: {_fsWebUpdateList.Count}");
            Logger.Debug($"Subscribe: _fsWebUpdateList: {_fsWebUpdateList.Keys.ToJson()}");

            //if (itemSubscriptions.Any())
            //{
            //    //Logger.Debug("first Time update " + itemSubscriptions.Count);
            //    // fire the items changed event.
            //    //Update to db.
            //    //Logger.Debug(itemSubscriptions.ToJson());
            //    //OnDataItemsChanged(itemSubscriptions.Select(s => s.DataItem).ToList());
            //}

            return SResult.Good;
        }

        public override SResult UnSubscribe(List<DataItemSubscription> itemSubscriptions)
        {
            LogEvent("UnSubscribe: Call");
            Logger.Debug($"UnSubscribe:{Id} Call");
            _dataItemSubscriptions.Clear();
            //Parallel.ForEach(itemSubscriptions, dataItem => { _dataItemSubscriptions.Remove(dataItem); });

            webAppHelper.CacheUrlClean();

            return SResult.Good;
        }

        #region PropertyChanged

        protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            var handler = PropertyChanged;
            if (handler != null)
            {
                handler(this, e);
            }
        }

        protected void SetPropertyField<T>(string propertyName, ref T field, T newValue)
        {
            if (field == null || !field.Equals(newValue))
            {
                field = newValue;
                OnPropertyChanged(propertyName);
                //OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
            }
        }

        public new event PropertyChangedEventHandler PropertyChanged;

        #endregion
    }
}