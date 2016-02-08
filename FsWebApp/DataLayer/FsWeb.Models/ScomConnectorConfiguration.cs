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
        private string _scomDataSource;

        private bool _scomIntegradeSecurity;

        private string _scomDatabase;

        private string _scomUsername;

        private string _scomPassword;

        private TimeSpan _cacheDatabaseTime;

        private string _cacheFolder = string.Empty;

        private bool _active;

        private bool _collectHealthState;

        private bool _collectPerformance;

        private bool _collectAlert;

        private DateTime _lastUpdateTime;

        [Key]
        public int Id { get; set; }

        public string ScomDataSource
        {
            get
            {
                return this._scomDataSource;
            }
            set
            {
                this.SetPropertyField("ScomDataSource", ref this._scomDataSource, value);
            }
        }

        public bool ScomIntegratedSerurity
        {
            get
            {
                return this._scomIntegradeSecurity;
                ;
            }
            set
            {
                this.SetPropertyField("ScomIntegratedSerurity", ref this._scomIntegradeSecurity, value);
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
                this.SetPropertyField("ScomDatabase", ref this._scomDatabase, value);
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
                this.SetPropertyField("ScomUsername", ref this._scomUsername, value);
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
                this.SetPropertyField("ScomPassword", ref this._scomPassword, value);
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
                this.SetPropertyField("CacheDatabaseTime", ref this._cacheDatabaseTime, value);
            }
        }

        public string CacheFolder
        {
            get
            {
                return Path.GetFullPath(this._cacheFolder);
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
                if (this._scomDataSource.IsEmpty() || this._scomDatabase.IsEmpty())
                {
                    return false;
                }
                if (this._scomIntegradeSecurity)
                {
                    return true;
                }

                if (this._scomUsername.IsEmpty() && this._scomPassword.IsEmpty())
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

        public int NumberOfPerformance { get; set; }

        public int NumberOfAlert { get; set; }

        public int NumberOfRetry { get; set; }

        public bool CanConnect { get; set; }
    }
}