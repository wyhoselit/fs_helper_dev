namespace FsWeb.Repository
{
    #region

    using System.Collections.Generic;

    using Foreshow.Helper.Model;

    using FsWeb.Models;
    using FsWeb.Models.ViewModels;

    #endregion

    public partial interface IWebAppRepository
    {
        OperationStatus SaveNagiosConfiguration(NagiosConnectorConfigView nagiosConfig);

        List<NagiosConnectorConfiguration> GetAllNagiosConfigs();

        NagiosConnectorConfigView GetNagiosConfig(int configId);

        OperationStatus DeleteNagiosConfig(NagiosConnectorConfigView nagiosConfig);

        OperationStatus GetNagiosConfigConnectionState(int configId);

        OperationStatus GetNagiosConfigConnectionState(NagiosConnectorConfigView connectorConfig);
    }
}