// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FsDashboardView.cs" company="">
//   
// </copyright>
// <summary>
//   The fs dashboard view.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace FsDashboard.Model.ViewModel
{
    #region

    using System;
    using System.Collections.Generic;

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
            this.Group = string.Empty;
            this.Host = string.Empty;
            this.Owner = string.Empty;
            this.Location = string.Empty;
            this.HostAlias = string.Empty;
            this.HostPath = string.Empty;
            this.DisplayName = string.Empty;
            this.FullName = string.Empty;
            this.MonitorName = string.Empty;
            this.Description = string.Empty;
            this.AlertStateColor = string.Empty;
            this.Value = -1;
            this.RawData = string.Empty;
            this.SourceConnector = string.Empty;
            this.Url = string.Empty;
            this.AlertState = -1;
            this.InMaintenance = false;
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
                return this.IsHidden ? "Collapsed" : "Visible";
            }
        }

        [JsonIgnore]
        public virtual int Opacity
        {
            get
            {
                return this.IsHidden ? 0 : 1;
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
                return this.MonitorName;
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
        
        public string ModificationTimeDisplay
        {
            get
            {
                return this.ModificationTime.ToRelativeShortString();
            }
        }

        public double AgeInSecond
        {
            get
            {
                return DateTime.Now.Subtract(ModificationTime).TotalSeconds;
            }
        }

        /// <summary>
        ///     Gets or sets a value indicating whether is maintenance.
        /// </summary>
        public bool? InMaintenance { get; set; }


        public string InMaintenanceColor { get; set; }

        public string IsAvailableColor { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether is available.
        /// </summary>
        public bool? IsAvailable { get; set; }

        /// <summary>
        ///     Gets or sets the alert state.
        /// </summary>
        public double? AlertState { get; set; }

        public string AlertStateDesc { get; set; }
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
                return this.Value.ToDisplayNumber(string.Empty, 1000).Trim();
            }
        }

        /// <summary>
        ///     Gets or sets the raw data.
        /// </summary>
        [JsonIgnore]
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