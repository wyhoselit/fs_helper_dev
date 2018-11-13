// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FsDashboardView.cs" company="">
//   
// </copyright>
// <summary>
//   The fs dashboard view.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System;
using Foreshow.Helper;

namespace FsDashboard.Model.ViewModel
{

    #region

    #endregion

    /// <summary>
    ///     The fs dashboard view.
    /// </summary>
    [Serializable]
    public class FsDashboardView
    {
        public int Row { get; set; }
        public string Widget { get; set; } = string.Empty;

        /// <summary>
        ///     Gets or sets the group.
        /// </summary>
        public string Group { get; set; } = string.Empty;

        public string TopGroup { get; set; } = string.Empty;

        /// <summary>
        ///     Gets or sets the host.
        /// </summary>
        public string Host { get; set; } = string.Empty;

        /// <summary>
        ///     Gets or sets the owner.
        /// </summary>
        public string Owner { get; set; } = string.Empty;

        /// <summary>
        ///     Gets or sets the location.
        /// </summary>
        public string Location { get; set; } = string.Empty;

        /// <summary>
        ///     Gets or sets a value indicating whether is hidden.
        /// </summary>
        public bool IsHidden { get; set; } = true;

        /// <summary>
        ///     Gets the visibility.
        /// </summary>
        public virtual string Visibility => IsHidden ? "Collapsed" : "Visible";

        public virtual int Opacity => IsHidden ? 0 : 1;

        /// <summary>
        ///     Gets the server.
        /// </summary>
        public virtual string Server => Host;

        /// <summary>
        ///     Gets or sets the host alias.
        /// </summary>
        public string HostAlias { get; set; } = string.Empty;

        /// <summary>
        ///     Gets or sets the host path.
        /// </summary>
        public string HostPath { get; set; } = string.Empty;

        /// <summary>
        ///     Gets or sets the display name.
        /// </summary>
        public string DisplayName { get; set; } = string.Empty;

        /// <summary>
        ///     Gets or sets the full name.
        /// </summary>
        public string FullName { get; set; } = string.Empty;

        /// <summary>
        ///     Gets or sets the rule name.
        /// </summary>
        public string MonitorName { get; set; } = string.Empty;

        /// <summary>
        ///     Gets the rule name.
        /// </summary>
        public virtual string RuleName => MonitorName;

        /// <summary>
        ///     Gets the service name.
        /// </summary>
        public virtual string ServiceName => MonitorName;

        /// <summary>
        ///     Gets or sets the description.
        /// </summary>
        public string Description { get; set; } = string.Empty;

        public DateTime UpdateTime { get; set; } = DateTime.Now;
        public string UpdateTimeDisplay => $"{UpdateTime.ToString("HH:mm")} ({UpdateTime.ToRelativeShortString()})";
        public string UpdateTimeAge => UpdateTime.ToRelativeShortString();

        /// <summary>
        ///     Gets or sets the modification time.
        /// </summary>
        public DateTime ModificationTime { get; set; }

        /// <summary>
        ///     Gets the modification time display.
        /// </summary>
        public string ModificationTimeDisplay
            => $"{ModificationTime.ToString("HH:mm")} ({ModificationTime.ToRelativeShortString()})";

        public string ModificationTimeAge => ModificationTime.ToRelativeShortString();
        public double AgeInSecond => DateTime.Now.Subtract(ModificationTime).TotalSeconds;

        /// <summary>
        ///     Gets or sets a value indicating whether is maintenance.
        /// </summary>
        public bool? InMaintenance { get; set; } = false;

        public string InMaintenanceColor { get; set; }
        public string IsAvailableColor { get; set; } = string.Empty;

        /// <summary>
        ///     Gets or sets a value indicating whether is available.
        /// </summary>
        public bool? IsAvailable { get; set; } = false;

        /// <summary>
        ///     Gets or sets the alert state.
        /// </summary>
        public double? AlertState { get; set; } = 100;

        public string AlertStateDesc { get; set; } = string.Empty;

        /// <summary>
        ///     Gets or sets the alert state color.
        /// </summary>
        public string AlertStateColor { get; set; } = string.Empty;

        public virtual string AlertStateTextColor
        {
            get
            {
                if (AlertStateColor.IsEmpty()) return string.Empty;
                return AlertStateColor.ToInvertColor();
            }
        }

        /// <summary>
        ///     Gets the health state.
        /// </summary>
        public double? HealthState { get; set; } = 100;

        public string HealthStateDesc { get; set; } = string.Empty;

        /// <summary>
        ///     Gets or sets the alert state color.
        /// </summary>
        public string HealthStateColor { get; set; } = string.Empty;

        public virtual string HealthStateTextColor
        {
            get
            {
                if (HealthStateColor.IsEmpty()) return string.Empty;
                return HealthStateColor.ToInvertColor();
            }
        }

        public virtual bool IsMonitored
        {
            get
            {
                var isMonitored = true;
                if (InMaintenance.HasValue
                    && InMaintenance.Value) isMonitored = false;
                if (IsAvailable.HasValue
                    && !IsAvailable.Value) isMonitored = false;
                return isMonitored;
            }
        }

        public double IsMonitoredOpacity => IsMonitored ? 1 : 0.6;

        /// <summary>
        ///     Gets or sets the value.
        /// </summary>
        public double Value { get; set; } = -1;

        /// <summary>
        ///     Gets the value display.
        /// </summary>
        public string ValueDisplay { get; set; } = string.Empty;

        /// <summary>
        ///     Gets or sets the raw data.
        /// </summary>
        public string RawData { get; set; } = string.Empty;

        /// <summary>
        ///     Gets or sets the url.
        /// </summary>
        public string Url { get; set; } = string.Empty;

        public string ExternalKey { get; set; } = string.Empty;
        public string FsKey { get; set; } = string.Empty;

        /// <summary>
        ///     Gets or sets the source connector.
        /// </summary>
        public string SourceConnector { get; set; } = string.Empty;
    }
}