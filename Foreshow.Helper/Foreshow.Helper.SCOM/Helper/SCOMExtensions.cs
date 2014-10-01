using Foreshow.Helper.Model.SCOM;
using Microsoft.EnterpriseManagement.Configuration;

namespace Foreshow.Helper.SCOM.Helper
{
    public static class SCOMExtensions
    {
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