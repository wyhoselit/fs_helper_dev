using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FsWeb.Models
{
    [Table("GConnectorConfigs")]
    public class GeneralConnectorConfiguation : IConnectorStatus
    {
        private bool _active;
        private bool _collectHealthState;
        private bool _collectPerformance;
        private string _config;
        private float _cacheDataMinute;

        [Key]
        public int Id { get; set; }

        public string Type { get; set; }

        public string Config
        {
            get { return _config; }
            set { SetPropertyField("Config", ref _config, value); }
        }

        public bool Active
        {
            get { return _active; }
            set { SetPropertyField("Active", ref _active, value); }
        }

        public float CacheDataMinute
        {
            get { return _cacheDataMinute; }
            set { SetPropertyField("CacheDataMinute", ref _cacheDataMinute, value); }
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

        [NotMapped]
        public DateTime LastUpdateTime { get; set; }

        [NotMapped]
        public int NumberOfData { get; set; }

        [NotMapped]
        public int NumberOfStatus { get; set; }
        [NotMapped]
        public DateTime LastDataTime { get; set; }

        [NotMapped]
        public DateTime CacheDataTime { get; set; }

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

        public virtual  string ConfigId()
        {
            return $"{Id}-{Config}";
        }

        #region PropertyChanged

        protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            //http://stackoverflow.com/questions/2246777/raise-an-event-whenever-a-propertys-value-changed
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