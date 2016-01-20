using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsWeb.WebApp.Modules.Api
{
    using System.Reflection;

    using Foreshow.Helper;

    using FsWeb.Models;
    using FsWeb.Repository;
    using FsWeb.WebApp.Modules.Helper;

    using log4net;
    using log4net.Config;

    using Nancy;
    using Nancy.ModelBinding;
    using Nancy.Responses;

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
                    return Response.AsJson(_webAppRepo.GetRepositoryConfig()); 
                };

            Put["/", true] = async (x, ctx) =>
                {
                    Logger.Debug("Call put  Json");
                    try
                    {
                        var webAppConfig = this.Bind<WebAppRepositoryConfig>();
                        if (webAppConfig.IsNull())
                        {
                            return new JsonResponse(
                                "Bindng is null?",
                                new DefaultJsonSerializer())
                            {
                                StatusCode = HttpStatusCode.NotAcceptable
                            };
                        }
                        var saveConfig = _webAppRepo.SaveWebAppRepositoryConfig(webAppConfig);
                        if (saveConfig.Status)
                        {
                            return Response.AsJson(saveConfig.Data as WebAppRepositoryConfig);
                        }

                        return new JsonResponse(
                                 saveConfig,
                                 new DefaultJsonSerializer())
                        {
                            StatusCode = HttpStatusCode.InternalServerError
                        };
                    }
                    catch (Exception exp)
                    {
                        return new JsonResponse(
                               exp.Message,
                               new DefaultJsonSerializer())
                        {
                            StatusCode = HttpStatusCode.NotAcceptable
                        };
                    }
                    
                    
                };

            Get["/nagios"] = _ =>
                {
                    return Response.AsJson(_webAppRepo.GetAllNagiosConfigs()); 
                };

            Post["/nagios", true] = async (x, ctx) =>
                {
                    
                    var nagiosConfig = this.Bind<NagiosConnectorConfiguration>();
                    if (nagiosConfig.IsNull())
                    {
                        return new JsonResponse(
                            this.ToJson(),
                            new DefaultJsonSerializer())
                                                    {
                                                        StatusCode = HttpStatusCode.NotAcceptable
                                                    };
                    }

                    var saveStatus = _webAppRepo.SaveNagiosConfiguration(nagiosConfig);
                    if (saveStatus.Status)
                    {
                        return Response.AsJson(saveStatus.Data as NagiosConnectorConfiguration);
                    }
                    return new JsonResponse(
                           saveStatus,
                           new DefaultJsonSerializer())
                    {
                        StatusCode = HttpStatusCode.InternalServerError
                    };
                };
        }
        
    }
}
