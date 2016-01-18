using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FsWeb.Repository
{
    using FsWeb.Models;

    public interface IWebAppRepository
    {
        List<WebAppRepositoryConfig> GetAllRepositoryConfigs();

        WebAppRepositoryConfig Configuration { get; }
    }
}
