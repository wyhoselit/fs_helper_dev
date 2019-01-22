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
        NagiosConnectorConfiguration UpdateAllConfigurationInMemory(NagiosConnectorConfiguration config, bool fromDb = false, bool resetError = false);

        OperationStatus SaveNagiosConfiguration(NagiosConnectorConfiguration nagiosConfig);

        List<NagiosConnectorConfiguration> GetAllNagiosConfigs();
        List<NagiosConnectorConfiguration> GetAllNagiosConfigsInMemory();
        NagiosConnectorConfiguration GetNagiosConfig(int configId);

        List<NagiosConnectorConfiguration> GetAllNagiosConfigsWithFilters();

        OperationStatus DeleteNagiosConfig(NagiosConnectorConfiguration nagiosConfig);
        OperationStatus DeleteNagiosConfig(int configId);

        OperationStatus GetNagiosConfigConnectionState(int configId);

        OperationStatus GetNagiosConfigConnectionState(NagiosConnectorConfiguration connectorConfig);
        
        string NagiosModule { get; }
    }
}