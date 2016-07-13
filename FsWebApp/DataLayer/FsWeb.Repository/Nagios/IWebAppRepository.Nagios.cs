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

        List<NagiosConnectorConfiguration> GetAllNagiosConfigsWithFilters();

        OperationStatus DeleteNagiosConfig(NagiosConnectorConfigView nagiosConfig);
        OperationStatus DeleteNagiosConfig(int configId);

        OperationStatus GetNagiosConfigConnectionState(int configId);

        OperationStatus GetNagiosConfigConnectionState(NagiosConnectorConfigView connectorConfig);
        
    }
}