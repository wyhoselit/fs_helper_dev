using System.Collections.Generic;
using System.Linq;
using Foreshow.Helper;
using FsDashboard.Model.ViewModel;
using FsWeb.Repository.FsConnector;

namespace FsWeb.Repository
{
    public partial class WebAppRepository
    {
        public FsConnectorStateView GetFsConnectorStateView()
        {
            var fsConnectorInfos = new List<FsConnectorInfo>();

            fsConnectorInfos.AddRange(
                GetAllNagiosConfigs().Select(s => s.ToFsConnectorInfo()).ToList()
                );
            fsConnectorInfos.AddRange(
                GetAllScomConnectorConfigurations().Select(s => s.ToFsConnectorInfo()).ToList()
                );

            fsConnectorInfos.AddRange(
                GetAllNetiqConnectorConfigurations().Select(s => s.ToFsConnectorInfo()).ToList()
                );

            var stateView = new FsConnectorStateView(fsConnectorInfos) {FsWebVersion = Version.ToString()};

            //Logger.Debug($"GetFsConnectorStateView: {stateView.ToJson()}");
            return stateView;
        }
    }
}