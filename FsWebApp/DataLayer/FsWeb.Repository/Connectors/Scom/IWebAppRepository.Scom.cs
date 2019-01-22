using System.Collections.Generic;
using Foreshow.Helper.Model;
using FsWeb.Models;

namespace FsWeb.Repository
{
    #region

    

    #endregion

    public partial interface IWebAppRepository
    {
        string ScomModule { get; }

        ScomConnectorConfiguration UpdateAllConfigurationInMemory(ScomConnectorConfiguration config, bool fromDb = false,
            bool resetError = false);

        OperationStatus SaveScomConnectorConfig(ScomConnectorConfiguration scomConnectorView);
        List<ScomConnectorConfiguration> GetAllScomConnectorConfigurations();
        List<ScomConnectorConfiguration> GetAllScomConnectorConfigurationsInMemory();
        ScomConnectorConfiguration GetScomConnectorConfig(int configId);
        OperationStatus DeleteScomConfig(ScomConnectorConfiguration scomView);
        OperationStatus DeleteScomConfig(int configId);
    }
}