using Foreshow.Helper.Model.SCOM;
using Microsoft.EnterpriseManagement.Configuration;
using Microsoft.EnterpriseManagement.Monitoring;

namespace Foreshow.Helper.SCOM.Helper
{
    public static class SCOMExtensions
    {
        public static HealthStateView ToHealthStateView(this MonitoringObject value)
        {
            var healthStateView = new HealthStateView()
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