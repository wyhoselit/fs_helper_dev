using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using Status.Common.Diagnostics;
using Status.DataConnector.Common;
using Status.DataConnector.DataSources.StockQuoteProvider.DataItems;
using Status.DataConnector.Interfaces;
using Status.DataConnector.Interfaces.Structures;
using Status.Resources.CommonResources;
using Status.Resources.StatusResources;

namespace Status.DataConnector.DataSources.StockQuoteProvider
{
//    
    public class StockQuoteProvider : DataProviderBase
    {

        public StockQuoteProvider()
        {            
            IsConnected = false;
            Description = StatusStrings.STOCK_QUOTE_DATA_PROVIDER;
            _timer.Elapsed += _timer_Elapsed;
        }

        
        uint _updateRate = 60000;
        System.Timers.Timer _timer = new System.Timers.Timer();
		Random _random = new Random();
        FolderItemDescription _rootFolder = null;

        List<DataItemSubscription> _dataItemSubscriptions = new List<DataItemSubscription>();

        object _lockObject = new object();
        bool _isSuspended = false;

        // worker thread
        Thread m_WorkerThread;

        /// <summary>
        /// Update rate in ms
        /// </summary>
        public uint UpdateRate
        {
            get
            {
                return _updateRate;
            }
            set
            {
                if (value > 0)
                    _updateRate = value;
                else
                    throw SResult.Create(Opc.Ua.StatusCodes.BadInvalidArgument, StatusStrings.UPDATE_RATE_SHOULD_BE_GREATERTHAN_ZERO, value).Exception;
                _updateRate = value;
                OnPropertyChanged("UpdateRate");
            }
        }


        public string FileName { get; set; }

        public override SResult Browse()
        {
            if (_availableDataItems.Count > 0)
            {
                return SResult.Good;
            }

            _rootFolder = new FolderItemDescription("Stocks", true);

            // Nadaq
            FolderItemDescription analogItems = new FolderItemDescription("Nasdaq", true);
            _rootFolder.AddChild(analogItems);
            analogItems.Properties.Add(new PropertyDescription("AAPL", "Nasdaq/AAPL", "Apple"));
            analogItems.Properties.Add(new PropertyDescription("MSFT", "Nasdaq/MSFT", "Microsoft Corp"));

            // Dow http://money.cnn.com/data/dow30/
            analogItems = new FolderItemDescription("Dow", true);
            analogItems.Properties.Add(new PropertyDescription("MMM", "Dow/MMM", "3M Co"));
            analogItems.Properties.Add(new PropertyDescription("CAT", "Dow/CAT", "Caterpiller"));
            _rootFolder.AddChild(analogItems);

            // OTC
            analogItems = new FolderItemDescription("OTC", true);
            analogItems.Properties.Add(new PropertyDescription("MOBS", "OTC/MOBS", "B-SCADA Inc"));            
            _rootFolder.AddChild(analogItems);
                       
            // the browse call populates the children of this DataItemDescription async
            m_WorkerThread = new Thread(new ThreadStart(this.WorkerThreadFunction));
            m_WorkerThread.Name = "Loading Stock Descriptions";   // looks nice in Output window
            m_WorkerThread.Start();
           
            return SResult.Good;

        }

        void _timer_Elapsed(object sender, ElapsedEventArgs e)
        {

            List<IDataItem> changedItems = new List<IDataItem>();

            lock (_lockObject)
            {
                foreach ( DataItemSubscription item in _dataItemSubscriptions)
                {

                    if ( Convert.ToInt32(item.DesiredMonitoringMode) == 0) // disabled
                    {
                        continue;
                    }

                    
                        ((StockItem)item.DataItem).UpdateData();
                        {
                            changedItems.Add(item.DataItem);
                        }
                    
                }

                if (_isSuspended == false && _dataItemSubscriptions.Count > 0)
                {
                    if (changedItems.Count > 0)
                    {
                        // fire the items changed event
                        OnDataItemsChanged(changedItems);
                    }
                }
            }

           
            
        }

        // Worker thread function. Used to load slower populating items in a real world implementation
        private void WorkerThreadFunction()
        {
            Application.Current.Dispatcher.Invoke(
            System.Windows.Threading.DispatcherPriority.Normal,
            new Action(
                delegate()
                {
                    lock (_lockObject)
                    {
                        _availableDataItems.Add(_rootFolder);                        
                    }
                }));           
        }

        public override SResult Connect()
        {
            LogEvent("Connecting");

            if (IsConnected == false)
            {
                
                _timer.Interval = _updateRate;
                _timer.Start();
            }

            IsConnected = true;
            return SResult.Good;
        }

        public override SResult Disconnect()
        {
            LogEvent("Disconnecting");

            IsConnected = false;
            _timer.Stop();

            if (_availableDataItems != null)
                _availableDataItems.Clear(); 

            DataItemSubscription[] items = _dataItemSubscriptions.ToArray<DataItemSubscription>();

            foreach (DataItemSubscription item in items)
            {
                _dataItemSubscriptions.Remove(item);
            }

            return SResult.Good;
        }

        public override SResult Resume()
        {
            LogEvent("Resume");

            _isSuspended = false;
            return SResult.Good;
        }


        public override SResult Suspend()
        {
            LogEvent("Suspend");

            _isSuspended = true;
            return SResult.Good;
        }

        public override SResult UnSubscribe(List<DataItemSubscription> dataItemSubscriptions)
        {
            foreach(DataItemSubscription subscription in dataItemSubscriptions)
            {
                _dataItemSubscriptions.Remove(subscription);
            }

            return SResult.Good;
        }

        public override SResult Subscribe(List<DataItemSubscription> itemSubscriptions)
        {
            
            // Subscribe to items like 'Nasdaq/MSFT'
            foreach (DataItemSubscription sub in itemSubscriptions)
            {
                IDataItem item;
                string descId = sub.BrowsePath;
                sub.SResult = SResult.Good;

                string[] splt = descId.Split('/');                
                item = new StockItem(splt[1], descId);    
                sub.DataItem = item;
                _dataItemSubscriptions.Add(sub);
                        
                // get the first value
                ((StockItem)item).UpdateData();
            }
                        
            return SResult.Good;
            
        }

       
    }
}
