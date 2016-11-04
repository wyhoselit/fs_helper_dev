using FsWeb.Repository.Helpers;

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
    using FsWeb.Repository.Nagios.Helpers;

    using FSHelper.Nagios.Model;

    using log4net;

    using Nancy;
    using Nancy.ModelBinding;

    #endregion

    public class NagiosModule : NancyModule
    {
        //private NagiosEngine _engine;

        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private static bool _menuAdded;
        static NagiosModule()
        {
            _menuAdded = false;
        }

        public NagiosModule(IWebAppRepository webAppRepo)
            : base("/api/config/nagios")
        {
            
            if (!_menuAdded)
            {
                //Logger.Debug("TwmModule: Add SideMenus");
                webAppRepo.SideMenus.AddMenu("Connector", "Nagios Connector", "/Admin/Configuration#/nagios");
                _menuAdded = true;
            }

            Get["/"] = _ => { return Response.AsJson(webAppRepo.GetAllNagiosConfigs()); };

            Post["/", true] = async (x, ctx) =>
                {
                    try
                    {
                        var nagiosConfig = this.Bind<NagiosConnectorConfigView>();
                        if (nagiosConfig.IsNull())
                        {
                            return
                                Response.AsJson(
                                    OperationStatus.CreateFromException("Bind error: ", new NullReferenceException()),
                                    HttpStatusCode.BadRequest);
                        }
                        nagiosConfig.NumberOfRetry = 0;
                        nagiosConfig.NumberOfPerformance = 0;
                        nagiosConfig.NumberOfStatus = 0;
                        var saveStatus = webAppRepo.SaveNagiosConfiguration(nagiosConfig);
                        
                        var statusCode = saveStatus.Status ? HttpStatusCode.OK : HttpStatusCode.InternalServerError;
                        return Response.AsJson(saveStatus, statusCode);
                    }
                    catch (Exception ex)
                    {
                        Logger.Error("Post Nagios Error: " + ex.Message, ex);
                        return
                            Response.AsJson(
                                OperationStatus.CreateFromException("Post Nagios Error: ".Add(ex.Message), ex),
                                HttpStatusCode.BadRequest);
                    }
                };

            Patch["/"] = _ =>
                {
                //https://github.com/KevinDockx/JsonPatch.Dynamic
                    //PluralSight Building and Securing a RESTful API for Multiple Clients in ASP.NET
                    //JsonPatch?
                    //var expenseGroup = _repository.GetExpenseGroup(id);
                    //if (expenseGroup == null)
                    //{
                    //    return NotFound();
                    //}

                    //// map
                    //var eg = _expenseGroupFactory.CreateExpenseGroup(expenseGroup);

                    //// apply changes to the DTO
                    //expenseGroupPatchDocument.ApplyTo(eg);
                    // map the DTO with applied changes to the entity, & update
                    //var result = _repository.UpdateExpenseGroup(_expenseGroupFactory.CreateExpenseGroup(eg));
                    return null;
                };

            Get["/{id:int}"] = _ =>
                {
                    var configId = _.id;
                    if (configId == null)
                    {
                        return
                            Response.AsJson(
                                OperationStatus.CreateFromException("id is null? ", new ArgumentNullException()),
                                HttpStatusCode.BadRequest);
                    }
                    NagiosConnectorConfigView nagiosConfig = webAppRepo.GetNagiosConfig(configId);
                    
                    return Response.AsJson(nagiosConfig);
                };

            Delete["/{id:int}"] = _ =>
                {
                    var configid = _.id;
                    if (configid == null)
                    {
                        return
                            Response.AsJson(
                                OperationStatus.CreateFromException(
                                    "Delete error, no id?",
                                    new NullReferenceException("cannot get id")),
                                HttpStatusCode.BadRequest);
                    }
                    OperationStatus deleteStatus = webAppRepo
                        .DeleteNagiosConfig(configid);
                    var statusCode = deleteStatus.Status ? HttpStatusCode.OK : HttpStatusCode.InternalServerError;
                    return Response.AsJson(deleteStatus, statusCode);
                };
            Delete["/", true] = async (x, ctx) =>
            {
                    try
                    {
                        var nagiosConfig = this.Bind<NagiosConnectorConfigView>();
                        if (nagiosConfig.IsNull())
                        {
                            return
                                Response.AsJson(
                                    OperationStatus.CreateFromException("Bind error: ", new NullReferenceException()),
                                    HttpStatusCode.BadRequest);
                        }
               
                OperationStatus deleteStatus = webAppRepo
                    .DeleteNagiosConfig(nagiosConfig);
                var statusCode = deleteStatus.Status ? HttpStatusCode.OK : HttpStatusCode.InternalServerError;
                return Response.AsJson(deleteStatus, statusCode);
                    }
                    catch (Exception ex)
                    {
                        Logger.Error("Post Nagios Error: " + ex.Message, ex);
                        return
                            Response.AsJson(
                                OperationStatus.CreateFromException("Post Nagios Error: ".Add(ex.Message), ex),
                                HttpStatusCode.BadRequest);
                    }

            };

            Get["/{id:int}/configtest"] = _ =>
                {
                    var configId = _.id;
                    if (configId == null)
                    {
                        return
                            Response.AsJson(
                                OperationStatus.CreateFromException("id is null? ", new ArgumentNullException()),
                                HttpStatusCode.BadRequest);
                    }
                    OperationStatus nagiosConfigTest = webAppRepo.GetNagiosConfigConnectionState((int)configId);
                    return Response.AsJson(nagiosConfigTest);
                };

            Get["/configtest"] = _ =>
                {
                    var opStatus = new OperationStatus { Status = true };
                    try
                    {
                        var nagiosConfig = this.Bind<NagiosConnectorConfigView>();
                        opStatus = webAppRepo.GetNagiosConfigConnectionState(nagiosConfig);

                        return Response.AsJson(opStatus);
                    }
                    catch (Exception ex)
                    {
                        Logger.Error("Nagios Check Config Error: " + ex.Message, ex);
                        return Response.AsJson(OperationStatus.CreateFromException("Nagios Check Config Error: ", ex));
                    }
                };

            Get["/{id:int}/filters"] = _ =>
                {
                    var configId = _.id;
                    if (configId == null)
                    {
                        return
                            Response.AsJson(
                                OperationStatus.CreateFromException("id is null? ", new ArgumentNullException()),
                                HttpStatusCode.BadRequest);
                    }
                    var filters = new List<NagiosFilter>();

                    var stateFilters = new List<NagiosServiceStateFilter>();

                    filters.Add(
                        new NagiosFilter
                            {
                                Active = true,
                                Filter =
                                    (new NagiosServiceStateFilter { HostGroup = "test test2 test" }).ToJson()
                            });
                    filters.Add(
                        new NagiosFilter
                            {
                                Active = true,
                                Filter =
                                    (new NagiosServiceStateFilter { HostAlias = "test test2 test" }).ToJson()
                            });
                    return Response.AsJson(filters);
                };
        }
    }
}