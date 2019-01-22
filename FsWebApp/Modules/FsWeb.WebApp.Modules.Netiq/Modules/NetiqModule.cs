using System;
using System.Reflection;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsWeb.Models;
using FsWeb.Repository;
using FsWeb.Repository.Helpers;
using log4net;
using Nancy;
using Nancy.ModelBinding;

namespace FsWeb.WebApp.Modules.Netiq.Modules
{
    public class NetiqModule : NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private static bool _menuAdded;

        static NetiqModule()
        {
            _menuAdded = false;
        }

        public NetiqModule(IWebAppRepository webAppRepo)
            : base("/api/config/netiq")
        {
            if (!_menuAdded)
            {
                webAppRepo.FsModules.AddModule(webAppRepo.NetiqModule);
                //Logger.Debug("TwmModule: Add SideMenus");
                webAppRepo.SideMenus.AddMenu("Connector", "NetIQ Connector", "/Admin/Configuration#/netiq");
                _menuAdded = true;
            }
            Get["/"] = _ =>
            {
                return Response.AsJson(
                    webAppRepo.GetAllNetiqConnectorConfigurations());
            };
            Post["/"] = x =>
            {
                try
                {
                    var config = this.Bind<NetiqConnectorConfiguration>();
                    if (config.IsNull())
                    {
                        return
                            Response.AsJson(
                                OperationStatus.CreateFromException(
                                    "Bind Netiq Connector Error",
                                    new NullReferenceException("Cannot bind to Netiq Connector")),
                                HttpStatusCode.BadRequest);
                    }
                    var saveStatus = webAppRepo.SaveNetiqConnectorConfig(config);

                    var statusCode = saveStatus.Status ? HttpStatusCode.OK : HttpStatusCode.InternalServerError;
                    return Response.AsJson(saveStatus, statusCode);
                }
                catch (Exception ex)
                {
                    Logger.Error("Post Netiq Error: " + ex.Message, ex);
                    return
                        Response.AsJson(
                            OperationStatus.CreateFromException("Post Netiq Error: ".Add(ex.Message), ex),
                            HttpStatusCode.BadRequest);
                }
            };

            Get["/{id:int}"] = _ =>
            {
                var configid = _.id;
                if (configid == null)
                {
                    return
                        Response.AsJson(
                            OperationStatus.CreateFromException(
                                "Cannot Get Id?",
                                new ArgumentNullException("id cannot resolve")),
                            HttpStatusCode.BadRequest);
                }
                NetiqConnectorConfiguration config = webAppRepo.GetNetiqConfigurationConfig(configid);
                return Response.AsJson(config);
            };


            Delete["/{id:int}"] = _ =>
            {
                try
                {
                    var id = _.id;

                    if (id == null)
                    {
                        return
                            Response.AsJson(
                                OperationStatus.CreateFromException(
                                    "Delete error, no id?",
                                    new NullReferenceException("cannot get id")),
                                HttpStatusCode.BadRequest);
                    }
                    OperationStatus deleteStatus = webAppRepo.DeleteNetiqConfig(id);
                    var statusCode = deleteStatus.Status ? HttpStatusCode.OK : HttpStatusCode.InternalServerError;

                    return Response.AsJson(deleteStatus, statusCode);
                }
                catch (Exception ex)
                {
                    Logger.Error("Delete  Netiq Connector Error: " + ex.Message, ex);
                    return
                        Response.AsJson(
                            OperationStatus.CreateFromException("Delete Netiq Connector Error: ".Add(ex.Message), ex),
                            HttpStatusCode.BadRequest);
                }
            };
        }
    }
}