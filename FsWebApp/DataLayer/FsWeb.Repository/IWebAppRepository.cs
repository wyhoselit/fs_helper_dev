namespace FsWeb.Repository
{
    #region

    using System.Collections.Generic;

    using Foreshow.Helper.Model;

    using FsWeb.Models;

    #endregion

    public interface IWebAppRepository
    {
        List<WebAppRepositoryConfig> GetAllRepositoryConfigs();

        WebAppRepositoryConfig GetRepositoryConfig();

        WebAppRepositoryConfig Configuration { get; }

        OperationStatus SaveWebAppRepositoryConfig(WebAppRepositoryConfig webAppConfig);

        OperationStatus SaveNagiosConfiguration(NagiosConnectorConfiguration nagiosConfig);

        List<NagiosConnectorConfiguration> GetAllNagiosConfigs();

        NagiosConnectorConfiguration GetNagiosConfig(int configId);

        OperationStatus DeleteNagiosConfig(NagiosConnectorConfiguration nagiosConfig);

        OperationStatus GetNagiosConfigConnectionState(int configId);

        OperationStatus GetNagiosConfigConnectionState(NagiosConnectorConfiguration connectorConfig);

        Dictionary<string, string> GetFsDashboardConfig();
    }
}