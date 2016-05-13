using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using fsWeb.WebApp.Core;

namespace FsWeb.WebAppTests
{
    using System.IO;

    using FsWeb.WebApp.HostServices;

    using Nancy;

    public class CustomRootPathProvider : IRootPathProvider
    {
        public string GetRootPath()
        {
            return Path.GetDirectoryName(typeof(Bootstrapper).Assembly.Location);
        }
    }
}
