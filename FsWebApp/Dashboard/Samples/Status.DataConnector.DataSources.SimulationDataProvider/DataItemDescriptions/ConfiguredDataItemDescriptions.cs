using Status.DataConnector.DataSources.SimulationDataProvider.DataItems;
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;
using System.Windows.Markup;

using System.Xaml;
using System.Activities.XamlIntegration;

namespace Status.DataConnector.DataSources.SimulationDataProvider.DataItems
{
    /// <summary>
    /// This class is for serializing the information to recreate a FolderItemDescription and its contents
    /// </summary>
    public class ConfiguredDataItemDescriptions
    {

        public ConfiguredDataItemDescriptions(List<ConfiguredFolderDescription> foldersToSerialize)
        {
            _folders = foldersToSerialize;
        }

        public ConfiguredDataItemDescriptions()
        {
        
        }

        public ConfiguredDataItemDescriptions(ConfiguredFolderDescription[] folders)
        {
            _folders = folders.ToList();
        }

        private List<ConfiguredFolderDescription> _folders = new List<ConfiguredFolderDescription>();
        public ConfiguredFolderDescription[] Folders
        {
            get { return _folders.ToArray(); }
            set
            {
                _folders.Clear();

                if (value != null)
                {
                    _folders.AddRange(value);
                }
            }
        }
    }
}
