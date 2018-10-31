using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FsWeb.Models;

namespace FsWeb.Repository
{
    public partial interface IWebAppRepository
    {
        GeneralConnectorConfiguation UpdateAllConfigurationInMemory(GeneralConnectorConfiguation config,
            bool fromDb = false,
            bool resetError = false);

    }
}
