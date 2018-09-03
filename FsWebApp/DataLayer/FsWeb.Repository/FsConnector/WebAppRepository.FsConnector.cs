using System.Collections.Generic;
using System.Linq;
using Foreshow.Helper;
using FsDashboard.Model.ViewModel;
using FsWeb.Repository.Connectors.Zabbix.Helpers;
using FsWeb.Repository.FsConnector;

namespace FsWeb.Repository
{
    public partial class WebAppRepository
    {
        public FsConnectorStateView GetFsConnectorStateView()
        {
            var fsConnectorInfos = new List<FsConnectorInfo>();
            //Logger.Debug($"GetFsConnectorStateView: Add Nagios");
            fsConnectorInfos.AddRange(
                GetAllNagiosConfigs().Select(s => s.ToFsConnectorInfo()).ToList()
                );
            //Logger.Debug($"GetFsConnectorStateView: Add Scom");
            fsConnectorInfos.AddRange(
                GetAllScomConnectorConfigurations().Select(s => s.ToFsConnectorInfo()).ToList()
                );

            //Logger.Debug($"GetFsConnectorStateView: Add NetIQ");
            fsConnectorInfos.AddRange(
                GetAllNetiqConnectorConfigurations().Select(s => s.ToFsConnectorInfo()).ToList()
                );

            //Logger.Debug($"GetFsConnectorStateView: Add Zabbix");
            fsConnectorInfos.AddRange(
                GetAllZabbixConnectorConfigurations().Select(s => s.ToFsConnectorInfo()).ToList()
                );

            var stateView = new FsConnectorStateView(fsConnectorInfos) {FsWebVersion = Version.ToString()};

            //Logger.Debug($"GetFsConnectorStateView: {stateView.ToJson()}");
            return stateView;
        }
    }
}