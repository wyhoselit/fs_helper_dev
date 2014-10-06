using Foreshow.Helper.Model.SCOM;
using MM.Monitor.Client;

namespace Foreshow.Pulseway.Plugin.SCOM.Helper
{
    public static class PulsewayExtensions
    {
        public static SimpleItemStyle ToSimpleItemStyle(this SCOMHealthState scomHealthState)
        {
            switch (scomHealthState)
            {
                case SCOMHealthState.Error:
                    return SimpleItemStyle.ERROR;

                case SCOMHealthState.Warning:
                    return SimpleItemStyle.WARNING;

                default:
                    return SimpleItemStyle.INFORMATION;
            }
        }
    }
}