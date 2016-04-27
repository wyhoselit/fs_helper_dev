namespace FsWeb.Status.Provider.Configuration
{
    #region

    using System;
    using System.ComponentModel;
    using System.ComponentModel.Composition;
    using System.Reflection;
    using System.Windows;

    using Foreshow.Helper;

    using global::Status.Common.Diagnostics;
    using global::Status.DataConnector.Interfaces;
    using global::Status.Resources.CommonResources;

    using log4net;

    using Opc.Ua;

    #endregion

    [Export(typeof(IDataProviderConfiguration))]
    public class FsWebConfiguration :IDataProviderConfiguration
    {
        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private FsWebConfigurationForm _configurationForm;

        /// <summary>
        ///     The _is dirty.
        /// </summary>
        private bool _isDirty;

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
            var provider = new FsWebProvider();
            provider.DisplayName = name;
            provider.ProviderTypeId = this.Id;
            return provider;
        }

        /// <summary>
        /// Gets the display name.
        /// </summary>
        public string DisplayName
        {
            get
            {
                return "Foreshow WebApi Provider";
            }
        }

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
            if (dataProvider.IsNull())
            {
                gui = null;
                return SResult.Create(StatusCodes.BadInvalidArgument, CommonStrings.VALUE_CANNOT_BE_NULL);
            }

            _configurationForm = new FsWebConfigurationForm();
            _configurationForm.DataProvider = dataProvider;
            _configurationForm.DataProvider.PropertyChanged += DataProvider_PropertyChanged;
            gui = _configurationForm;
            return SResult.Good;
        }

        private void DataProvider_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            IsDirty = true;
        }

        /// <summary>
        ///     Gets the id.
        /// </summary>
        public string Id
        {
            get
            {
                return "F9741784-9EB7-467A-BF2A-889697417849";
            }
        }

        /// <summary>
        ///     Gets or sets a value indicating whether is dirty.
        /// </summary>
        public bool IsDirty
        {
            get
            {
                return _isDirty;
            }

            set
            {
                _isDirty = value;
                if (IsDirtyChanged.IsNull())
                {
                    IsDirtyChanged(this, new EventArgs());
                }
            }
        }

        public string CategoryName
        {
            get
            {
                return "Foreshow";
            }
        }

        public override string ToString()
        {
            return DisplayName;
        }

        public event EventHandler IsDirtyChanged;
    }
}