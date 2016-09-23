namespace FsWeb.Models
{
    #region

    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.IO;

    using Foreshow.Helper;

    #endregion

    public class ScomConnectorConfiguration : IConnectorStatus
    {
        private string _scomDbDataSource;

        private bool _scomDbIntegradeSecurity;

        private string _scomDbDatabase;

        private string _scomDbUsername;

        private string _scomDbPassword;

        private long _cacheDbMinute;

        private string _cacheFolder = string.Empty;

        private bool _active;

        private bool _collectHealthState;

        private bool _collectPerformance;

        private bool _collectAlert;

        private DateTime _lastUpdateTime;
        private string _scomWebUrl;

        [Key]
        public int Id { get; set; }

        public string ScomDbDataSource
        {
            get
            {
                return this._scomDbDataSource;
            }
            set
            {
                this.SetPropertyField("ScomDbDataSource", ref this._scomDbDataSource, value);
            }
        }

        public bool ScomDbIntegratedSerurity
        {
            get
            {
                return this._scomDbIntegradeSecurity;
                ;
            }
            set
            {
                this.SetPropertyField("ScomDbIntegratedSerurity", ref this._scomDbIntegradeSecurity, value);
            }
        }

        public string ScomDbDatabase
        {
            get
            {
                return this._scomDbDatabase;
            }
            set
            {
                this.SetPropertyField("ScomDbDatabase", ref this._scomDbDatabase, value);
            }
        }

        public string ScomDbUsername
        {
            get
            {
                return this._scomDbUsername;
            }
            set
            {
                this.SetPropertyField("ScomDbUsername", ref this._scomDbUsername, value);
            }
        }

        public string ScomDbPassword
        {
            get
            {
                return this._scomDbPassword;
            }
            set
            {
                this.SetPropertyField("ScomDbPassword", ref this._scomDbPassword, value);
            }
        }

        public string ScomWebUrl
        {
            get
            {
                return this._scomWebUrl;
            }
            set
            {
                this.SetPropertyField("ScomWebUrl", ref this._scomWebUrl, value);
            }
        }

        public long CacheDatabaseMinute
        {
            get
            {
                return this._cacheDbMinute;
            }
            set
            {
                this.SetPropertyField("CacheDatabaseMinute", ref this._cacheDbMinute, value);
            }
        }

        public string CacheFolder
        {
            get
            {
                return _cacheFolder;
            }
            set
            {
                //Logger.Debug("FsNagiosConfiguration set CacheFolder: " + value);
                this.SetPropertyField("CacheFolder", ref this._cacheFolder, value);
            }
        }

        public bool IsComplete
        {
            get
            {
                if (this._scomDbDataSource.IsEmpty() || this._scomDbDatabase.IsEmpty())
                {
                    return false;
                }
                if (this._scomDbIntegradeSecurity)
                {
                    return true;
                }

                if (this._scomDbUsername.IsEmpty() && this._scomDbPassword.IsEmpty())
                {
                    return false;
                }

                return true;
            }
        }

        public bool Active
        {
            get
            {
                return _active;
            }
            set
            {
                SetPropertyField("Active", ref _active, value);
            }
        }

        public bool CollectPerformance
        {
            get
            {
                return _collectPerformance;
            }
            set
            {
                SetPropertyField("CollectPerformance", ref _collectPerformance, value);
            }
        }

        public bool CollectHealthState
        {
            get
            {
                return _collectHealthState;
            }
            set
            {
                SetPropertyField("CollectHealthState", ref _collectHealthState, value);
            }
        }

        public bool CollectAlert
        {
            get
            {
                return _collectAlert;
            }
            set
            {
                SetPropertyField("CollectAlert", ref _collectAlert, value);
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

        public DateTime LastUpdateTime
        {
            get
            {
                return _lastUpdateTime;
            }
            set
            {
                SetPropertyField("LastUpdateTime", ref _lastUpdateTime, value);
            }
        }

        public int NumberOfStatus { get; set; }

        public DateTime LastStatusTime { get; set; }

        public int NumberOfPerformance { get; set; }

        public DateTime LastPerformanceTime { get; set; }

        public int NumberOfAlert { get; set; }

        public DateTime LastAlertTime { get; set; }

        public int NumberOfRetry { get; set; }

        public bool CanConnect { get; set; }

        public string Message { get; set; }

        public string ExceptionMessage { get; set; }
    }
}