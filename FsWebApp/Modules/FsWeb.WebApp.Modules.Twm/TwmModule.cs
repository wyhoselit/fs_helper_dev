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
using FsWeb.WebApp.Helpers.Extensions;
using log4net;
using Nancy;
using Nancy.Extensions;
using Nancy.ModelBinding;
using Nancy.TinyIoc;

namespace FsWeb.WebApp.Modules.Twm
{
    [MenuItem(Action = "Users")]
    public class TwmModule : NancyModule
    {
        //private static InMemoryCache _cacheMemory = new InMemoryCache(MethodBase.GetCurrentMethod().Name);
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private static bool _menuAdded;
        //private ITwmRepository _twmRepo;
        static TwmModule()
        {
            _menuAdded = false;
        }

        public TwmModule(IWebAppRepository webAppRepo, ITwmRepository _twmRepo)
            : base("/twm")
        {
            if (!_menuAdded)
            {
                //Logger.Debug("TwmModule: Add SideMenus");
                webAppRepo.SideMenus.AddMenu("TWM Setting", "Dcms", "/twm");
                _menuAdded = true;
            }
            //if(_twmRepo == null)
            //{
            //    Logger.Debug("TwmModule: _twmRepo is null");
            //}
            //_twmRepo = twmRepo;
            //if (_twmRepo == null)
            //{
            //    //var container = TinyIoCContainer.Current;

            //    //Logger.Debug("TwmModule: Set twmRepo");
            //    //_twmRepo = container.Resolve<ITwmRepository>();
            //    //
            //}
            Get["/"] = _ =>
            {
                //twmRepo.GetRepoConfig();
                return Negotiate
                    .WithView("index")
                    ;
            };
            Get["/CleanCache"] = _ => { return Response.AsJson(_twmRepo.CleanCache()); };
            Get["/CacheStatus"] = _ => { return Response.AsJson(_twmRepo.CacheStatus()); };

            Get["/GetAllContact"] = _ =>
            {
                var contacts = _twmRepo.GetAllContacts().
                    Select(s => new TwmContact
                    {
                        Sn = s.Sn,
                        Hostname = s.Hostname,
                        Db_name = s.Db_name,
                        Instance = s.Instance,
                        Adm1 = s.Adm1,
                        Adm2 = s.Adm2,
                        UpdateTime = s.UpdateTime
                    }).ToList();
                return Negotiate
                    .WithView("index")
                    .OrPartial(contacts);
            };

            Get["/repoConfig"] = _ =>
            {
                var config = _twmRepo.GetRepoConfig();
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
                    var saveConfig = _twmRepo.SaveRepoConfig(dbConfig);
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

            Get["/dcmssettings"] = _ => {
                return Response.AsJson(_twmRepo.GetAllDcmsSettings()
                .Select(s => new TwmDcmsSetting
                {
                    Active = s.Active,
                    DcmsUrl = s.DcmsUrl,
                    ErrorMessage = s.ErrorMessage,
                    Id = s.Id,
                    LastGetTime = s.LastGetTime.ToLocalTime(),
                    NumberOfData = s.NumberOfData,
                    NumberOfRetry = s.NumberOfRetry
                }).ToList());
            
            };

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
                    var saveStatus = _twmRepo.SaveDcmsSetting(setting);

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
                    var deleteStatus = _twmRepo.DeleteDcmsSetting(delItem);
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
                    OperationStatus deleteStatus = _twmRepo.DeleteDcmsSetting(delItem);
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