using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using System.Windows.Threading;
using Foreshow.Helper;
using Foreshow.Helper.Model;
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

        private readonly List<string> _currentFunc = new List<string>();
        private readonly List<DataItemSubscription> _dataItemSubscriptions = new List<DataItemSubscription>();

        /// <summary>
        ///     The _lock object.
        /// </summary>
        private readonly object _lockObject = new object();

        /// <summary>
        ///     The _timer.
        /// </summary>
        private readonly Timer _timer = new Timer();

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
            //read config.
            try
            {
                _webApiUrl = WebAppHelper.GetWebUrlFromRegistry();
                webAppHelper = new WebAppHelper(_webApiUrl, (int) _webApiCacheSec);
                webAppHelper.ForceUpdate = _forceUpdate;

                Logger.Debug($"FsWebProvider Init: {webAppHelper.ToJson()}");
            }
            catch (Exception exp)
            {
                Logger.Debug("Init Error", exp);
            }


            PropertyChanged += FsWebProvider_PropertyChanged;
            _timer.Elapsed += _timer_Elapsed;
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

        private void _timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            if (!_currentFunc.Exists(w => w == Id))
            {
                try
                {
                    //if(Verbose)
                    LogEvent($"_timer_Elapsed: {Id} : Call Update");
                    Logger.Debug($"_timer_Elapsed: {Id} : Call Update");
                    lock (_currentFunc)
                    {
                        _currentFunc.Add(Id);
                    }

                    //_updating = true;
                    lock (_lockObject)
                    {
                        var changedItems = new List<IDataItem>();
                        try
                        {
                            var updateTimer = DateRange.StartFrom(DateTime.Now);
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
                            Parallel.ForEach(_dataItemSubscriptions, s =>
                            {
                                //Logger.Debug($"_timer_Elapsed: threadId={Thread.CurrentThread.ManagedThreadId} "); ;
                                if (UpdateData(s))
                                {
                                    //todo: need onvalue change property
                                    //s.DataItem.TimeStamp = DateTime.Now; //not update may be delay
                                    lock (changedItems)
                                    {
                                        changedItems.Add(s.DataItem);
                                    }
                                }
                            });

                            updateTimer.End = DateTime.Now;
                            if (_isSuspended == false && _dataItemSubscriptions.Any())
                            {
                                if (changedItems.Any())
                                {
                                    Logger.Info(
                                        $"_timer_Elapsed: {Id} - # of DataChangeItems: {changedItems.Count} span: {updateTimer}");
                                    LogEvent(
                                        $"_timer_Elapsed: {Id} - # of DataChangeItems: {changedItems.Count} span:{updateTimer}");
                                    // fire the items changed event.
                                    //Update to db.
                                    //OnDataItemsChanged(changedItems);
                                    //all dataitem to update.
                                    OnDataItemsChanged(changedItems.ToList());
                                }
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
                    //_updating = false;
                    lock (_currentFunc)
                    {
                        _currentFunc.Remove(Id);
                    }
                    Logger.Debug($"_timer_Elapsed: {Id}  Completed: _currentFunc: {_currentFunc.Count}");
                    //if (Verbose)
                    LogEvent($"_timer_Elapsed: {Id} Completed.");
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
            // async?
            //isUpdaing or diresire time not 
            if (((FsDashboardItem) s.DataItem).TimeElapsed && !((FsDashboardItem) s.DataItem).IsUpdating)
            {
                //Logger.Debug($"UpdateData: {s.DataItem.Id}");
                return ((FsDashboardItem) s.DataItem).UpdateData();
            }
            if (((FsDashboardItem) s.DataItem).IsUpdating &&
                !((FsDashboardItem)s.DataItem).TimeElapsed )
            {
                Logger.Debug(
                    $"UpdateData: {s.DataItem.Id} delay : isTime?:{((FsDashboardItem) s.DataItem).TimeElapsed}, isUpdating?:{((FsDashboardItem) s.DataItem).IsUpdating} passed");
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
                LogEvent($"Connect: TimerStart: {_updateRate*1000}s");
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
                Logger.Debug("Disconnect: Call");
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
                    var items = _dataItemSubscriptions.ToArray<DataItemSubscription>();
                    Parallel.ForEach(items, item => { _dataItemSubscriptions.Remove(item); });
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
            Logger.Info($"Subscribe: Call # of subscription: {itemSubscriptions.Count} ");

            foreach (var dataItemSubscription in itemSubscriptions)
            {
                var browsePath = dataItemSubscription.BrowsePath;

                //Logger.Debug("Subscribe: " + browsePath);
                dataItemSubscription.SResult = SResult.Good;

                IDataItem item = new FsDashboardItem(ref webAppHelper, browsePath);
                ((FsDashboardItem) item).UpdateRate = dataItemSubscription.DesiredUpdateRate;
                dataItemSubscription.DataItem = item;


                // todo: get Subscriptions and update all not by item.
                _dataItemSubscriptions.Add(dataItemSubscription);

                // Update First Data
                //((FsDashboardItem) item).UpdateData();
            }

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
            Logger.Debug("UnSubscribe: Call");
            Parallel.ForEach(itemSubscriptions, dataItem => { _dataItemSubscriptions.Remove(dataItem); });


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