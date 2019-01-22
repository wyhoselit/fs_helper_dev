using System.Collections.Generic;
using System.Linq;
using FsDashboard.Model.ViewModel;
using FsWeb.Repository.Connectors.Icinga.Helpers;
using FsWeb.Repository.Connectors.Zabbix.Helpers;
using FsWeb.Repository.FsConnector;

namespace FsWeb.Repository
{
    public partial class WebAppRepository
    {
        //todo: change to public and update from connector.
        public List<FsConnectorInfo> FsConnectorInfos = new List<FsConnectorInfo>();

        public FsConnectorStateView GetFsConnectorStateView()
        {
            var fsConnectorInfos = new List<FsConnectorInfo>();
            //Logger.Debug($"GetFsConnectorStateView: Add Nagios");
            if (FsModules
                  .Exists(w => w.ModuleName == NagiosModule && w.IsEnabled))
            {
                fsConnectorInfos.AddRange(
                GetAllNagiosConfigsInMemory().Select(s => s.ToFsConnectorInfo()).ToList()
                );
            }
            

            if (FsModules
                  .Exists(w => w.ModuleName == ScomModule && w.IsEnabled))
            {
                //Logger.Debug($"GetFsConnectorStateView: Add Scom");
                fsConnectorInfos.AddRange(
                GetAllScomConnectorConfigurationsInMemory().Select(s => s.ToFsConnectorInfo()).ToList()
                );
            }

            if (FsModules
                  .Exists(w => w.ModuleName == NetiqModule && w.IsEnabled))
            {
                //Logger.Debug($"GetFsConnectorStateView: Add NetIQ");
                fsConnectorInfos.AddRange(
                GetAllNetiqConnectorConfigurationsInMemory().Select(s => s.ToFsConnectorInfo()).ToList()
                );
            }

            if (FsModules
                  .Exists(w => w.ModuleName == ZabbixModule && w.IsEnabled))
            {
                //Logger.Debug($"GetFsConnectorStateView: Add Zabbix");
                fsConnectorInfos.AddRange(
                GetAllZabbixConnectorConfigurationsInMemory().Select(s => s.ToFsConnectorInfo()).ToList()
                );
            }
            if (FsModules
                  .Exists(w => w.ModuleName == IcingaModule && w.IsEnabled))
            {
                fsConnectorInfos.AddRange(
                GetAllIcingaConnectorConfiguations().Select(s => s.ToFsConnectorInfo()).ToList()
                );
            }
            var stateView = new FsConnectorStateView(fsConnectorInfos) {FsWebVersion = Version.ToString()};

            //Logger.Debug($"GetFsConnectorStateView: {stateView.ToJson()}");
            return stateView;
        }
    }
}