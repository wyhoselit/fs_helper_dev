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
        private AlertState? _alertState;
        private string _description;
        private string _displayName;
        private string _fullName;
        private string _group;
        private AlertState? _healthState;
        private string _hostAlias;
        private string _hostPath;
        private string _location;
        private string _monitorServiceRule;
        private string _owner;
        private string _serverHost;
        private string _topGroup;
        private string _widget;
        public string FsKey { get; set; }
        public string ExternalKey { get; set; }
        public Guid Guid { get; set; }
        public int IntId { get; set; }

        public string Widget
        {
            get { return _widget; }
            set { _widget = value.UrlUnescape(); }
        }

        public string Group
        {
            get { return _group; }
            set { _group = value.UrlUnescape(); }
        }

        public string TopGroup
        {
            get { return _topGroup; }
            set { _topGroup = value.UrlUnescape(); }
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

        [IgnoreDataMember]
        public virtual string RuleName
        {
            get { return _monitorServiceRule; }
            set { _monitorServiceRule = value.UrlUnescape(); }
        }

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
        public DateTime UpdateTime { get; set; }
        public bool? InMaintenance { get; set; }
        public bool? IsAvailable { get; set; }

        public AlertState? AlertState
        {
            get { return _alertState; }
            set { _alertState = value; }
        }

        public virtual AlertState? HealthState
        {
            get { return _healthState; }
            set { _healthState = value; }
        }

        public double Value { get; set; }
        public double? LowValue { get; set; }
        public double? MiddleValue { get; set; }
        public double? HighValue { get; set; }
        public string Formula { get; set; }

        [IgnoreDataMember]
        public string RawData { get; set; }

        public string Url { get; set; }
        public string SourceConnector { get; set; }
    }
}