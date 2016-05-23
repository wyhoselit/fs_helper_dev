using System.Runtime.Serialization;

namespace FsDashboard.Model
{
    #region

    using System;

    using Newtonsoft.Json;

    #endregion

    [Serializable]
    public class DashboardData
    {
        private string _serverHost;

        private string _monitorServiceRule;

        private AlertState? _alertHealthState;

        public Guid Guid { get; set; }

        public int IntId { get; set; }

        public string Group { get; set; }

        public string Host
        {
            get
            {
                return _serverHost;
            }
            set
            {
                _serverHost = value;
            }
        }
        [JsonIgnore]
        [IgnoreDataMember]
        public virtual string Server
        {
            get
            {
                return _serverHost;
            }
            set
            {
                _serverHost = value;
            }
        }

        public string Location { get; set; }

        public string Owner { get; set; }


        public string HostAlias { get; set; }

        public string HostPath { get; set; }

        public string DisplayName { get; set; }

        public string FullName { get; set; }

        public string MonitorName
        {
            get
            {
                return _monitorServiceRule;
            }
            set
            {
                _monitorServiceRule = value;
            }
        }

        [JsonIgnore]
        [IgnoreDataMember]
        public virtual string RuleName
        {
            get
            {
                return _monitorServiceRule;
            }
            set
            {
                _monitorServiceRule = value;
            }
        }

        [JsonIgnore]
        [IgnoreDataMember]
        public virtual string ServiceName
        {
            get
            {
                return _monitorServiceRule;
            }
            set
            {
                _monitorServiceRule = value;
            }
        }

        public string Description { get; set; }

        public DateTime ModificationTime { get; set; }
        

        public bool? InMaintenance { get; set; }

        public bool? IsAvailable { get; set; }

        public AlertState? AlertState
        {
            get
            {
                return _alertHealthState;
            }
            set
            {
                _alertHealthState = value;
            }
        }

        [JsonIgnore]
        [IgnoreDataMember]
        public virtual AlertState? HealthState
        {
            get
            {
                return _alertHealthState;
            }
            set
            {
                _alertHealthState = value;
            }
        }

        public double Value { get; set; }

        [JsonIgnore]
        [IgnoreDataMember]
        public string RawData { get; set; }

        public string Url { get; set; }

        public string SourceConnector { get; set; }
    }
}