using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsWeb.WebApp.Modules.Api
{
    using System.Reflection;

    using Foreshow.Helper;

    using FsWeb.Repository;
    using FsWeb.WebApp.Modules.Helper;

    using log4net;

    using Nancy;

    public class ConfigurationApiModule :NancyModule
    {
        private IWebAppRepository _webAppRepo;
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public ConfigurationApiModule(IWebAppRepository repository)
            : base("/api/config")
        {
            _webAppRepo = repository;

            Get["/"] = _ =>
                {
                    Logger.Debug("Call config / return json");
                    return _webAppRepo.GetAllRepositoryConfigs().ToList().ToJson();
                };
        }
        
    }
}
