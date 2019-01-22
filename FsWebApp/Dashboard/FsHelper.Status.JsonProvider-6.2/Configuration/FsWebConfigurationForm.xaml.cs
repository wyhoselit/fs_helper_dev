using System;
using System.Reflection;
using System.Windows.Controls;
using log4net;
using Status.Common.Diagnostics;
using Status.DataConnector.Interfaces;
using Status.Resources.StatusResources;

namespace FsHelper.Status.JsonProvider.Configuration
{
    /// <summary>
    ///     Interaction logic for FsWebConfigurationForm.xaml
    /// </summary>
    public partial class FsWebConfigurationForm : UserControl
    {
        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private FsWebJsonProvider _dataJsonProvider;

        public FsWebConfigurationForm()
        {
            try
            {
                Logger.Debug("FsWebConfigurationForm: Init");
                InitializeComponent();

                Logger.Debug("FsWebConfigurationForm: Init Completed");
            }
            catch (Exception exp)
            {
                Logger.Error("FsWebConfigurationForm: Error", exp);
            }
        }

        public IDataProvider DataJsonProvider
        {
            get { return _dataJsonProvider; }
            set
            {
                _dataJsonProvider = value as FsWebJsonProvider;
                DataContext = _dataJsonProvider;
            }
        }

        public event EventHandler IsDirtyChanged;
        //public void Connect(int connectionId, object target)
        //{
        //   Logger.Debug($"Call Connect: id: {connectionId}, target: {target.ToJson()}");
        //    //throw new NotImplementedException();
        //}

        internal bool Save()
        {
            try
            {
                _dataJsonProvider.DisplayName = txtDataProviderName.Text;
                _dataJsonProvider.UpdateRate = Convert.ToUInt32(txtUpdateRate.Text);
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