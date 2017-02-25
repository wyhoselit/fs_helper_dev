using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Opc.Ua;
using Status.Common.Diagnostics;
using Status.DataConnector.Interfaces;
using System.ComponentModel.Composition;
using Status.Resources.CommonResources;
using Status.Resources.StatusResources;

namespace Status.DataConnector.DataSources.SimulationDataProvider
{
    /// <summary>
    /// This is the main class for configuring the data provider
    /// </summary>
    [Export(typeof(IDataProviderConfiguration))]
    public class SimulationProviderConfiguration : IDataProviderConfiguration
    {

        /////////////////////////////// IMPORTANT ///////////////////////////////
        // ensure that this assembly is in the DataProvidersAssemblies Folder and that all of its dependencies
        // live in the EXE dir of the config app, not the DataProvisersAssemblies folder.
                 

        public event EventHandler IsDirtyChanged;

        ConfigurationControl _configurationControl = null;

         /// <summary>
        /// A unique ID representing this type of data source
        /// </summary>
        public string Id 
        {
            get
            {
                return "928A6C27-0AE7-4602-9C54-85869EB11F2C"; // unique
            }
        }
        
        public string DisplayName
        {
            get { return "Data Simulation Provider Delay"; }
        }

        public string CategoryName { get; } = "StatusBug";

        private bool _isDirty = false;

        public bool IsDirty
        {
            get { return _isDirty; }
            set 
            {
                _isDirty = value;

                if (IsDirtyChanged != null)
                {
                    IsDirtyChanged(this, new EventArgs());
                }
            }
        }


        public SResult GetConfigurationGUI(out FrameworkElement gui, IDataProvider dataProvider)
        {
            if (dataProvider == null)
            {
                gui = null;
                
                return SResult.Create(StatusCodes.BadInvalidArgument, CommonStrings.VALUE_CANNOT_BE_NULL);                
            }

           _configurationControl = new ConfigurationControl();           
           _configurationControl.DataProvider = dataProvider;
           _configurationControl.DataProvider.PropertyChanged += DataProvider_PropertyChanged;
           gui = _configurationControl;
           return SResult.Good;
        }

        void DataProvider_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            IsDirty = true;
        }
       
       
        public IDataProvider CreateDefaultProvider(string name)
        {
            SimulationProvider provider = new SimulationProvider();
            provider.DisplayName = name;
            provider.ProviderTypeId = this.Id;
            return provider;
        }


        public override string ToString()
        {
            return DisplayName;
        }
    }
}
