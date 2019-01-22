using System.Collections.Generic;
using Foreshow.Helper.Model;
using FsWeb.Models;

namespace FsWeb.Repository
{
    public partial interface IWebAppRepository
    {
        string ZabbixModule { get; }

        ZabbixConnectorConfiguration UpdateAllConfigurationInMemory(ZabbixConnectorConfiguration config,
            bool fromDb = false, bool resetError = false);

        OperationStatus SaveZabbixConnectorConfig(ZabbixConnectorConfiguration config);
        List<ZabbixConnectorConfiguration> GetAllZabbixConnectorConfigurations();
        List<ZabbixConnectorConfiguration> GetAllZabbixConnectorConfigurationsInMemory();
        ZabbixConnectorConfiguration GetZabbixConnectorConfig(int configId);
        OperationStatus DeleteZabbixConfig(ZabbixConnectorConfiguration config);
        OperationStatus DeleteZabbixConfig(int configId);
    }
}