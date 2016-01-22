using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsWeb.WebApp.Modules.Api
{
    using System.Reflection;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;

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
                                StatusCode = HttpStatusCode.BadRequest
                            };
                        }
                        var saveConfig = _webAppRepo.SaveWebAppRepositoryConfig(webAppConfig);
                        
                        var statusCode = saveConfig.Status ? HttpStatusCode.OK : HttpStatusCode.InternalServerError;

                        return Response.AsJson(saveConfig, statusCode);

                    }
                    catch (Exception exp)
                    {
                        Logger.Error("Faild to save WebappConfig", exp);
                        return
                            Response.AsJson(
                                OperationStatus.CreateFromException("Save WebApp Config error" + exp.Message, exp),
                                HttpStatusCode.BadRequest);

                    }
                    
                    
                };

            Get["/nagios"] = _ =>
                {
                    return Response.AsJson(_webAppRepo.GetAllNagiosConfigs()); 
                };

            Get["/nagios/{id:int}"] = _ =>
                {
                    var configId = _.id;
                    if (configId == null)
                    {
                        return
                            Response.AsJson(
                                OperationStatus.CreateFromException("id is null? ", new ArgumentNullException()),
                                HttpStatusCode.BadRequest);
                    }

                    return Response.AsJson(_webAppRepo
                        .GetAllNagiosConfigs()
                        .SingleOrDefault(w => w.Id == configId)
                        );
            };
            
            Post["/nagios", true] = async (x, ctx) =>
                {
                    try
                    {
                        var nagiosConfig = this.Bind<NagiosConnectorConfiguration>();
                        if (nagiosConfig.IsNull())
                        {
                            return
                                Response.AsJson(
                                    OperationStatus.CreateFromException("Bind error: ", new NullReferenceException()),
                                    HttpStatusCode.BadRequest);
                        }

                        var saveStatus = _webAppRepo.SaveNagiosConfiguration(nagiosConfig);

                        var statusCode = saveStatus.Status ? HttpStatusCode.OK : HttpStatusCode.InternalServerError;
                        return Response.AsJson(saveStatus, statusCode);

                    }
                    catch (Exception ex)
                    {
                        Logger.Error("Post Nagios Error: " + ex.Message
                            , ex);
                        return
                            Response.AsJson(
                                OperationStatus.CreateFromException("Post Nagios Error: ".Add(ex.Message), ex),
                                HttpStatusCode.BadRequest);
                    }
                    
                };
        }
        
    }
}
