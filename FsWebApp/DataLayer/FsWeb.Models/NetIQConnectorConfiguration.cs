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

    public class NetiqConnectorConfiguration : IConnectorStatus
    {
        private bool _active;
        private long _cacheDbMinute;
        private string _cacheFolder = string.Empty;
        private bool _collectAlert;
        private bool _collectHealthState;
        private bool _collectPerformance;
        private DateTime _lastUpdateTime;
        private string _netiqDbDatabase;
        private string _netiqDbDataSource;
        private bool _netiqDbIntegradeSecurity;
        private string _netiqDbPassword;
        private string _netiqDbUsername;
        private double _outedateHours;

        [NotMapped] public DateTime LastAlertUpdateTime = DateTime.MinValue;

        [NotMapped] public DateTime LastHealthStateUpdateTime = DateTime.MinValue;

        [NotMapped] public DateTime LastPerformanceUpdateTime = DateTime.MinValue;

        [Key]
        public int Id { get; set; }

        public string NetiqDbDataSource
        {
            get { return _netiqDbDataSource; }
            set { SetPropertyField("NetiqDbDataSource", ref _netiqDbDataSource, value); }
        }

        public bool NetiqDbIntegratedSerurity
        {
            get
            {
                return _netiqDbIntegradeSecurity;
                ;
            }
            set { SetPropertyField("NetiqDbIntegratedSerurity", ref _netiqDbIntegradeSecurity, value); }
        }

        public string NetiqDbDatabase
        {
            get { return _netiqDbDatabase; }
            set { SetPropertyField("NetiqDbDatabase", ref _netiqDbDatabase, value); }
        }

        public string NetiqDbUsername
        {
            get { return _netiqDbUsername; }
            set { SetPropertyField("NetiqDbUsername", ref _netiqDbUsername, value); }
        }

        public string NetiqDbPassword
        {
            get { return _netiqDbPassword; }
            set { SetPropertyField("netiqDbPassword", ref _netiqDbPassword, value); }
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
                //Logger.Debug("FsNagiosConfiguration set CacheFolder: " + value);
                SetPropertyField("CacheFolder", ref _cacheFolder, value);
            }
        }

        [NotMapped]
        public virtual bool IsComplete
        {
            get
            {
                if (_netiqDbDataSource.IsEmpty() || _netiqDbDatabase.IsEmpty())
                {
                    return false;
                }
                if (_netiqDbIntegradeSecurity)
                {
                    return true;
                }

                if (_netiqDbUsername.IsEmpty() && _netiqDbPassword.IsEmpty())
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

        public double OutdateHours
        {
            get { return _outedateHours; }
            set { SetPropertyField("OutdateHours", ref _outedateHours, value); }
        }

        public bool CollectPerformance
        {
            get { return _collectPerformance; }
            set { SetPropertyField("CollectPerformance", ref _collectPerformance, value); }
        }

        //[NotMapped]
        //public bool IsUpdatingPerformance = false;


        public bool CollectHealthState
        {
            get { return _collectHealthState; }
            set { SetPropertyField("CollectHealthState", ref _collectHealthState, value); }
        }

        //[NotMapped]
        //public bool IsUpdatingHealthState = false;

        public bool CollectAlert
        {
            get { return _collectAlert; }
            set { SetPropertyField("CollectAlert", ref _collectAlert, value); }
        }

        //[NotMapped]
        //public bool IsUpdatingAlert = false;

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
        public string StatusOperationMessage { get; set; }

        [NotMapped]
        public int NumberOfPerformance { get; set; }

        [NotMapped]
        public DateTime LastPerformanceTime { get; set; }

        [NotMapped]
        public DateTime CachePerformanceTime { get; set; }
        [NotMapped]
        public string PerformanceOperationMessage { get; set; }

        [NotMapped]
        public int NumberOfAlert { get; set; }

        [NotMapped]
        public DateTime LastAlertTime { get; set; }

        [NotMapped]
        public DateTime CacheAlertTime { get; set; }
        [NotMapped]
        public string AlertOperationMessage { get; set; }

        [NotMapped]
        public int NumberOfRetry { get; set; }

        [NotMapped]
        public bool CanConnect { get; set; }

        [NotMapped]
        public string Message { get; set; }

        [NotMapped]
        public string ExceptionMessage { get; set; }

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