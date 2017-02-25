using Status.DataConnector.DataSources.SimulationDataProvider.Common;
using Status.DataConnector.DataSources.SimulationDataProvider.DataItemDescriptions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Status.DataConnector.DataSources.SimulationDataProvider.DataItems
{
    public class ConfiguredFolderDescription : IConfigurable, INotifyPropertyChanged
    {

        public ConfiguredFolderDescription(string displayName)
        {
            _displayName = displayName;

            _properties = new List<ConfiguredPropertyDescription>();
        }

        public ConfiguredFolderDescription(string displayName, ConfiguredPropertyDescription[] propDescs, ConfiguredFolderDescription[] subFolders)
        {
            _displayName = displayName;
            Properties = propDescs;
            
            if(subFolders != null)
            {
                SubFolders = subFolders;
            }
        }

        public ConfiguredFolderDescription()
        {

        }

        List<ConfiguredPropertyDescription> _properties = new List<ConfiguredPropertyDescription>();
        public ConfiguredPropertyDescription[] Properties 
        { 
            get { return _properties.ToArray(); } 
            set 
            {
                _properties.Clear();

                if(value != null)
                {
                    _properties.AddRange(value);
                }
            } 
        }

        List<ConfiguredFolderDescription> _subFolders = new List<ConfiguredFolderDescription>();
        public ConfiguredFolderDescription[] SubFolders 
        {
            get { return _subFolders.ToArray(); }
            set
            {
                _subFolders.Clear();
                if(value != null)
                {
                    _subFolders.AddRange(value);
                }
            }
        }

        string _displayName = null;
        public string DisplayName { get { return _displayName; } set { _displayName = value; } }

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

        /// <summary>
        /// Method to publicly interface with the private subfolders list
        /// </summary>
        /// <param name="configurable"></param>
        public void Add(IConfigurable configurable)
        {
            if (configurable is ConfiguredPropertyDescription)
            {
                ConfiguredPropertyDescription propDesc = configurable as ConfiguredPropertyDescription;
                _properties.Add(propDesc);
            }
            else if(configurable is ConfiguredFolderDescription)
            {
                ConfiguredFolderDescription folderDesc = configurable as ConfiguredFolderDescription;
                _subFolders.Add(folderDesc);
            }
        }

        #endregion
    }
}
