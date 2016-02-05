using Foreshow.Helper.Model.SCOM;
using Microsoft.EnterpriseManagement.Configuration;
using Microsoft.EnterpriseManagement.Monitoring;

namespace Foreshow.Helper.SCOM.Helper
{
    public static class SCOMExtensions
    {
        /// <summary>
        ///     MonitoringObject To the health state view.
        /// </summary>
        /// <param name="value">MonitoringObject.</param>
        /// <returns>HealthStateView</returns>
        public static HealthStateView ToHealthStateView(this MonitoringObject value)
        {
            var healthStateView = new HealthStateView
            {
                Id = value.Id,
                DisplayName = value.DisplayName,
                FullName = value.FullName,
                Name = value.Name,
                Path = value.Path,
                IsAvailable = value.IsAvailable,
                AvailabilityLastModified = value.AvailabilityLastModified,
                SCOMHealthState = value.HealthState.ToSCOMHealthState(),
                StateLastModified = value.StateLastModified,
                InMaintenanceMode = value.InMaintenanceMode,
                MaintenanceModeLastModified = value.MaintenanceModeLastModified,
                IsManaged = value.IsManaged,
            };

            return healthStateView;
        }

        /// <summary>
        ///     HealthState To the state of the scom health.
        /// </summary>
        /// <param name="value">HealthState.</param>
        /// <returns>SCOMHealthState</returns>
        public static SCOMHealthState ToSCOMHealthState(this HealthState value)
        {
            switch (value)
            {
                case HealthState.Error:
                    return SCOMHealthState.Error;

                case HealthState.Success:
                    return SCOMHealthState.Success;

                case HealthState.Warning:
                    return SCOMHealthState.Warning;

                default:
                case HealthState.Uninitialized:
                    return SCOMHealthState.Uninitialized;
            }
        }

        /// <summary>
        ///     SCOM Healthstate To the state of the health.
        /// </summary>
        /// <param name="value">SCOMHealthState.</param>
        /// <returns>HealthState</returns>
        public static HealthState ToHealthState(this SCOMHealthState value)
        {
            switch (value)
            {
                case SCOMHealthState.Success:
                    return HealthState.Success;

                case SCOMHealthState.Warning:
                    return HealthState.Warning;

                case SCOMHealthState.Error:
                    return HealthState.Error;

                case SCOMHealthState.Uninitialized:
                default:
                    return HealthState.Uninitialized;
            }
        }
    }
}