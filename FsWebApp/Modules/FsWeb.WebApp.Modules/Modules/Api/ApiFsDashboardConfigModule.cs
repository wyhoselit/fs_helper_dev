using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsDashboard.Model.ViewModel;
using FsWeb.Repository;
using FsWeb.Repository.Helpers;
using FsWeb.WebApp.Helpers.Extensions;
using log4net;
using Nancy;
using Nancy.Extensions;
using Nancy.ModelBinding;

namespace FsWeb.WebApp.Modules.Modules.Api
{
    public class ApiFsDashboardConfigModule : NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private static bool _menuAdded;
        static ApiFsDashboardConfigModule()
        {
            _menuAdded = false;
        }
        public ApiFsDashboardConfigModule(IWebAppRepository webAppRepo, IFsDashboardRepository fsdbRepository)
            : base("/api/fsdashboard")
        {
            if (!_menuAdded)
            {
                //Logger.Debug("TwmModule: Add SideMenus");
                webAppRepo.SideMenus.AddMenu("FS Dashboard", "Config", "/fsdashboard",0);
                _menuAdded = true;
            }

            Get["/"] = _ =>
            {
                //200(ok) 404(notfound), 400, 500
                var config = webAppRepo.GetFsDashboardConfig();
                var stateCode = (config.Any()) ? HttpStatusCode.OK : HttpStatusCode.ServiceUnavailable;

                return Response.AsJson(config, stateCode);
            };

            Get["/CleanCache"] = _ => { return Response.AsJson(fsdbRepository.CleanCache()); };

            Get["CacheStatus"] = _ =>
            {
                return Response.AsJson(
                    fsdbRepository.GetCacheStatus());
            };


            Post["/", true] = async (x, ctx) =>
            {
                //201(created) 400 bad request 500 interal error

                try
                {
                    var dbConfig = this.BindTo(new Dictionary<string, string>());

                    var jsonBody = Request.Body.AsString().FromJson<Dictionary<string, object>>();
                    foreach (var keyVal in jsonBody)
                    {
                        if (!keyVal.Key.IsEmpty())
                        {
                            var value = Convert.ChangeType(keyVal.Value, typeof (string)) as string;
                            dbConfig.Add(keyVal.Key, value);
                        }
                    }

                    if (dbConfig.IsNull() && !dbConfig.Any())
                    {
                        return
                            Response.AsJson(
                                OperationStatus.CreateFromException(
                                    "Config isnull?",
                                    new ArgumentNullException("Not define config.")),
                                HttpStatusCode.BadRequest);
                    }
                    var saveConfig = webAppRepo.SaveFsDashboardConfig(dbConfig);
                    var statusCode = saveConfig.Status ? HttpStatusCode.Created : HttpStatusCode.ServiceUnavailable;

                    //reset fsrepository
                    if (saveConfig.Status)
                    {
                        fsdbRepository.StartUpdateCache();
                    }
                    return Response.AsJson(saveConfig, statusCode);
                }
                catch (Exception exp)
                {
                    return Response.AsJson(
                        OperationStatus.CreateFromException(
                            "Config Post Error.",
                            exp),
                        HttpStatusCode.InternalServerError);
                }
            };

            //DELETE: 204(no content) , 404, 400, 500
            //PUT: 200,404, 400, 500
            //PATCH: 200, 404,400,500

            //General 401(unauthorized, 403(forbidden), 405 method not allowed
        }
    }
}