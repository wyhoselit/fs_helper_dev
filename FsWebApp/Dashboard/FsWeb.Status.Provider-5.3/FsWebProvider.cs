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

        public string ProviderVersion => $"FsWebApi Provider V: {FsWebProvider.Version}";

        /// <summary>
        ///     The _root folder.
        /// </summary>
        //private FolderItemDescription _rootFolder;
        public FsWebProvider()
        {
            //DisplayName = "FsWebProvider";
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


            PropertyChanged += FsWebProvider_PropertyChanged;
            _timer.Elapsed += _timer_Elapsed;
            _updateCacheTimer.Elapsed += _timer_UpdateCache;
            Logger.Debug($"FsWebProvider:  maxParallel: {_maxParallel}");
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
            webAppHelper.UpdateCache();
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
                //add to cache url for update cache
                webAppHelper.CacheUrl(browsePath);

                dataItemSubscription.SResult = SResult.Good;

                IDataItem item = new FsDashboardItem(ref webAppHelper, browsePath);
                ((FsDashboardItem) item).UpdateRate = dataItemSubscription.DesiredUpdateRate;
                dataItemSubscription.DataItem = item;


                // todo: get Subscriptions and update all not by item.
                _dataItemSubscriptions.Enqueue(dataItemSubscription);
                
            }
            Logger.Info($"Subscribe: _fsWebUpdateList: {_fsWebUpdateList.Count}");
            Logger.Debug($"Subscribe: _fsWebUpdateList: {_fsWebUpdateList.Keys.ToJson()}");
            

            return SResult.Good;
        }

        public override SResult UnSubscribe(List<DataItemSubscription> itemSubscriptions)
        {
            LogEvent("UnSubscribe: Call");
            Logger.Debug($"UnSubscribe:{Id} Call");
            _dataItemSubscriptions.Clear();
            webAppHelper.CacheUrlClean();
            //Parallel.ForEach(itemSubscriptions, dataItem => { _dataItemSubscriptions.Remove(dataItem); });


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