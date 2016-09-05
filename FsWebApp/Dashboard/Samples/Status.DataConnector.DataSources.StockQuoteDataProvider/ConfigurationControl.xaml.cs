using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Status.Common.Diagnostics;
using Status.DataConnector.Interfaces;
using Status.Resources.CommonResources;
using Status.Resources.StatusResources;

namespace Status.DataConnector.DataSources.StockQuoteProvider
{
    /// <summary>
    /// The Configuration GUI for the Simulation Data Provider
    /// </summary>
    public partial class ConfigurationControl : UserControl
    {
        public ConfigurationControl()
        {
            InitializeComponent();            
        }


        StockQuoteProvider _dataProvider = null;
        public event EventHandler IsDirtyChanged;



        /// <summary>
        /// The simulation data provider being configured
        /// </summary>
        public IDataProvider DataProvider 
        {
            get 
            {
                return _dataProvider;  
            }
            set 
            {
                _dataProvider = value as StockQuoteProvider;
                this.DataContext = _dataProvider;
            } 
        }

        internal bool Save()
        {
            try
            {
                _dataProvider.DisplayName = txtDataProviderName.Text;
                _dataProvider.UpdateRate = Convert.ToUInt32(txtUpdateRate.Text);                 
                return true;
            }
            catch (Exception ex)
            {                
                SResult.Create(ex, StatusStrings.UNABLE_TO_SAVE_PROVIDER, "").ShowMessage();
                return false;
            }
        }
    }
}
