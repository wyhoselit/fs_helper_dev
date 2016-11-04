using System;
using System.Reflection;
using Foreshow.Helper;
using FsHelper.SiteScope.Model;
using FsWeb.Models;
using log4net;

namespace FsWeb.Repository.SiteScope.Helpers
{
    public partial class SitescopeEngine
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly SitescopeConnectorConfiguration _configuration;
        private readonly IWebAppRepository _webAppRepo;

        public SitescopeEngine()
            : this(new SitescopeConnectorConfiguration(), new WebAppRepository())
        {
        }
        public SitescopeEngine(SitescopeConnectorConfiguration configuration, IWebAppRepository webAppRepo)
        {
            if (configuration.IsNull())
            {
                Logger.Error("Configuration is null?");
                throw new ArgumentException("Configuration null");
            }
            if (webAppRepo.IsNull())
            {
                Logger.Error("WebAppRepo is null?");
                throw new ArgumentException("WebAppRepo null");
            }

            _configuration = configuration;
            _webAppRepo = webAppRepo;
        }

        public virtual SitescopeConnectorConfiguration Configuration => _configuration;
    }
}