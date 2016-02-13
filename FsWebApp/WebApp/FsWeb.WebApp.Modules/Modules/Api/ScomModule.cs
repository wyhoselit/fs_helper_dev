namespace FsWeb.WebApp.Modules.Modules.Api
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Reflection;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    using FsWeb.Models;
    using FsWeb.Models.ViewModels;
    using FsWeb.Repository;

    using log4net;

    using Nancy;
    using Nancy.ModelBinding;

    #endregion

    public class ScomModule : NancyModule

    {
        private IWebAppRepository _webAppRepo;

        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public ScomModule(IWebAppRepository webRepo)
            : base("/api/config/scom")
        {
            _webAppRepo = webRepo;
            Get["/"] = _ => { return Response.AsJson(_webAppRepo.GetAllScomConnectorConfigurations()); };

            Post["/", true] = async (x, ctx) =>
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
                        var saveStatus = _webAppRepo.SaveScomConnectorConfig(scomConfig);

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
                    ScomConnectorConfiguration scomConfig = _webAppRepo.GetScomConnectorConfig(configid);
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
                        OperationStatus deleteStatus = _webAppRepo.DeleteScomConfig(id);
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