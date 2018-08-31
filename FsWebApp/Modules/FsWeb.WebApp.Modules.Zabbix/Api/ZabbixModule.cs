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

namespace FsWeb.WebApp.Modules.Zabbix.Api
{
    public class ZabbixModule : NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private static bool _menuAdded;

        static ZabbixModule()
        {
            _menuAdded = false;
        }

        public ZabbixModule(IWebAppRepository webAppRepo)
            : base("/api/config/zabbix")
        {
            if (!_menuAdded)
            {
                webAppRepo.SideMenus.AddMenu("Connector", "Zabbix Connector", "/Admin/Configuration#/zabbix");
                _menuAdded = true;
            }

            Get["/"] = _ => { return Response.AsJson(webAppRepo.GetAllZabbixConnectorConfigurations()); };

            Post["/"] = _ =>
            {
                try
                {
                    var config = this.Bind<ZabbixConnectorConfiguration>();
                    if (config.IsNull())
                    {
                        return
                            Response.AsJson(
                                OperationStatus.CreateFromException("Bind error: ", new NullReferenceException()),
                                HttpStatusCode.BadGateway);
                    }
                    config.NumberOfRetry = 0;
                    config.NumberOfPerformance = 0;
                    config.NumberOfStatus = 0;
                    var saveStatus = webAppRepo.SaveZabbixConnectorConfig(config);
                    var statusCode = saveStatus.Status ? HttpStatusCode.OK : HttpStatusCode.InternalServerError;
                    return Response.AsJson(saveStatus, statusCode);
                }
                catch (Exception ex)
                {
                    Logger.Error($"Post Zabbix Error: {ex.Message}", ex);
                    return Response.AsJson(OperationStatus.CreateFromException($"Post Zabbix Error: {ex.Message}", ex),
                        HttpStatusCode.BadRequest);
                    throw;
                }
            };

            Get["/{id:int}"] = _ =>
            {
                var configId = _.id;
                if (configId == null)
                {
                    return
                        Response.AsJson(
                            OperationStatus.CreateFromException("id is not null?", new ArgumentNullException()),
                            HttpStatusCode.BadRequest);
                }
                ZabbixConnectorConfiguration config = webAppRepo.GetZabbixConnectorConfig(configId);
                return Response.AsJson(config);
            };

            Delete["/{id:int}"] = _ =>
            {
                var configid = _.id;
                if (configid == null)
                {
                    return
                        Response.AsJson(
                            OperationStatus.CreateFromException("Delete error, no id?",
                                new NullReferenceException("cannot get id")), HttpStatusCode.BadRequest);
                }
                OperationStatus delStatus = webAppRepo.DeleteZabbixConfig(configid);
                var statusCode = delStatus.Status ? HttpStatusCode.OK : HttpStatusCode.InternalServerError;
                return Response.AsJson(delStatus, statusCode);
            };

            Delete["/"] = _ =>
            {
                try
                {
                    var config = this.Bind<ZabbixConnectorConfiguration>();
                    if (config.IsNull())
                    {
                        return
                            Response.AsJson(
                                OperationStatus.CreateFromException("Bind Zabbix Config Error",
                                    new NullReferenceException()), HttpStatusCode.BadRequest);
                    }
                    var delStatus = webAppRepo.DeleteZabbixConfig(config);
                    var statusCode = delStatus.Status ? HttpStatusCode.OK : HttpStatusCode.InternalServerError;
                    return Response.AsJson(delStatus, statusCode);
                }
                catch (Exception ex)
                {
                    Logger.Error($"Post Zabbix Error: {ex.Message}", ex);
                    return Response.AsJson(
                        OperationStatus.CreateFromException($"Delete Zabbix Error: {ex.Message}", ex),
                        HttpStatusCode.BadRequest);
                    throw;
                }
            };
        }
    }
}