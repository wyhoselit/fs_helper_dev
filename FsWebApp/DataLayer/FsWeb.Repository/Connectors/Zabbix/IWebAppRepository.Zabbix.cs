using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.Model;
using FsWeb.Models;

namespace FsWeb.Repository
{
    public partial interface IWebAppRepository
    {

        ZabbixConnectorConfiguration UpdateAllConfigurationInMemory(ZabbixConnectorConfiguration config, bool fromDb = false, bool resetError = false);
        OperationStatus SaveZabbixConnectorConfig(ZabbixConnectorConfiguration config);
        List<ZabbixConnectorConfiguration> GetAllZabbixConnectorConfigurations();
        ZabbixConnectorConfiguration GetZabbixConnectorConfig(int configId);
        OperationStatus DeleteZabbixConfig(ZabbixConnectorConfiguration config);
        OperationStatus DeleteZabbixConfig(int configId);
    }
}
