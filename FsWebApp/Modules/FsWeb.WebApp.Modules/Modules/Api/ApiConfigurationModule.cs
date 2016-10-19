using System;
using System.Dynamic;
using System.Reflection;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsWeb.Models;
using FsWeb.Repository;
using FsWeb.Repository.Helpers;
using log4net;
using Nancy;
using Nancy.ModelBinding;
using FsWeb.WebApp.Helpers.Extensions;

namespace FsWeb.WebApp.Modules.Api
{
    #region

    

    #endregion

    public class ApiConfigurationModule : NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private readonly IWebAppRepository _webAppRepo;
        public dynamic Model = new ExpandoObject();

        public ApiConfigurationModule(IWebAppRepository repository)
            : base("/api/config")
        {
            _webAppRepo = repository;


            Get["/SideMenus"] = _ =>
            {
                return Response.AsJson(_webAppRepo.SideMenus
                                                                .GetMenuCategory());
            };

            Get["/"] = _ =>
            {
                var repoConfig = _webAppRepo.GetRepositoryConfig();

                return Negotiate
                    .WithView("repoConfig")
                    .WithModel(repoConfig)
                    .OrPartial(repoConfig)
                    ;
            };

            Put["/", true] = async (x, ctx) =>
            {
                Logger.Debug("Call put  Json");
                try
                {
                    var webAppConfig = this.Bind<WebAppRepositoryConfig>();
                    if (webAppConfig.IsNull())
                    {
                        return Response.AsJson(
                            OperationStatus.CreateFromException("Config isnull?",
                                new ArgumentNullException("Not define config.")),
                            HttpStatusCode.BadRequest);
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
        }
    }
}