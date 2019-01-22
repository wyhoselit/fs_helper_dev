using System.Collections.Generic;
using Foreshow.Helper.Model;
using FsWeb.Models;

namespace FsWeb.Repository
{
    public partial interface IWebAppRepository
    {
        string SitescopeModule { get; }

        SitescopeConnectorConfiguration UpdateAllConfigurationInMemory(SitescopeConnectorConfiguration config,
            bool fromDb = false, bool resetError = false);

        OperationStatus SaveSitescopeConnectorConfig(SitescopeConnectorConfiguration config);
        List<SitescopeConnectorConfiguration> GetAllSitescopeConnectorConfigurations();
        SitescopeConnectorConfiguration GetSitescopeConnectorConfig(int configId);
        OperationStatus DeleteSitescopeConfig(SitescopeConnectorConfiguration scomView);
        OperationStatus DeleteSitescopeConfig(int configId);
    }
}