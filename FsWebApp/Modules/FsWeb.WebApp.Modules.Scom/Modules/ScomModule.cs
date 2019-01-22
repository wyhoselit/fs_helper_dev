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

namespace FsWeb.WebApp.Modules.Scom.Modules
{

    #region

    #endregion

    public class ScomModule : NancyModule

    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private static bool _menuAdded;

        static ScomModule()
        {
            Logger.Debug("ScomModule: menuAdd?" + _menuAdded);
            _menuAdded = false;
        }

        public ScomModule(IWebAppRepository webAppRepo)
            : base("/api/config/scom")
        {
            if (!_menuAdded)
            {
                webAppRepo.FsModules.AddModule(webAppRepo.SitescopeModule);
                Logger.Debug("ScomModule: Add SideMenus");
                webAppRepo.SideMenus.AddMenu("Connector", "Scom Connector", "/Admin/Configuration#/scom");
                _menuAdded = true;
            }
            Get["/"] = _ => { return Response.AsJson(webAppRepo.GetAllScomConnectorConfigurations()); };

            Post["/"] = x =>
            {
                try
                {
                    var scomConfig = this.Bind<ScomConnectorConfiguration>();
                    if (scomConfig.IsNull())
                    {
                        return
                            Response.AsJson(
                                OperationStatus.CreateFromException(
                                    "Bind ScomConnector Error",
                                    new NullReferenceException("Cannot bind to Scom Connector")),
                                HttpStatusCode.BadRequest);
                    }
                    var saveStatus = webAppRepo.SaveScomConnectorConfig(scomConfig);

                    var statusCode = saveStatus.Status ? HttpStatusCode.OK : HttpStatusCode.InternalServerError;
                    return Response.AsJson(saveStatus, statusCode);
                }
                catch (Exception ex)
                {
                    Logger.Error("Post Scom Error: " + ex.Message, ex);
                    return
                        Response.AsJson(
                            OperationStatus.CreateFromException("Post Scom Error: ".Add(ex.Message), ex),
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
                ScomConnectorConfiguration scomConfig = webAppRepo.GetScomConnectorConfig(configid);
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
                    OperationStatus deleteStatus = webAppRepo.DeleteScomConfig(id);
                    var statusCode = deleteStatus.Status ? HttpStatusCode.OK : HttpStatusCode.InternalServerError;

                    return Response.AsJson(deleteStatus, statusCode);
                }
                catch (Exception ex)
                {
                    Logger.Error("Delete  Scom Connector Error: " + ex.Message, ex);
                    return
                        Response.AsJson(
                            OperationStatus.CreateFromException("Delete Scom Connector Error: ".Add(ex.Message), ex),
                            HttpStatusCode.BadRequest);
                }
            };
        } //End ScomModule
    }
}