using System;
using System.Reflection;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsWeb.Models;
using FsWeb.Repository;
using log4net;
using Nancy;
using Nancy.ModelBinding;

namespace FsWeb.WebApp.Modules.Icinga.Api
{
    public class IcingaModule : NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public IcingaModule(IWebAppRepository webAppRepo)
            : base("/api/config/icinga")
        {
            Get["/"] = _ => { return Response.AsJson(webAppRepo.GetAllIcingaConnectorConfiguations()); };

            Post["/"] = _ =>
            {
                try
                {
                    var config = this.Bind<IcingaConnectorConfiguration>();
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
                    var saveStatus = webAppRepo.SaveIcingaConnectorConfiguration(config);
                    var statusCode = saveStatus.Status ? HttpStatusCode.OK : HttpStatusCode.InternalServerError;
                    return Response.AsJson(saveStatus, statusCode);
                }
                catch (Exception ex)
                {
                    Logger.Error($"Post Icinga Error: {ex.Message}", ex);
                    return Response.AsJson(OperationStatus.CreateFromException($"Post Icinga Error: {ex.Message}", ex),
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
                IcingaConnectorConfiguration config = webAppRepo.GetIcingaConnectorConfiguation(configId);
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
                OperationStatus delStatus = webAppRepo.DeleteIcingaConnectorConfiguration(configid);
                var statusCode = delStatus.Status ? HttpStatusCode.OK : HttpStatusCode.InternalServerError;
                return Response.AsJson(delStatus, statusCode);
            };

            Delete["/"] = _ =>
            {
                try
                {
                    var config = this.Bind<IcingaConnectorConfiguration>();
                    if (config.IsNull())
                    {
                        return
                            Response.AsJson(
                                OperationStatus.CreateFromException("Bind Icinga Config Error",
                                    new NullReferenceException()), HttpStatusCode.BadRequest);
                    }
                    var delStatus = webAppRepo.DeleteIcingaConnectorConfiguration(config);
                    var statusCode = delStatus.Status ? HttpStatusCode.OK : HttpStatusCode.InternalServerError;
                    return Response.AsJson(delStatus, statusCode);
                }
                catch (Exception ex)
                {
                    Logger.Error($"Post Icinga Error: {ex.Message}", ex);
                    return Response.AsJson(
                        OperationStatus.CreateFromException($"Delete Icinga Error: {ex.Message}", ex),
                        HttpStatusCode.BadRequest);
                    throw;
                }
            };
        }
    }
}