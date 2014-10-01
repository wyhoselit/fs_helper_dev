using MM.Monitor.Client;
using Version = MM.Monitor.Client.Version;

namespace Foreshow.Pulseway.Plugin.SCOM
{
    public class ScomHealthStateView : ClientPlugin
    {
        private const int Major = 1;
        private const int Minor = 2;
        private const int Revision = 2014102201;

        public override string GetPluginName()
        {
            return "Foreshow SCOM HealthState Plugin";
        }

        public override string GetPluginDescription()
        {
            return "Foreshow Plugin for SCOM HealthState";
        }

        public override Version GetPluginVersion()
        {
            var v = new Version(
                major: Major
               , minor: Minor
               , revision: Revision
                );
            return v;
        }
    }
}