using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using fsWeb.WebApp.Core;

namespace FsWeb.WebApp.Helpers
{
    using System.IO;

    using FsWeb.WebApp.HostServices;

    public static class NancyConfigHelper
    {
        public static string GetWebAppDbPath
        {
            get
            {
                var rootPath = new ServiceRootPathProvider().GetRootPath();
                return Path.Combine(rootPath,"App_Data","webAppDb.db");
            }
        }

        public static string GetPluginsPath
        {
            get
            {
                var rootPath = new ServiceRootPathProvider().GetRootPath();
                return Path.Combine(rootPath, "Plugins");
            }
        }
    }
}
