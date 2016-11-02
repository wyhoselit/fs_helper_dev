namespace FsWeb.Models
{
    #region

    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    using Foreshow.Helper;

    #endregion

    public class NetiqConnectorConfiguration : IConnectorStatus
    {
        private string _netiqDbDataSource;

        private bool _netiqDbIntegradeSecurity;

        private string _netiqDbDatabase;

        private string _netiqDbUsername;

        private string _netiqDbPassword;

        private long _cacheDbMinute;

        private string _cacheFolder = string.Empty;

        private bool _active;

        private bool _collectHealthState;

        private bool _collectPerformance;

        private bool _collectAlert;

        private DateTime _lastUpdateTime;
        private double _outedateHours;

        [Key]
        public int Id { get; set; }

        public string NetiqDbDataSource
        {
            get
            {
                return this._netiqDbDataSource;
            }
            set
            {
                this.SetPropertyField("NetiqDbDataSource", ref this._netiqDbDataSource, value);
            }
        }

        public bool NetiqDbIntegratedSerurity
        {
            get
            {
                return this._netiqDbIntegradeSecurity;
                ;
            }
            set
            {
                this.SetPropertyField("NetiqDbIntegratedSerurity", ref this._netiqDbIntegradeSecurity, value);
            }
        }

        public string NetiqDbDatabase
        {
            get
            {
                return this._netiqDbDatabase;
            }
            set
            {
                this.SetPropertyField("NetiqDbDatabase", ref this._netiqDbDatabase, value);
            }
        }

        public string NetiqDbUsername
        {
            get
            {
                return this._netiqDbUsername;
            }
            set
            {
                this.SetPropertyField("NetiqDbUsername", ref this._netiqDbUsername, value);
            }
        }

        public string NetiqDbPassword
        {
            get
            {
                return this._netiqDbPassword;
            }
            set
            {
                this.SetPropertyField("netiqDbPassword", ref this._netiqDbPassword, value);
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
                if (this._netiqDbDataSource.IsEmpty() || this._netiqDbDatabase.IsEmpty())
                {
                    return false;
                }
                if (this._netiqDbIntegradeSecurity)
                {
                    return true;
                }

                if (this._netiqDbUsername.IsEmpty() && this._netiqDbPassword.IsEmpty())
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

        //public double OutdateHours
        //{
        //    get
        //    {
        //        return _outedateHours;
        //    }
        //    set
        //    {
        //        SetPropertyField("OutdateHours", ref _outedateHours, value);
        //    }
        //}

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