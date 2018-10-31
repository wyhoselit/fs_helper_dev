using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsWeb.Models;
using FsWeb.Repository;
using FsWeb.Repository.Helpers;
using log4net;
using Nancy;
using Nancy.Extensions;
using Nancy.ModelBinding;

namespace FsWeb.WebApp.Modules.Modules.ExtraData
{
    public class ExtraDataAdminModule : NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private static bool _menuAdded;

        static ExtraDataAdminModule()
        {
            _menuAdded = false;
        }

        public ExtraDataAdminModule(IWebAppRepository webAppRepo, IFsDashboardRepository fsDbRepo)
            : base("/Admin/extradata")
        {
            if (!_menuAdded)
            {
                webAppRepo.SideMenus.AddMenu(
                    "Extra Data", "Csv Format", "/admin/extradata"
                    );
                _menuAdded = true;
            }

            Get["/"] = _ => { return Negotiate.WithView("index"); };
            Get["/connectorSettings"] = _ =>
            {
                return Response.AsJson(
                    webAppRepo.GetAllExtraDataConfiguations());
            };
            Post["/connectorSave"] = x =>
            {
                try
                {
                    var config = this.Bind<GeneralConnectorConfiguation>();
                    if (config.IsNull())
                    {
                        return
                            Response.AsJson(
                                OperationStatus.CreateFromException("Bind Config Error",
                                    new NullReferenceException("Cannot bind to ExtraData Config")),
                                HttpStatusCode.BadRequest);
                    }
                    if (config.Config.Length == 0)
                    {
                        return
                            Response.AsJson(
                                OperationStatus.CreateFromException($"Url/Local File must fill. {config.Config}",
                                    new NullReferenceException("Url/Local File is empty")),
                                HttpStatusCode.BadRequest);
                    }
                    var saveResult = webAppRepo.SaveExtraDataConnectorSetting(config);
                    var statusCode = saveResult.Status ? HttpStatusCode.OK : HttpStatusCode.InternalServerError;
                    return Response.AsJson(saveResult, statusCode);
                }
                catch (Exception exp)
                {
                    Logger.Error($"Post connectorSave Error ", exp);
                    return
                        Response.AsJson(
                            OperationStatus.CreateFromException($"Post connectorSave Error: {exp.Message}", exp),
                            HttpStatusCode.InternalServerError);
                }
            };

            Delete["/connectorSave/{id:int}"] = _ =>
            {
                try
                {
                    var delId = _.id;

                    Logger.Debug($"Delete connectorSave: id:{delId} ");
                    if (delId == null)
                    {
                        return
                            Response.AsJson(
                                OperationStatus.CreateFromException($"Delete error, not found Config",
                                    new NullReferenceException("Cannot bind Config")), HttpStatusCode.BadRequest);
                    }
                    OperationStatus delResult = webAppRepo.DeleteExtraDataConnectorConfiguration(delId);
                    var statusCode = delResult.Status ? HttpStatusCode.OK : HttpStatusCode.InternalServerError;
                    return Response.AsJson(delResult, statusCode);
                }
                catch (Exception exp)
                {
                    Logger.Error($"Delete ExtraData Error: {exp.Message}", exp);
                    return
                        Response.AsJson(
                            OperationStatus.CreateFromException($"Delete ExtraData Error: {exp.Message}", exp),
                            HttpStatusCode.BadRequest);
                }
            };

            Get["/CleanCache"] = _ => { return Response.AsJson(fsDbRepo.CleanExtraDataCache()); };
            Get["/CacheStatus"] = _ => { return Response.AsJson(fsDbRepo.GetExtraDataCacheStatus()); };
            Get["/repoConfig"] = _ =>
            {
                var config = webAppRepo.GetExtraDataConfig();
                var stateCode = (config.Any()) ? HttpStatusCode.OK : HttpStatusCode.ServiceUnavailable;

                return Response.AsJson(config, stateCode);
            };


            Post["/repoConfig"] = x =>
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
                    var saveConfig = webAppRepo.SaveExtraDataConfig(dbConfig);
                    var statusCode = saveConfig.Status ? HttpStatusCode.Created : HttpStatusCode.ServiceUnavailable;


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
        }
    }
}