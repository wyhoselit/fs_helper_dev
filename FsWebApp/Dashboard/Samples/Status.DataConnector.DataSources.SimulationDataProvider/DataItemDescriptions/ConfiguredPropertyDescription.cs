using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using Status.Common.Diagnostics;
using Status.DataConnector.Common;
using Status.DataConnector.Interfaces.Structures;
using System.ComponentModel;

using Status.DataConnector.DataSources.SimulationDataProvider.Common;
using Status.DataConnector.Interfaces;
using Status.DataConnector.DataSources.SimulationDataProvider.DataItemDescriptions;

namespace Status.DataConnector.DataSources.SimulationDataProvider.DataItems
{

    /// <summary>
    /// The configurable property description class with available attributes
    /// </summary>
    public class ConfiguredPropertyDescription : IConfigurable, INotifyPropertyChanged
    {
        public ConfiguredPropertyDescription(string displayName, string browsePath, uint dataType, DataItemKinds dataItemKind = DataItemKinds.Null)
        {
            _displayName = displayName;            
            _browsepath = browsePath;
            _datatype = dataType;
            _dataItemKind = dataItemKind;

            InitializeDataItem();
        }

        public ConfiguredPropertyDescription()
        {

        }

        uint _datatype = 0;
        public uint DataType { get { return _datatype; } set { _datatype = value; } }

        DataItemKinds _dataItemKind = DataItemKinds.Null;
        public DataItemKinds DataItemKind { get { return _dataItemKind; } set { _dataItemKind = value; } }

        IDataItem _dataItem = null;
        public IDataItem DataItem { get { return _dataItem; } set { _dataItem = value; } }

        string _browsepath = null;
        public string BrowsePath { get { return _browsepath; } set { _browsepath = value; } }

        string _displayName = null;
        public string DisplayName { get { return _displayName; } set { _displayName = value; } }

        private void InitializeDataItem()
        {
            switch (DataItemKind)
            {
                case DataItemKinds.RampDataItem:
                    _dataItem = new RampDataItem(DisplayName, BrowsePath, 0.0, 10.0, 1.0, false);
                    break;
                case DataItemKinds.RandomDoubleDataItem:
                    _dataItem = new RandomDoubleDataItem(DisplayName, BrowsePath, 1000.0, 500.0);
                    break;
                case DataItemKinds.RandomIntArrayDataItem:
                    _dataItem = new RandomIntArrayDataItem(DisplayName, BrowsePath, 0, 100, 0, false);
                    break;
                case DataItemKinds.RandomIntRanged:
                    _dataItem = new RandomIntRangedDataItem(DisplayName, BrowsePath, 0, 1000);
                    break;
                default:
                    // Null data item kind
                    break;
            }
        }

        #region INotifyPropertyChanged

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null)
            {
                handler(this, new PropertyChangedEventArgs(propertyName));
            }
        }


        #endregion
    }

}
