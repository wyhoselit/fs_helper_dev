using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Foreshow.Helper;

namespace FsWeb.Models
{
    #region

    

    #endregion

    public class ScomConnectorConfiguration : IConnectorStatus
    {
        private bool _active;
        private long _cacheDbMinute;
        private string _cacheFolder = string.Empty;
        private bool _collectAlert;
        private bool _collectHealthState;
        private bool _collectPerformance;
        private DateTime _lastUpdateTime;
        private string _scomDbDatabase;
        private string _scomDbDataSource;
        private bool _scomDbIntegradeSecurity;
        private string _scomDbPassword;
        private string _scomDbUsername;
        private string _scomWebUrl;

        [Key]
        public int Id { get; set; }

        public string ScomDbDataSource
        {
            get { return _scomDbDataSource; }
            set { SetPropertyField("ScomDbDataSource", ref _scomDbDataSource, value); }
        }

        public bool ScomDbIntegratedSerurity
        {
            get
            {
                return _scomDbIntegradeSecurity;
                ;
            }
            set { SetPropertyField("ScomDbIntegratedSerurity", ref _scomDbIntegradeSecurity, value); }
        }

        public string ScomDbDatabase
        {
            get { return _scomDbDatabase; }
            set { SetPropertyField("ScomDbDatabase", ref _scomDbDatabase, value); }
        }

        public string ScomDbUsername
        {
            get { return _scomDbUsername; }
            set { SetPropertyField("ScomDbUsername", ref _scomDbUsername, value); }
        }

        public string ScomDbPassword
        {
            get { return _scomDbPassword; }
            set { SetPropertyField("ScomDbPassword", ref _scomDbPassword, value); }
        }

        public string ScomWebUrl
        {
            get { return _scomWebUrl; }
            set { SetPropertyField("ScomWebUrl", ref _scomWebUrl, value); }
        }

        public long CacheDatabaseMinute
        {
            get { return _cacheDbMinute; }
            set { SetPropertyField("CacheDatabaseMinute", ref _cacheDbMinute, value); }
        }

        public string CacheFolder
        {
            get { return _cacheFolder; }
            set
            {
                SetPropertyField("CacheFolder", ref _cacheFolder, value);
            }
        }

        public virtual bool IsComplete
        {
            get
            {
                if (_scomDbDataSource.IsEmpty() || _scomDbDatabase.IsEmpty())
                {
                    return false;
                }
                if (_scomDbIntegradeSecurity)
                {
                    return true;
                }

                if (_scomDbUsername.IsEmpty() && _scomDbPassword.IsEmpty())
                {
                    return false;
                }

                return true;
            }
        }

        public bool Active
        {
            get { return _active; }
            set { SetPropertyField("Active", ref _active, value); }
        }

        public bool CollectPerformance
        {
            get { return _collectPerformance; }
            set { SetPropertyField("CollectPerformance", ref _collectPerformance, value); }
        }

        public bool CollectHealthState
        {
            get { return _collectHealthState; }
            set { SetPropertyField("CollectHealthState", ref _collectHealthState, value); }
        }

        public bool CollectAlert
        {
            get { return _collectAlert; }
            set { SetPropertyField("CollectAlert", ref _collectAlert, value); }
        }
        [NotMapped]
        public DateTime LastUpdateTime
        {
            get { return _lastUpdateTime; }
            set { SetPropertyField("LastUpdateTime", ref _lastUpdateTime, value); }
        }
        [NotMapped]
        public int NumberOfStatus { get; set; }
        [NotMapped]
        public DateTime LastStatusTime { get; set; }
        [NotMapped]
        public DateTime CacheStatusTime { get; set; }

        [NotMapped]
        public int NumberOfPerformance { get; set; }
        [NotMapped]
        public DateTime LastPerformanceTime { get; set; }
        [NotMapped]
        public DateTime CachePerformanceTime { get; set; }

        [NotMapped]
        public int NumberOfAlert { get; set; }
        [NotMapped]
        public DateTime LastAlertTime { get; set; }
        [NotMapped]
        public DateTime CacheAlertTime { get; set; }

        [NotMapped]
        public int NumberOfRetry { get; set; }
        [NotMapped]
        public bool CanConnect { get; set; }
        [NotMapped]
        public string Message { get; set; }
        [NotMapped]
        public string ExceptionMessage { get; set; }

        [NotMapped]
        public string StatusOperationMessage { get; set; }

        [NotMapped]
        public string PerformanceOperationMessage { get; set; }

        [NotMapped]
        public string AlertOperationMessage { get; set; }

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