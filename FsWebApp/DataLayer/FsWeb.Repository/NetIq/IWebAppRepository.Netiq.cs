namespace FsWeb.Repository
{
    #region

    using System.Collections.Generic;

    using Foreshow.Helper.Model;

    using FsWeb.Models;

    #endregion

    public partial interface IWebAppRepository
    {
        OperationStatus SaveNetiqConnectorConfig(NetiqConnectorConfiguration config);

        List<NetiqConnectorConfiguration> GetAllNetiqConnectorConfigurations();

        NetiqConnectorConfiguration GetNetiqConfigurationConfig(int configId);

        OperationStatus DeleteNetiqConfig(NetiqConnectorConfiguration config);

        OperationStatus DeleteNetiqConfig(int configId);
    }
}