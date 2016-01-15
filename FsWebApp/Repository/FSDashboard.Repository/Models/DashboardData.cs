namespace FsDashboard.Repository.Models
{
    #region

    using System;

    using Newtonsoft.Json;

    #endregion

    [Serializable]
    public class DashboardData
    {
        public Guid Id { get; set; }

        public string Group { get; set; }

        public string Host { get; set; }

        public string Location { get; set; }

        public string Owner { get; set; }

        [JsonIgnore]
        public virtual string Server
        {
            get
            {
                return this.Host;
            }
        }

        public string HostAlias { get; set; }

        public string HostPath { get; set; }

        public string DisplayName { get; set; }

        public string FullName { get; set; }

        public string MonitorName { get; set; }

        [JsonIgnore]
        public virtual string RuleName
        {
            get
            {
                return this.MonitorName;
                ;
            }
        }

        [JsonIgnore]
        public virtual string ServiceName
        {
            get
            {
                return this.MonitorName;
            }
        }

        public string Description { get; set; }

        public DateTime ModificationTime { get; set; }

        public bool? IsMaintenance { get; set; }

        public bool? IsAvailable { get; set; }

        public AlertState? AlertState { get; set; }

        [JsonIgnore]
        public virtual AlertState? HealthState
        {
            get
            {
                return this.AlertState;
            }
        }

        public double Value { get; set; }

        [JsonIgnore]
        public string RawData { get; set; }

        public string Url { get; set; }

        public string SourceConnector { get; set; }
    }
}