namespace FsWeb.Repository
{
    #region

    using System.Collections.Generic;
    using System.Dynamic;
    using System.Threading.Tasks;

    using Foreshow.Helper.Model;

    using FsWeb.Models;
    using FsWeb.Models.ViewModels;

    #endregion

    public partial interface IWebAppRepository
    {
        ScomConnectorConfiguration UpdateAllConfigurationInMemory(ScomConnectorConfiguration config, bool fromDb = false, bool resetError = false);

        OperationStatus SaveScomConnectorConfig(ScomConnectorConfiguration scomConnectorView);

        List<ScomConnectorConfiguration> GetAllScomConnectorConfigurations();

        List<ScomConnectorConfiguration> GetAllScomConnectorConfigurationsInMemory();
        ScomConnectorConfiguration GetScomConnectorConfig(int configId);

        OperationStatus DeleteScomConfig(ScomConnectorConfiguration scomView);

        OperationStatus DeleteScomConfig(int configId);
    }
}