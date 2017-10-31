using System;
using System.Reflection;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsWeb.Elk.Repository;
using FsWeb.Models;
using FsWeb.Repository.Helpers;
using FsWeb.WebApp.Helpers.Extensions;
using log4net;
using Nancy;
using Nancy.ModelBinding;

namespace FsWeb.WebApp.Modules.Api
{

    #region

    #endregion

    public class ApiElkConfigModule : NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private static bool _menuAdded;

        static ApiElkConfigModule()
        {
            _menuAdded = false;
        }

        public ApiElkConfigModule(IWebAppElkRepository webAppRepo)
            : base("/api/config/elkconfig")
        {
            if (!_menuAdded)
            {
                //Logger.Debug("TwmModule: Add SideMenus");
                webAppRepo.SideMenus.AddMenu("Config", "Elk Config", "/Admin/elkconfig", 0);
                _menuAdded = true;
            }

            Get["/"] = _ =>
            {
                var repoConfig = webAppRepo.GetAllElkConfigurations();
                return Negotiate
                    .WithView("repoConfig")
                    .WithModel(repoConfig)
                    .OrPartial(repoConfig)
                    ;
            };

            Post["/"] = _ =>
            {
                Logger.Debug("Call put  Json");
                try
                {
                    var config = this.Bind<ElkConfiguration>();
                    if (config.IsNull())
                    {
                        return Response.AsJson(
                            OperationStatus.CreateFromException("Config isnull?",
                                new ArgumentNullException("Not define config.")),
                            HttpStatusCode.BadRequest);
                    }
                    var saveConfig = webAppRepo.SaveElkConfiguration(config);
                    var statusCode = saveConfig.Status ? HttpStatusCode.OK : HttpStatusCode.InternalServerError;

                    return Response.AsJson(saveConfig, statusCode);
                }
                catch (Exception exp)
                {
                    Logger.Error("Faild to save ElkConfig", exp);
                    return
                        Response.AsJson(
                            OperationStatus.CreateFromException("Save Elk Config error" + exp.Message, exp),
                            HttpStatusCode.BadRequest);
                }
            };

            Delete["/"] = _ =>
            {
                try
                {
                    var config = this.Bind<ElkConfiguration>();

                    if (config == null)
                    {
                        return
                            Response.AsJson(
                                OperationStatus.CreateFromException(
                                    "Delete error, not elkConfig?",
                                    new NullReferenceException("cannot get elkconfig")),
                                HttpStatusCode.BadRequest);
                    }
                    OperationStatus deleteStatus = webAppRepo.DeleteElkConfiguration(config);
                    var statusCode = deleteStatus.Status ? HttpStatusCode.OK : HttpStatusCode.InternalServerError;

                    return Response.AsJson(deleteStatus, statusCode);
                }
                catch (Exception ex)
                {
                    Logger.Error("Delete  Elk Config Error: " + ex.Message, ex);
                    return
                        Response.AsJson(
                            OperationStatus.CreateFromException("Delete ElkConfig Error: ".Add(ex.Message), ex),
                            HttpStatusCode.BadRequest);
                }
            };

        }
    }
}