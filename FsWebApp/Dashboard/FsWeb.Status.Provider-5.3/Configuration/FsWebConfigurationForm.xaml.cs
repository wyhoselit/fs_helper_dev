using System;
using System.Windows.Controls;
using Status.Common.Diagnostics;
using Status.DataConnector.Interfaces;
using Status.Resources.StatusResources;

namespace FsWeb.Status.Provider.Configuration
{
    /// <summary>
    ///     Interaction logic for FsWebConfigurationForm.xaml
    /// </summary>
    public partial class FsWebConfigurationForm : UserControl
    {
        //private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private FsWebProvider _dataProvider;

        public FsWebConfigurationForm()
        {
            InitializeComponent();
        }

        public IDataProvider DataProvider
        {
            get { return _dataProvider; }
            set
            {
                _dataProvider = value as FsWebProvider;
                DataContext = _dataProvider;
            }
        }

        public event EventHandler IsDirtyChanged;

        public void Connect(int connectionId, object target)
        {
            throw new NotImplementedException();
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