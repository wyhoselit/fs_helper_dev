using System;
using System.Runtime.Serialization;
using Foreshow.Helper;
using Newtonsoft.Json;

namespace FsDashboard.Model
{

    #region

    #endregion

    [Serializable]
    public class DashboardData
    {
        private AlertState? _alertHealthState;
        private string _description;
        private string _displayName;
        private string _fullName;
        private string _group;
        private string _hostAlias;
        private string _hostPath;
        private string _location;
        private string _monitorServiceRule;
        private string _owner;
        private string _serverHost;
        public Guid Guid { get; set; }
        public int IntId { get; set; }

        public string Group
        {
            get { return _group; }
            set { _group = value.UrlUnescape(); }
        }

        public string Host
        {
            get { return _serverHost; }
            set { _serverHost = value.UrlUnescape(); }
        }

        [JsonIgnore]
        [IgnoreDataMember]
        public virtual string Server
        {
            get { return _serverHost; }
            set { _serverHost = value.UrlUnescape(); }
        }

        public string Location
        {
            get { return _location; }
            set { _location = value.UrlUnescape(); }
        }

        public string Owner
        {
            get { return _owner; }
            set { _owner = value.UrlUnescape(); }
        }

        public string HostAlias
        {
            get { return _hostAlias; }
            set { _hostAlias = value.UrlUnescape(); }
        }

        public string HostPath
        {
            get { return _hostPath; }
            set { _hostPath = value.UrlUnescape(); }
        }

        public string DisplayName
        {
            get { return _displayName; }
            set { _displayName = value.UrlUnescape(); }
        }

        public string FullName
        {
            get { return _fullName; }
            set { _fullName = value.UrlUnescape(); }
        }

        public string MonitorName
        {
            get { return _monitorServiceRule; }
            set { _monitorServiceRule = value.UrlUnescape(); }
        }

        [JsonIgnore]
        [IgnoreDataMember]
        public virtual string RuleName
        {
            get { return _monitorServiceRule; }
            set { _monitorServiceRule = value.UrlUnescape(); }
        }

        [JsonIgnore]
        [IgnoreDataMember]
        public virtual string ServiceName
        {
            get { return _monitorServiceRule; }
            set { _monitorServiceRule = value.UrlUnescape(); }
        }

        public string Description
        {
            get { return _description; }
            set { _description = value.UrlUnescape(); }
        }

        public DateTime ModificationTime { get; set; }
        public bool? InMaintenance { get; set; }
        public bool? IsAvailable { get; set; }

        public AlertState? AlertState
        {
            get { return _alertHealthState; }
            set { _alertHealthState = value; }
        }

        [JsonIgnore]
        [IgnoreDataMember]
        public virtual AlertState? HealthState
        {
            get { return _alertHealthState; }
            set { _alertHealthState = value; }
        }

        public double Value { get; set; }

        [JsonIgnore]
        [IgnoreDataMember]
        public string RawData { get; set; }

        public string Url { get; set; }
        public string SourceConnector { get; set; }
    }
}