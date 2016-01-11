// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FsDashboardView.cs" company="">
//   
// </copyright>
// <summary>
//   The fs dashboard view.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace FsDashboard.Model
{
    #region

    using System;

    using Foreshow.Helper;

    using Newtonsoft.Json;

    #endregion

    /// <summary>
    ///     The fs dashboard view.
    /// </summary>
    public class FsDashboardView
    {
        public FsDashboardView()
        {
            Group = string.Empty;
            Host = string.Empty;
            Owner = string.Empty;
            Location = string.Empty;
            HostAlias = string.Empty;
            HostPath = string.Empty;
            DisplayName = string.Empty;
            FullName = string.Empty;
            MonitorName = string.Empty;
            Description = string.Empty;
            AlertStateColor = string.Empty;
            Value = -1;
            RawData = string.Empty;
            SourceConnector = string.Empty;
            Url = string.Empty;
            AlertState = -1;
        }

        /// <summary>
        ///     Gets or sets the group.
        /// </summary>
        public string Group { get; set; }

        /// <summary>
        ///     Gets or sets the host.
        /// </summary>
        public string Host { get; set; }

        /// <summary>
        ///     Gets or sets the owner.
        /// </summary>
        public string Owner { get; set; }

        /// <summary>
        ///     Gets or sets the location.
        /// </summary>
        public string Location { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether is hidden.
        /// </summary>
        public bool IsHidden { get; set; }

        /// <summary>
        ///     Gets the visibility.
        /// </summary>
        [JsonIgnore]
        public virtual string Visibility
        {
            get
            {
                return IsHidden ? "Collapsed" : "Visible";
            }
        }

        [JsonIgnore]
        public virtual int Opacity
        {
            get
            {
                return IsHidden ? 0 : 1;
            }
        }

        /// <summary>
        ///     Gets the server.
        /// </summary>
        [JsonIgnore]
        public virtual string Server
        {
            get
            {
                return this.Host;
            }
        }

        /// <summary>
        ///     Gets or sets the host alias.
        /// </summary>
        public string HostAlias { get; set; }

        /// <summary>
        ///     Gets or sets the host path.
        /// </summary>
        public string HostPath { get; set; }

        /// <summary>
        ///     Gets or sets the display name.
        /// </summary>
        public string DisplayName { get; set; }

        /// <summary>
        ///     Gets or sets the full name.
        /// </summary>
        public string FullName { get; set; }

        /// <summary>
        ///     Gets or sets the rule name.
        /// </summary>
        public string MonitorName { get; set; }

        /// <summary>
        ///     Gets the rule name.
        /// </summary>
        [JsonIgnore]
        public virtual string RuleName
        {
            get
            {
                return MonitorName;
            }
        }

        /// <summary>
        ///     Gets the service name.
        /// </summary>
        [JsonIgnore]
        public virtual string ServiceName
        {
            get
            {
                return this.MonitorName;
            }
        }

        /// <summary>
        ///     Gets or sets the description.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        ///     Gets or sets the modification time.
        /// </summary>
        public DateTime ModificationTime { get; set; }

        /// <summary>
        ///     Gets the modification time display.
        /// </summary>
        [JsonIgnore]
        public string ModificationTimeDisplay
        {
            get
            {
                return ModificationTime.ToRelativeDateString();
            }
        }

        /// <summary>
        ///     Gets or sets a value indicating whether is maintenance.
        /// </summary>
        public bool? IsMaintenance { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether is available.
        /// </summary>
        public bool? IsAvailable { get; set; }

        /// <summary>
        ///     Gets or sets the alert state.
        /// </summary>
        public double? AlertState { get; set; }

        /// <summary>
        ///     Gets or sets the alert state color.
        /// </summary>
        public string AlertStateColor { get; set; }

        /// <summary>
        ///     Gets the health state.
        /// </summary>
        [JsonIgnore]
        public virtual double? HealthState
        {
            get
            {
                return this.AlertState;
            }
        }

        /// <summary>
        ///     Gets or sets the value.
        /// </summary>
        public double Value { get; set; }

        /// <summary>
        ///     Gets the value display.
        /// </summary>
        [JsonIgnore]
        public string ValueDisplay
        {
            get
            {
                return Value.ToDisplayNumber(string.Empty, 1000).Trim();
            }
        }

        /// <summary>
        ///     Gets or sets the raw data.
        /// </summary>
        public string RawData { get; set; }

        /// <summary>
        ///     Gets or sets the url.
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        ///     Gets or sets the source connector.
        /// </summary>
        public string SourceConnector { get; set; }
    }
}