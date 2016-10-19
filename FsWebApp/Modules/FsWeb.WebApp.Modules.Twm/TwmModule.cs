using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsHelper.Twm.Repository;
using FsHelper.Twm.Repository.Model;
using FsWeb.Models;
using FsWeb.Repository;
using FsWeb.Repository.Helpers;
using log4net;
using Nancy;
using Nancy.Extensions;
using Nancy.ModelBinding;

namespace FsWeb.WebApp.Modules.Twm
{
    [MenuItem(Action = "Users")]
    public class TwmModule : NancyModule
    {
        private static InMemoryCache _cacheMemory = new InMemoryCache();
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private static bool _menuAdded;

        static TwmModule()
        {
            _menuAdded = false;
        }

        public TwmModule(TwmRepository twmRepo, IWebAppRepository webAppRepo)
            : base("/twm")
        {
            if (!_menuAdded)
            {
                //Logger.Debug("TwmModule: Add SideMenus");
                webAppRepo.SideMenus.AddMenu("TWM Setting", "Dcms", "/twm");
                _menuAdded = true;
            }

            Get["/"] = _ =>
            {
                //twmRepo.GetRepoConfig();
                return Negotiate
                    .WithView("index")
                    ;
            };
            Get["/CleanCache"] = _ => { return Response.AsJson(twmRepo.CleanCache()); };
            Get["/CacheStatus"] = _ => { return Response.AsJson(twmRepo.CacheStatus()); };

            Get["/repoConfig"] = _ =>
            {
                var config = twmRepo.GetRepoConfig();
                var stateCode = (config.Any()) ? HttpStatusCode.OK : HttpStatusCode.ServiceUnavailable;

                return Response.AsJson(config, stateCode);
            };

            Post["/repoConfig", true] = async (x, ctx) =>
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
                    var saveConfig = twmRepo.SaveRepoConfig(dbConfig);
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

            Get["/dcmssettings"] = _ => { return Response.AsJson(twmRepo.GetAllDcmsSettings()); };

            Post["/dcmssave", true] = async (x, ctx) =>
            {
                try
                {
                    var setting = this.Bind<TwmDcmsSetting>();
                    if (setting.IsNull())
                    {
                        return Response.AsJson(
                            OperationStatus.CreateFromException(
                                "Bind TwmApiSetting Error",
                                new NullReferenceException("Cannot bind to TwmApiSetting")),
                            HttpStatusCode.BadRequest
                            );
                    }
                    var saveStatus = twmRepo.SaveDcmsSetting(setting);

                    var statusCode = saveStatus.Status
                        ? HttpStatusCode.OK
                        : HttpStatusCode.InternalServerError;
                    return Response.AsJson(saveStatus, statusCode);
                }
                catch (Exception ex)
                {
                    Logger.Error("Post TwmApiSetting Error: " + ex.Message, ex);
                    return
                        Response.AsJson(
                            OperationStatus.CreateFromException($"Post TwmApiSetting Error: {ex.Message}", ex),
                            HttpStatusCode.BadRequest);
                }
            };

            Delete["/dcmssave"] = _ =>
            {
                try
                {
                    var delItem = this.Bind<TwmDcmsSetting>();
                    Logger.Debug($"/dcmssave: {delItem.ToJson()}");
                    if (delItem == null)
                    {
                        return
                            Response.AsJson(
                                OperationStatus.CreateFromException(
                                    "Delete error, no found dcmsSetting?",
                                    new NullReferenceException("cannot get dcmsSetting")),
                                HttpStatusCode.BadRequest);
                    }
                    var deleteStatus = twmRepo.DeleteDcmsSetting(delItem);
                    var statusCode = deleteStatus.Status ? HttpStatusCode.OK : HttpStatusCode.InternalServerError;

                    return Response.AsJson(deleteStatus, statusCode);
                }
                catch (Exception ex)
                {
                    Logger.Error("Delete  DCMS Error: " + ex.Message, ex);
                    return
                        Response.AsJson(
                            OperationStatus.CreateFromException("Delete DCMS Error: ".Add(ex.Message), ex),
                            HttpStatusCode.BadRequest);
                }
            };

            Delete["/dcmssave/{id:int}"] = _ =>
            {
                try
                {
                    var delItem = _.id;
                    var data = this.Bind<TwmDcmsSetting>();
                    Logger.Debug($"/dcmssave/{delItem}: {data.ToJson()}");
                    if (delItem == null)
                    {
                        return
                            Response.AsJson(
                                OperationStatus.CreateFromException(
                                    "Delete error, no found dcmsSetting?",
                                    new NullReferenceException("cannot get dcmsSetting")),
                                HttpStatusCode.BadRequest);
                    }
                    OperationStatus deleteStatus = twmRepo.DeleteDcmsSetting(delItem);
                    var statusCode = deleteStatus.Status ? HttpStatusCode.OK : HttpStatusCode.InternalServerError;

                    return Response.AsJson(deleteStatus, statusCode);
                }
                catch (Exception ex)
                {
                    Logger.Error("Delete  DCMS Error: " + ex.Message, ex);
                    return
                        Response.AsJson(
                            OperationStatus.CreateFromException("Delete DCMS Error: ".Add(ex.Message), ex),
                            HttpStatusCode.BadRequest);
                }
            };
        }
    }
}