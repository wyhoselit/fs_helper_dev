using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Foreshow.Helper;

namespace FsWeb.Models
{
    public class SitescopeConnectorConfiguration : IConnectorStatus
    {
        private bool _active;
        private double _ageInMinute;
        private long _cacheDbMinute;
        //private bool _collectAlert;
        private bool _collectHealthState;
        private bool _collectPerformance;
        private DateTime _lastUpdateTime;
        private string _password;
        private string _server;
        private string _username;

        [Key]
        public int Id { get; set; }

        public string Server
        {
            get { return _server; }
            set { SetPropertyField("SiteScopeServer", ref _server, value); }
        }

        public string Username
        {
            get { return _username; }
            set { SetPropertyField("SiteScopeUsername", ref _username, value); }
        }

        public string Password
        {
            get { return _password; }
            set { SetPropertyField("SiteScopePassword", ref _password, value); }
        }

        public double AgeInMinute
        {
            get { return _ageInMinute; }
            set { SetPropertyField("AgeInMinute", ref _ageInMinute, value); }
        }

        public long CacheDatabaseMinute
        {
            get { return _cacheDbMinute; }
            set { SetPropertyField("CacheDatabaseMinute", ref _cacheDbMinute, value); }
        }

        public virtual bool IsComplete
        {
            get
            {
                if (_server.IsEmpty() || _username.IsEmpty() || _password.IsEmpty())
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
        //Connection Status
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