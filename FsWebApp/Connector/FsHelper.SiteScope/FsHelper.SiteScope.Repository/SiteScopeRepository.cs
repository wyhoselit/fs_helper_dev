using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsHelper.SiteScope.Model;
using FsHelper.SiteScope.Repository.SiteScopeDataApi;
using log4net;

namespace FsHelper.SiteScope.Repository
{
    public partial class SiteScopeRepository
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly SiteScopeConfiguration _configuration;
        /// <summary>
        ///     The _cache data.
        /// </summary>
        //private ICache _cacheData = new InMemoryCache(MethodBase.GetCurrentMethod().Name);

        private TimeSpan _cacheTimeSpan;

        private OperationStatus _repoOperationStatus = new OperationStatus { Status = true };


        public OperationStatus RepoOperationStatus => _repoOperationStatus;

        public SiteScopeRepository()
            : this(new SiteScopeConfiguration())
        {
        }

        public SiteScopeRepository(SiteScopeConfiguration config)
        {
            if (config == null)
            {
                Logger.Error("SiteScopeConfiguration: Sitescope Setting is null?");
                throw new ArgumentException("Sitescope not defined.");
            }
            _configuration = config;
            _configuration.PropertyChanged += _configuration_PropertyChanged;

            _cacheTimeSpan = TimeSpan.FromSeconds(2);
        }

        public SiteScopeConfiguration SiteScopeConfiguration => _configuration;

        private void _configuration_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            OnPropertyChanged(new PropertyChangedEventArgs("SiteScopeConfiguration"));
        }

        #region PropertyChanged

        /// <summary>
        ///     The on property changed.
        /// </summary>
        /// <param name="e">
        ///     The e.
        /// </param>
        protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            var handler = PropertyChanged;
            handler?.Invoke(this, e);
        }

        /// <summary>
        ///     The set property field.
        /// </summary>
        /// <param name="propertyName">
        ///     The property name.
        /// </param>
        /// <param name="field">
        ///     The field.
        /// </param>
        /// <param name="newValue">
        ///     The new value.
        /// </param>
        /// <typeparam name="T">
        /// </typeparam>
        protected void SetPropertyField<T>(string propertyName, ref T field, T newValue)
        {
            if (!EqualityComparer<T>.Default.Equals(field, newValue))
            {
                field = newValue;
                OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
            }
        }

        /// <summary>
        ///     The property changed.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        #endregion
    }
}