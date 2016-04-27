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

namespace FsWeb.Status.Provider.Configuration
{
    using System.Reflection;

    using global::Status.Common.Diagnostics;
    using global::Status.DataConnector.Interfaces;
    using global::Status.Resources.StatusResources;

    using log4net;

    /// <summary>
    /// Interaction logic for FsWebConfigurationForm.xaml
    /// </summary>
    public partial class FsWebConfigurationForm : UserControl
    {
        //private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private FsWebProvider _dataProvider = null;

        public event EventHandler IsDirtyChanged;

        public FsWebConfigurationForm()
        {
            InitializeComponent();
        }

        public void Connect(int connectionId, object target)
        {
            throw new NotImplementedException();
        }

        public IDataProvider DataProvider
        {
            get
            {
                return _dataProvider;
            }
            set
            {
                _dataProvider = value as FsWebProvider;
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
