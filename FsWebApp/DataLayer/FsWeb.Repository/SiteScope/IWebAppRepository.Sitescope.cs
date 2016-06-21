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
        OperationStatus SaveSitescopeConnectorConfig(SitescopeConnectorConfiguration config);

        List<SitescopeConnectorConfiguration> GetAllSitescopeConnectorConfigurations();

        SitescopeConnectorConfiguration GetSitescopeConnectorConfig(int configId);

        OperationStatus DeleteSitescopeConfig(SitescopeConnectorConfiguration scomView);

        OperationStatus DeleteSitescopeConfig(int configId);
    }
}
