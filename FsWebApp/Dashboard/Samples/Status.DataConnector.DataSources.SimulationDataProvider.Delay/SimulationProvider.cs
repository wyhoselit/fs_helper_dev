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
using Status.DataConnector.DataSources.SimulationDataProvider.DataItems;
using Status.DataConnector.Interfaces;
using Status.DataConnector.Interfaces.Structures;
using Status.Resources.StatusResources;

using Status.DataConnector.DataSources.SimulationDataProvider.Common;

namespace Status.DataConnector.DataSources.SimulationDataProvider
{
//    
    public class SimulationProvider : DataProviderBase
    {

        public SimulationProvider()
        {            
            IsConnected = false;
            Description = StatusStrings.SIMULATION_DATA_PROVIDER;
            _timer.Elapsed += _timer_Elapsed;
        }

        
        uint _updateRate = 1000;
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
                    throw SResult.Create(Opc.Ua.StatusCodes.BadInvalidArgument, StatusStrings.UPDATERATE_SHOULD_BE_GREATER_THAN_ZERO, value).Exception;
                OnPropertyChanged("UpdateRate");
            }
        }

        ConfiguredDataItemDescriptions _configuredDataItemFolders = null;
        public ConfiguredDataItemDescriptions ConfiguredDataItemFolders 
        { 
            get 
            { 
                return _configuredDataItemFolders; 
            } 
            set 
            {
                _configuredDataItemFolders = value;
                OnPropertyChanged("ConfiguredDataItemFolders");
            } 
        }

        public string FileName { get; set; }
        public override SResult Browse()
        {
            if (_availableDataItems.Count > 0)
            {
                return SResult.Good;
            }

            _rootFolder = new FolderItemDescription(StatusStrings.SIMULATION_ITEMS, true);

            // ANALOG ITEMS
            FolderItemDescription analogItems = new FolderItemDescription("Analog Items", true);
            _rootFolder.AddChild(analogItems);

            // Ramp
            FolderItemDescription rampFolder = new FolderItemDescription("Ramp", true);
            rampFolder.Properties.Add(new PropertyDescription("Ramp 10", "Analog Items/Ramp 10", AttributeDataType.Double));
            rampFolder.Properties.Add(new PropertyDescription("Ramp 50", "Analog Items/Ramp 50", AttributeDataType.Double));
            rampFolder.Properties.Add(new PropertyDescription("Ramp 100", "Analog Items/Ramp 100", AttributeDataType.Double));
            rampFolder.Properties.Add(new PropertyDescription("Ramp 500", "Analog Items/Ramp 500", AttributeDataType.Double));
            analogItems.AddChild(rampFolder);

            // Random Double
            FolderItemDescription randomDoubleFolder = new FolderItemDescription("Random Double", true);
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 0.1", "Analog Items/Random 0.1", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 0.2", "Analog Items/Random 0.2", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 0.3", "Analog Items/Random 0.3", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 0.4", "Analog Items/Random 0.4", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 0.5", "Analog Items/Random 0.5", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 0.6", "Analog Items/Random 0.6", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 0.7", "Analog Items/Random 0.7", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 0.8", "Analog Items/Random 0.8", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 0.9", "Analog Items/Random 0.9", AttributeDataType.Double));            
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 1", "Analog Items/Random 1", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 2", "Analog Items/Random 2", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 3", "Analog Items/Random 3", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 4", "Analog Items/Random 4", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 5", "Analog Items/Random 5", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 6", "Analog Items/Random 6", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 7", "Analog Items/Random 7", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 8", "Analog Items/Random 8", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 9", "Analog Items/Random 9", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 10", "Analog Items/Random 10", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 20", "Analog Items/Random 20", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 30", "Analog Items/Random 30", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 40", "Analog Items/Random 40", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 50", "Analog Items/Random 50", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 60", "Analog Items/Random 60", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 70", "Analog Items/Random 70", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 80", "Analog Items/Random 80", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 90", "Analog Items/Random 90", AttributeDataType.Double));            
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 100", "Analog Items/Random 100", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 200", "Analog Items/Random 200", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 300", "Analog Items/Random 300", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 400", "Analog Items/Random 400", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 500", "Analog Items/Random 500", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 600", "Analog Items/Random 600", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 700", "Analog Items/Random 700", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 800", "Analog Items/Random 800", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 900", "Analog Items/Random 900", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 1000", "Analog Items/Random 1000", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 2000", "Analog Items/Random 2000", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 3000", "Analog Items/Random 3000", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 4000", "Analog Items/Random 4000", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 5000", "Analog Items/Random 5000", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 6000", "Analog Items/Random 6000", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 7000", "Analog Items/Random 7000", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 8000", "Analog Items/Random 8000", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 9000", "Analog Items/Random 9000", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 10000", "Analog Items/Random 10000", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 20000", "Analog Items/Random 20000", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 30000", "Analog Items/Random 30000", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 40000", "Analog Items/Random 40000", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 50000", "Analog Items/Random 50000", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 60000", "Analog Items/Random 60000", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 70000", "Analog Items/Random 70000", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 80000", "Analog Items/Random 80000", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 90000", "Analog Items/Random 90000", AttributeDataType.Double));            
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 100000", "Analog Items/Random 100000", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 200000", "Analog Items/Random 200000", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 300000", "Analog Items/Random 300000", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 400000", "Analog Items/Random 400000", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 500000", "Analog Items/Random 500000", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 600000", "Analog Items/Random 600000", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 700000", "Analog Items/Random 700000", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 800000", "Analog Items/Random 800000", AttributeDataType.Double));
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 900000", "Analog Items/Random 900000", AttributeDataType.Double));            
            randomDoubleFolder.Properties.Add(new PropertyDescription("Random 1000000", "Analog Items/Random 1000000", AttributeDataType.Double));
            analogItems.AddChild(randomDoubleFolder);

            //Random String Array
            FolderItemDescription randomStringFolder = new FolderItemDescription("Random String Array", true);
            randomStringFolder.Properties.Add(new PropertyDescription("Random String Array", "Random String Array/Random Strings", AttributeDataType.String));
            analogItems.AddChild(randomStringFolder);

            //Random 2 Dimensional Strings
            FolderItemDescription randomMultiDimensionalStringFolder = new FolderItemDescription("Random Two Dimensional String", true);
            randomMultiDimensionalStringFolder.Properties.Add(new PropertyDescription("Random Two Dimensional String", "Random Two Dimensional Strings/Random Strings", AttributeDataType.String));
            analogItems.AddChild(randomMultiDimensionalStringFolder);

            //Random Int Array
            FolderItemDescription randomIntArrayFolder = new FolderItemDescription("Random Int Array", true);
            randomIntArrayFolder.Properties.Add(new PropertyDescription("Random Int Array", "Random Int Array/Random Ints", AttributeDataType.Int32));
            analogItems.AddChild(randomIntArrayFolder);

            //Random 2 Dimensional Ints
            FolderItemDescription randomMultidimensionalIntFolder = new FolderItemDescription("Random Two Dimensional Int", true);
            randomMultidimensionalIntFolder.Properties.Add(new PropertyDescription("Random Two Dimensional Int", "Random Two Dimensional Ints/Random Ints", AttributeDataType.Int32));
            analogItems.AddChild(randomMultidimensionalIntFolder);

            // Static
            FolderItemDescription staticFolder = new FolderItemDescription("Static", true);
            staticFolder.Properties.Add(new PropertyDescription("Static Double", "Static/Static Double", AttributeDataType.Double));
            staticFolder.Properties.Add(new PropertyDescription("Static Int32", "Static/Static Int 32", AttributeDataType.Int32));
            staticFolder.Properties.Add(new PropertyDescription("Static String", "Static/Static String", AttributeDataType.String));
            staticFolder.Properties.Add(new PropertyDescription("Static Bool", "Static/Static Bool", AttributeDataType.Boolean));
            staticFolder.Properties.Add(new PropertyDescription("Static Byte", "Static/Static Byte", AttributeDataType.Byte));
            staticFolder.Properties.Add(new PropertyDescription("Static DateTime", "Static/Static DateTime", AttributeDataType.DateTime));
            _rootFolder.AddChild(staticFolder);

            // Blink
            FolderItemDescription blinkFolder = new FolderItemDescription("Blink", true);
            blinkFolder.Properties.Add(new PropertyDescription("Blink 1", "Blink/Blink 1", AttributeDataType.Boolean));
            blinkFolder.Properties.Add(new PropertyDescription("Blink 2", "Blink/Blink 2", AttributeDataType.Boolean));
            blinkFolder.Properties.Add(new PropertyDescription("Blink 5", "Blink/Blink 5", AttributeDataType.Boolean));
            blinkFolder.Properties.Add(new PropertyDescription("Blink 10", "Blink/Blink 10", AttributeDataType.Boolean));
            blinkFolder.Properties.Add(new PropertyDescription("Blink 30", "Blink/Blink 30", AttributeDataType.Boolean));
            blinkFolder.Properties.Add(new PropertyDescription("Blink 60", "Blink/Blink 60", AttributeDataType.Boolean));
            blinkFolder.Properties.Add(new PropertyDescription("Blink 100", "Blink/Blink 100", AttributeDataType.Boolean));
            blinkFolder.Properties.Add(new PropertyDescription("Blink 500", "Blink/Blink 500", AttributeDataType.Boolean));
            _rootFolder.AddChild(blinkFolder);

            // Quality
            FolderItemDescription qualityFolder = new FolderItemDescription("Quality", true);
            qualityFolder.Properties.Add(new PropertyDescription("Bad Quality 1", "Quality/Bad Quality 1", AttributeDataType.Double));
            qualityFolder.Properties.Add(new PropertyDescription("Bad Quality 2", "Quality/Bad Quality 2", AttributeDataType.Double));
            qualityFolder.Properties.Add(new PropertyDescription("Bad Quality 5", "Quality/Bad Quality 5", AttributeDataType.Double));
            qualityFolder.Properties.Add(new PropertyDescription("Bad Quality 10", "Quality/Bad Quality 10", AttributeDataType.Double));
            qualityFolder.Properties.Add(new PropertyDescription("Bad Quality 30", "Quality/Bad Quality 30", AttributeDataType.Double));
            qualityFolder.Properties.Add(new PropertyDescription("Bad Quality 60", "Quality/Bad Quality 60", AttributeDataType.Double));
            _rootFolder.AddChild(qualityFolder);

            if (_configuredDataItemFolders != null)
            {
                // this needs to be recursive
                foreach (ConfiguredFolderDescription folder in _configuredDataItemFolders.Folders)
                {
                    // Build folder contents
                    FolderItemDescription newFolder = new FolderItemDescription(folder.DisplayName);
                    newFolder = PopulateFolders(folder, newFolder);                   

                    _rootFolder.AddChild(newFolder);
                }
            }

            // the browse call is supposed to populate the children of this DataItemDescription async
            m_WorkerThread = new Thread(new ThreadStart(this.WorkerThreadFunction));
            m_WorkerThread.Name = "Load Data Descriptions";   // looks nice in Output window
            m_WorkerThread.Start();
           
            return SResult.Good;

        }

        private FolderItemDescription PopulateFolders(ConfiguredFolderDescription folder, FolderItemDescription newFolder)
        {          
            foreach (ConfiguredPropertyDescription propDesc in folder.Properties)
            {
                newFolder.Properties.Add(new PropertyDescription(propDesc));
            }


            foreach (ConfiguredFolderDescription folderDesc in folder.SubFolders)
            {
                FolderItemDescription childFolder = PopulateFolders(folderDesc, new FolderItemDescription(folderDesc.DisplayName));

                newFolder.AddChild(childFolder);
            }

            return newFolder;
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

                    if (((SimulatedItem)item.DataItem).TimeElapsed)
                    {
                        ((SimulatedItem)item.DataItem).UpdateData();
                        {
                            item.DataItem.TimeStamp = DateTime.Now;
                            changedItems.Add(item.DataItem);
                        }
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

        // Worker thread function.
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

            DataItemSubscription[] items = _dataItemSubscriptions.ToArray<DataItemSubscription>();

            foreach (DataItemSubscription item in items)
            {
                _dataItemSubscriptions.Remove(item);
            }

            if (_availableDataItems != null)
                _availableDataItems.Clear(); 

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
            // Subscribe to items like 'Analog Items/Ramp 50/Value'
            foreach (DataItemSubscription sub in itemSubscriptions)
            {

                IDataItem item;
                string descId = sub.BrowsePath;
                sub.SResult = SResult.Good;
                string[] descParts = descId.Split('/');

                if (descId.StartsWith("Analog Items/Ramp"))
                {
                    string[] splt = descId.Split('/');
                    double rmapValue = double.Parse(splt[1].Replace("Ramp ", ""));

                    item = new RampDataItem(splt[1], descId, 0.0, rmapValue, 1.0, false);                
                }
                else if (descId.StartsWith("Analog Items/Random"))
                {
                    string[] splt = descId.Split('/');
                    double rmapValue = double.Parse(splt[1].Replace("Random ", ""));

                    item = new RandomDoubleDataItem(splt[1], descId, rmapValue, rmapValue/20.0);                    
                }
                else if (descId.StartsWith("Random String Array/Random"))
                {
                    string[] splt = descId.Split('/');
                    item = new RandomStringArraysDataItem(splt[1], descId);
                }
                else if (descId.StartsWith("Random Two Dimensional Strings/Random"))
                {
                    string[] splt = descId.Split('/');
                    item = new RandomStringArraysDataItem(splt[1], descId, 0,true);
                }
                else if (descId.StartsWith("Random Int Array/Random"))
                {
                    string[] splt = descId.Split('/');
                    item = new RandomIntArrayDataItem(splt[1], descId, 0, 1000);
                }
                else if (descId.StartsWith("Random Two Dimensional Ints/Random"))
                {
                    string[] splt = descId.Split('/');
                    item = new RandomIntArrayDataItem(splt[1], descId, 0, 1000, 0, true);
                }
                else if (descId.StartsWith("Blink/Blink"))
                {
                    string[] splt = descId.Split('/');
                    int seconds = Int32.Parse(splt[1].Replace("Blink ", ""));
                    item = new BlinkDataItem(splt[1], descId, seconds);                    
                }
                else if (descId.StartsWith("Static/Static"))
                {
                    string[] splt = descId.Split('/');
                    item = new StaticDataItem(splt[1], descId, AttributeDataTypeHelper.StringToDataType(splt[1].Replace("Static ", "")));                    
                }
                else if (descId.StartsWith("Quality/Bad Quality"))
                {
                    string[] splt = descId.Split('/');
                    item = new BadQualityDataItem(splt[1], descId, Convert.ToUInt32(splt[1].Replace("Bad Quality ", "")));
                }
                else
                {
                    IDataItem foundItem = null;
                    foreach (ConfiguredFolderDescription folder in ConfiguredDataItemFolders.Folders)
                    {
                        // Look in folders and childfolders recursively until the property is found
                        foundItem = RecursivePropertySearch(folder, descParts);
                    }

                    if (foundItem == null)
                    {
                        item = new SimulatedItem("Invalid Arguement Item", descId);
                        sub.SResult = SResult.Create(2158690304, "StatusCodes.BadInvalidArgument: {0}", descId);
                        continue;
                    }
                    else
                    {
                        item = foundItem;
                    }
                }

                ((SimulatedItem)item).UpdateRate = sub.DesiredUpdateRate;
                sub.DataItem = item;
                _dataItemSubscriptions.Add(sub);
                
            }
                        

            return SResult.Good;
            
        }

        private IDataItem RecursivePropertySearch(ConfiguredFolderDescription folder, string[] pathParts)
        {
            IDataItem dataItem = null;
            foreach (ConfiguredPropertyDescription propDesc in folder.Properties)
            {
                if ((propDesc.BrowsePath == pathParts[0] + "/" + pathParts[1]))
                {
                    return propDesc.DataItem;
                }
            }

            foreach (ConfiguredFolderDescription childFolder in folder.SubFolders)
            {
                dataItem = RecursivePropertySearch(childFolder, pathParts);
            }

            return dataItem;
        }

       
    }
}
