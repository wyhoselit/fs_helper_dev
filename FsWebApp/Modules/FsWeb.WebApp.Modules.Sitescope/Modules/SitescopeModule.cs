using System;
using System.Collections.Generic;
using System.Reflection;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsWeb.Models;
using FsWeb.Repository;
using FsWeb.Repository.Helpers;
using log4net;
using Nancy;
using Nancy.ModelBinding;

namespace FsWeb.WebApp.Modules.Sitescope.Modules
{

    #region

    #endregion

    public class SitescopeModule : NancyModule

    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private static bool _menuAdded;

        static SitescopeModule()
        {
            _menuAdded = false;
        }

        public SitescopeModule(IWebAppRepository webAppRepo)
            : base("/api/config/sitescope")
        {
            if (!_menuAdded)
            {
                webAppRepo.FsModules.AddModule(webAppRepo.SitescopeModule);
                Logger.Debug("SitescopeModule: Add SideMenus");
                webAppRepo.SideMenus.AddMenu("Connector", "Sitescope Connector", "/Admin/Configuration#/sitescope");
                _menuAdded = true;
            }
            Get["/"] = _ => { return Response.AsJson(webAppRepo.GetAllSitescopeConnectorConfigurations()); };

            Post["/"] = x =>
            {
                try
                {
                    var config = this.Bind<SitescopeConnectorConfiguration>();
                    if (config.IsNull())
                    {
                        return
                            Response.AsJson(
                                OperationStatus.CreateFromException(
                                    "Bind SitescopeConnector Error",
                                    new NullReferenceException("Cannot bind to Sitescope Connector")),
                                HttpStatusCode.BadRequest);
                    }
                    var saveStatus = webAppRepo.SaveSitescopeConnectorConfig(config);

                    var statusCode = saveStatus.Status ? HttpStatusCode.OK : HttpStatusCode.InternalServerError;
                    return Response.AsJson(saveStatus, statusCode);
                }
                catch (Exception ex)
                {
                    Logger.Error("Post Sitescope Error: " + ex.Message, ex);
                    return
                        Response.AsJson(
                            OperationStatus.CreateFromException("Post Sitescope Error: ".Add(ex.Message), ex),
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
                SitescopeConnectorConfiguration scomConfig = webAppRepo.GetSitescopeConnectorConfig(configid);
                return Response.AsJson(scomConfig);
            };

            Get["/{id:int}/filters"] = _ =>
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

                //ScomConnectorConfigView scomConfig = _webAppRepo.GetScomConnectorView(configid);
                return Response.AsJson(new List<string>());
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
                    OperationStatus deleteStatus = webAppRepo.DeleteSitescopeConfig(id);
                    var statusCode = deleteStatus.Status ? HttpStatusCode.OK : HttpStatusCode.InternalServerError;

                    return Response.AsJson(deleteStatus, statusCode);
                }
                catch (Exception ex)
                {
                    Logger.Error("Delete  Sitescope Connector Error: " + ex.Message, ex);
                    return
                        Response.AsJson(
                            OperationStatus.CreateFromException("Delete Sitescope Connector Error: ".Add(ex.Message), ex),
                            HttpStatusCode.BadRequest);
                }
            };
        } //End Module
    }
}