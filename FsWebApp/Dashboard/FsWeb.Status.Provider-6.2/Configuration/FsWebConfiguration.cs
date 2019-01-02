using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Reflection;
using System.Windows;
using Foreshow.Helper;
using log4net;
using Status.DataConnector.Interfaces;
using Status.Common.Diagnostics;
using Opc.Ua;
using Status.Resources.CommonResources;

namespace FsWeb.Status.Provider.Configuration
{
    #region

    

    #endregion

    [Export(typeof (IDataProviderConfiguration))]
    public class FsWebConfiguration : IDataProviderConfiguration
    {
        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private FsWebConfigurationForm _configurationForm;

        /// <summary>
        ///     The _is dirty.
        /// </summary>
        private bool _isDirty = false;

        /// <summary>
        ///     The create default provider.
        /// </summary>
        /// <param name="name">
        ///     The name.
        /// </param>
        /// <returns>
        ///     The <see cref="IDataProvider" />.
        /// </returns>
        public IDataProvider CreateDefaultProvider(string name)
        {
            
            try
            {
                var provider = new FsWebProvider
                {
                    DisplayName = "FsWebApiProvider",
                    ProviderTypeId = Id,
                    
                };
                Logger.Debug($"CreateDefaultProvider: {provider.ToJson()}");
                return provider;
            }
            catch (Exception exp)
            {
                Logger.Error("CreateDefaultProvider Error:", exp);
                return new FsWebProvider
                {
                    DisplayName = "FsWebApiProvider",
                    ProviderTypeId = Id
                };
            }
        }

        /// <summary>
        ///     Gets the display name.
        /// </summary>
        public string DisplayName => "Foreshow WebApi Provider";

        //public string ProviderVersion => $"FsWebApi Provider V: {FsWebProvider.Version}";

        /// <summary>
        ///     The get configuration gui.
        /// </summary>
        /// <param name="gui">
        ///     The gui.
        /// </param>
        /// <param name="dataProvider">
        ///     The data provider.
        /// </param>
        /// <returns>
        ///     The <see cref="SResult" />.
        /// </returns>
        public SResult GetConfigurationGUI(out FrameworkElement gui, IDataProvider dataProvider)
        {
            Logger.Debug($"GetConfigurationGUI: {dataProvider.ToJson()}");
            try
            {
                if (dataProvider.IsNull())
                {
                    gui = null;
                    Logger.Error($"GetConfigurationGUI: is null");
                    return SResult.Create(StatusCodes.BadInvalidArgument, CommonStrings.VALUE_CANNOT_BE_NULL);
                }

                _configurationForm = new FsWebConfigurationForm
                {
                    DataProvider = dataProvider
                };
                _configurationForm.DataProvider.PropertyChanged += DataProvider_PropertyChanged;
                gui = _configurationForm;
                return SResult.Good;
            }
            catch (Exception exp)
            {
                Logger.Error($"GetConfigurationGUI Error: {dataProvider.ToJson()}",exp);
                gui = null;
                return SResult.Create(exp, "GetConfigurationGUI Error", dataProvider.DisplayName);
            }
            
        }

        /// <summary>
        ///     Gets the id.
        /// </summary>
        public string Id => "F9741784-9EB7-467A-BF2A-889697417849";

        /// <summary>
        ///     Gets or sets a value indicating whether is dirty.
        /// </summary>
        public bool IsDirty
        {
            get { return _isDirty; }

            set
            {
                _isDirty = value;
                if (IsDirtyChanged.IsNull())
                {
                    IsDirtyChanged(this, new EventArgs());
                }
            }
        }

        public string CategoryName => "Foreshow";
        public bool IsLocalOnlyProvider  => false;
        public bool UseLocalTimeStamp { get; }

        public event EventHandler IsDirtyChanged;

        private void DataProvider_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            IsDirty = true;
        }

        public override string ToString()
        {
            return DisplayName;
        }
    }
}