namespace FsWeb.Status.Provider
{
    #region

    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Linq;
    using System.Reflection;
    using System.Threading;
    using System.Timers;

    using Foreshow.Helper;

    using FsWeb.Status.Provider.DataItems;
    using FsWeb.Status.Provider.Helpers;

    using global::Status.Common.Diagnostics;
    using global::Status.DataConnector.Common;
    using global::Status.DataConnector.Interfaces;
    using global::Status.Resources.StatusResources;

    using log4net;

    using Opc.Ua;

    using Timer = System.Timers.Timer;

    #endregion

    public class FsWebProvider : DataProviderBase
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private List<DataItemSubscription> _dataItemSubscriptions = new List<DataItemSubscription>();

        private WebAppHelper webAppHelper;
        /// <summary>
        ///     The _timer.
        /// </summary>
        private Timer _timer = new Timer();

        /// <summary>
        ///     The _lock object.
        /// </summary>
        private object _lockObject = new Object();

        /// <summary>
        ///     The _is suspended.
        /// </summary>
        private bool _isSuspended;

        private uint _updateRate;

        private uint _webApiCacheSec;

        private string _webApiUrl;

        // worker thread
        /// <summary>
        ///     The m_ worker thread.
        /// </summary>
        private Thread m_WorkerThread;

        /// <summary>
        ///     The _root folder.
        /// </summary>
        //private FolderItemDescription _rootFolder;
        public FsWebProvider()
        {
            _updateRate = 10;
            _webApiCacheSec = 60;

            //read config.
            try
            {
                _webApiUrl = WebAppHelper.GetWebUrlFromRegistry();
                webAppHelper = new WebAppHelper(_webApiUrl, (int) _webApiCacheSec);
            }
            catch (Exception exp)
            {
                Logger.Debug("Init Error", exp);
            }

            this.PropertyChanged += FsWebProvider_PropertyChanged;
            _timer.Elapsed += _timer_Elapsed;
        }

        void FsWebProvider_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            webAppHelper = new WebAppHelper(_webApiUrl, (int) _webApiCacheSec);
        }

        private void _timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            List<IDataItem> changedItems = new List<IDataItem>();
            lock (_lockObject)
            {
                try
                {
                    foreach (var dataItemSubscription in _dataItemSubscriptions)
                    {
                        if (Convert.ToInt32(dataItemSubscription.DesiredMonitoringMode) == 0)
                        {
                            // disabled
                            continue;
                        }
                        // async?

                        if (((FsDashboardItem)dataItemSubscription.DataItem).UpdateData())
                        {
                            //todo: need onvalue change property
                            changedItems.Add(dataItemSubscription.DataItem);
                        } 
                        //changedItems.Add(dataItemSubscription.DataItem);
                    }

                    if (_isSuspended == false && _dataItemSubscriptions.Any())
                    {
                        if (changedItems.Any())
                        {
                            //Logger.Debug("# of DataChangeItems: " + changedItems.Count);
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
                    Logger.Error("Error Subscription.".Add(exp.Message), exp);
                }
            }
        }

        public override SResult Connect()
        {
            //Logger.Debug("Connecting.".Add("config"));
            LogEvent("Connecting");
            if (IsConnected == false)
            {
                _timer.Interval = _updateRate * 1000;
                _timer.Start();
            }

            IsConnected = true;
            return SResult.Good;
        }

        public override SResult Disconnect()
        {
            lock (_lockObject)
            {
                try
                {
                    //Logger.Debug("Disconnect");
                    LogEvent("Disconnecting");
                    IsConnected = false;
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
                        DataItemSubscription[] items = _dataItemSubscriptions.ToArray<DataItemSubscription>();

                        foreach (DataItemSubscription item in items)
                        {
                            _dataItemSubscriptions.Remove(item);
                        }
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
        }

        public override SResult Suspend()
        {
            LogEvent("Suspend");
            _isSuspended = true;
            return SResult.Good;
        }

        public override SResult Resume()
        {
            //Logger.Debug("Resume");
            LogEvent("Resume");
            _isSuspended = false;
            return SResult.Good;
        }

        public override SResult Browse()
        {
            if (_availableDataItems.Any())
            {
                return SResult.Good;
            }
            return SResult.Good;
        }

        public override SResult Subscribe(List<DataItemSubscription> itemSubscriptions)
        {
            //Logger.Debug("Subscribe");

            foreach (var dataItemSubscription in itemSubscriptions)
            {
                
                string browsePath = dataItemSubscription.BrowsePath;

                // Logger.Debug("Subscribe: " + browsePath);
                dataItemSubscription.SResult = SResult.Good;

                IDataItem item = new FsDashboardItem(ref webAppHelper, browsePath);

                dataItemSubscription.DataItem = item;

                // todo: get Subscriptions and update all not by item.
                _dataItemSubscriptions.Add(dataItemSubscription);

                // Update First Data
               ((FsDashboardItem)item).UpdateData();
            }

            if (itemSubscriptions.Any())
            {
                //Logger.Debug("first Time update " + itemSubscriptions.Count);
                // fire the items changed event.
                //Update to db.
                //Logger.Debug(itemSubscriptions.ToJson());
                OnDataItemsChanged(itemSubscriptions.Select(s => s.DataItem).ToList());
            }

            return SResult.Good;
        }

        public override SResult UnSubscribe(List<DataItemSubscription> itemSubscriptions)
        {
            foreach (var dataItemSubscription in itemSubscriptions)
            {
                _dataItemSubscriptions.Remove(dataItemSubscription);
            }

            return SResult.Good;
        }

        public uint WebApiCacheSec
        {
            get
            {
                return _webApiCacheSec;
            }
            set
            {
                if (value > 0)
                {
                    this.SetPropertyField("WebApiCacheSec", ref this._webApiCacheSec, value);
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
            get
            {
                return _updateRate;
            }
            set
            {
            if (value > 0)
                {
                    this.SetPropertyField("UpdateRate", ref this._updateRate, value);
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
            get
            {
                return this._webApiUrl;
            }
            set
            {
                this.SetPropertyField("WebApiUrl", ref this._webApiUrl, value);
            }
        }


        #region PropertyChanged

        protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            PropertyChangedEventHandler handler = this.PropertyChanged;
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
                this.OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
            }
        }

         new public event PropertyChangedEventHandler PropertyChanged;

        #endregion

    }
}