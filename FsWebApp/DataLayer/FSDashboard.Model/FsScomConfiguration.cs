using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Reflection;
using Foreshow.Helper;
using FSHelper.Scom.Model;
using log4net;

namespace FsDashboard.Model
{
    public class FsScomConfiguration
    {
        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private TimeSpan _cacheDatabaseTime;
        private string _cacheFolder = string.Empty;
        private string _scomDatabase;
        private string _scomDataSource;
        private bool _scomIntegradeSecurity;
        private string _scomPassword;
        private string _scomUsername;
        private string _scomWebUrl;

        public FsScomConfiguration()
            : this(string.Empty, string.Empty)
        {
        }

        public FsScomConfiguration(string datasource,
            string database,
            bool integratedSecurity = true,
            string username = "",
            string password = "")
        {
            _scomDataSource = datasource;
            _scomDatabase = database;
            _scomUsername = username;
            _scomIntegradeSecurity = integratedSecurity;
            _scomPassword = password.Encrypt();
            _cacheFolder = Path.Combine(Path.GetTempPath(), ".Cache");
            _cacheDatabaseTime = TimeSpan.FromMinutes(3);
        }

        public string ScomDataSource
        {
            get { return _scomDataSource; }
            set { SetPropertyField("ScomDataSource", ref _scomDataSource, value); }
        }

        public bool ScomIntegratedSerurity
        {
            get
            {
                return _scomIntegradeSecurity;
                ;
            }
            set { SetPropertyField("ScomIntegratedSerurity", ref _scomIntegradeSecurity, value); }
        }

        public string ScomDatabase
        {
            get { return _scomDatabase; }
            set { SetPropertyField("ScomDatabase", ref _scomDatabase, value); }
        }

        public string ScomWebUrl
        {
            get { return _scomWebUrl; }
            set { SetPropertyField("ScomWebUrl", ref _scomWebUrl, value); }
        }

        public string ScomUsername
        {
            get { return _scomUsername; }
            set { SetPropertyField("ScomUsername", ref _scomUsername, value); }
        }

        public string ScomPassword
        {
            get { return _scomPassword; }
            set { SetPropertyField("ScomPassword", ref _scomPassword, value); }
        }

        public TimeSpan CacheDatabaseTime
        {
            get { return _cacheDatabaseTime; }
            set { SetPropertyField("CacheDatabaseTime", ref _cacheDatabaseTime, value); }
        }

        public ScomPerformanceDataFilter DefaultServiceStateFilter { get; set; }
        public ScomPerformanceDataFilter DefaultPerformanceFilter { get; set; }

        public string CacheFolder
        {
            get { return Path.GetFullPath(_cacheFolder); }
            set
            {
                //Logger.Debug("FsNagiosConfiguration set CacheFolder: " + value);
                SetPropertyField("CacheFolder", ref _cacheFolder, value);
            }
        }

        public bool IsComplete
        {
            get
            {
                if (_scomDataSource.IsEmpty() || _scomDatabase.IsEmpty())
                    return false;
                if (_scomIntegradeSecurity) return true;

                if (_scomUsername.IsEmpty() && _scomPassword.IsEmpty()) return false;

                return true;
            }
        }

        #region PropertyChanged

        protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            var handler = PropertyChanged;
            if (handler != null)
            {
                handler(this, e);
            }
        }

        protected void SetPropertyField<T>(string propertyName, ref T field, T newValue)
        {
            if (!EqualityComparer<T>.Default.Equals(field, newValue))
            {
                field = newValue;
                OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        #endregion
    }
}