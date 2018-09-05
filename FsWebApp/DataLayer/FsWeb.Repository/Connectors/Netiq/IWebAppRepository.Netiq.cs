namespace FsWeb.Repository
{
    #region

    using System.Collections.Generic;

    using Foreshow.Helper.Model;

    using FsWeb.Models;

    #endregion

    public partial interface IWebAppRepository
    {
        NetiqConnectorConfiguration UpdateAllConfigurationInMemory(NetiqConnectorConfiguration config, bool fromDb = false, bool resetError = false);

        OperationStatus SaveNetiqConnectorConfig(NetiqConnectorConfiguration config);

        List<NetiqConnectorConfiguration> GetAllNetiqConnectorConfigurations();
        List<NetiqConnectorConfiguration> GetAllNetiqConnectorConfigurationsInMemory();
        NetiqConnectorConfiguration GetNetiqConfigurationConfig(int configId);

        OperationStatus DeleteNetiqConfig(NetiqConnectorConfiguration config);

        OperationStatus DeleteNetiqConfig(int configId);
    }
}