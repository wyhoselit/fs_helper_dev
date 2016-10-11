using System;
using System.IO;
using System.Reflection;
using FsWeb.WebApp.Helpers;
using log4net;
using Nancy;
using Nancy.Hosting.Self;

namespace fsWeb.WebApp.Core
{
    public class ServiceRootPathProvider : IRootPathProvider
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private readonly IRootPathProvider _provider = new FileSystemRootPathProvider();

        public string GetRootPath()
        {
            return NancyConfigHelper.GetRootPath();
        }
    }
}