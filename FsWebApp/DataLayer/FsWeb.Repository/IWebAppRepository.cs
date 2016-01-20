using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FsWeb.Repository
{
    using Foreshow.Helper.Model;

    using FsWeb.Models;

    public interface IWebAppRepository
    {
        List<WebAppRepositoryConfig> GetAllRepositoryConfigs();

        WebAppRepositoryConfig GetRepositoryConfig();


        WebAppRepositoryConfig Configuration { get; }

        OperationStatus SaveWebAppRepositoryConfig(WebAppRepositoryConfig webAppConfig);

        OperationStatus SaveNagiosConfiguration(NagiosConnectorConfiguration nagiosConfig);

        List<NagiosConnectorConfiguration> GetAllNagiosConfigs();

        OperationStatus DeleteNagiosConfig(NagiosConnectorConfiguration nagiosConfig);
    }
}
