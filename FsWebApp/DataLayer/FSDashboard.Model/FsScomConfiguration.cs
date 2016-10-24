namespace FsDashboard.Repository
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.IO;
    using System.Reflection;

    using Foreshow.Helper;

    using FSHelper.Scom.Model;

    using log4net;
    
    public class FsScomConfiguration
    {
        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        
        private string _scomDataSource;

        private bool _scomIntegradeSecurity;

        private string _scomDatabase;

        private string _scomUsername;

        private string _scomPassword;

        private TimeSpan _cacheDatabaseTime;

        private string _cacheFolder = string.Empty;
        private string _scomWebUrl;

        public FsScomConfiguration()
            :this(string.Empty,string.Empty)
        {
         }

        public FsScomConfiguration(string datasource,
            string database,
            bool integratedSecurity = true,
            string username ="",
            string password ="")
        {
            this._scomDataSource = datasource;
            this._scomDatabase = database;
            this._scomUsername = username;
            this._scomIntegradeSecurity = integratedSecurity;
            this._scomPassword = password.Encrypt();
            this._cacheFolder = Path.Combine(Path.GetTempPath(), ".Cache");
            this._cacheDatabaseTime = TimeSpan.FromMinutes(3);
        }

        public string ScomDataSource
        {
            get
            {
                return this._scomDataSource;
            }
            set
            {
                this.SetPropertyField("ScomDataSource", ref  this._scomDataSource, value);
            }
        }

        public bool ScomIntegratedSerurity
        {
            get
            {
                return this._scomIntegradeSecurity;;
            }
            set
            {
                this.SetPropertyField("ScomIntegratedSerurity", ref  this._scomIntegradeSecurity, value);
            }
        }

        public string ScomDatabase
        {
            get
            {
                return this._scomDatabase;
            }
            set
            {
                this.SetPropertyField("ScomDatabase", ref  this._scomDatabase, value);
            }
        }

        public string ScomWebUrl
        {
            get
            {
                return _scomWebUrl;
            }
            set
            {
                SetPropertyField("ScomWebUrl", ref _scomWebUrl, value);
            }
        }
        public string ScomUsername
        {
            get
            {
                return this._scomUsername;
            }
            set
            {
                this.SetPropertyField("ScomUsername", ref  this._scomUsername, value);
            }
        }

        public string ScomPassword
        {
            get
            {
                return this._scomPassword;
            }
            set
            {
                this.SetPropertyField("ScomPassword", ref  this._scomPassword, value);
            }
        }

        public TimeSpan CacheDatabaseTime
        {
            get
            {
                return this._cacheDatabaseTime;
            }
            set
            {
                this.SetPropertyField("CacheDatabaseTime", ref  this._cacheDatabaseTime, value);
            }
        }

        public ScomPerformanceDataFilter DefaultServiceStateFilter { get; set; }
        public ScomPerformanceDataFilter DefaultPerformanceFilter { get; set; }

        public string CacheFolder
        {
            get
            {
                return Path.GetFullPath(this._cacheFolder);
            }
            set
            {
                //Logger.Debug("FsNagiosConfiguration set CacheFolder: " + value);
                this.SetPropertyField("CacheFolder", ref  this._cacheFolder, value);
            }
        }

        public bool IsComplete
        {
            get
            {
                if (this._scomDataSource.IsEmpty() || this._scomDatabase.IsEmpty()) 
                    return false;
                if(this._scomIntegradeSecurity) return true;

                if (this._scomUsername.IsEmpty() && this._scomPassword.IsEmpty()) return false;

                return true;
            }
        }

        #region PropertyChanged
        protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            PropertyChangedEventHandler handler = this.PropertyChanged;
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
                this.OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged; 
        #endregion
    }
}
