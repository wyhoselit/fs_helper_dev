using Nancy;

namespace FsWeb.WebApp.Modules.Modules.Api
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    using FsWeb.Models;
    using FsWeb.Repository;
    using FsWeb.Repository.Helpers.Nagios;

    using FSHelper.Nagios.Model;

    using log4net;

    using Nancy.ModelBinding;

    public class NagiosModule : NancyModule
    {
        private IWebAppRepository _webAppRepo;

        private NagiosEngine _engine;

        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public NagiosModule(IWebAppRepository repository)
            : base("/api/config/nagios")
        {
            _webAppRepo = repository;
            Get["/"] = _ =>
            {
                return Response.AsJson(_webAppRepo.GetAllNagiosConfigs());
            };

            

            Post["/", true] = async (x, ctx) =>
            {
                try
                {
                    var nagiosConfig = this.Bind<NagiosConnectorConfiguration>();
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
                    var saveStatus = _webAppRepo.SaveNagiosConfiguration(nagiosConfig);
                    //var updateConfig = saveStatus.Data as NagiosConnectorConfiguration;

                    //updateConfig.Password = nagiosConfig.Password.Decrypt();
                    //saveStatus.Data = updateConfig;

                    var statusCode = saveStatus.Status ? HttpStatusCode.OK : HttpStatusCode.InternalServerError;
                    return Response.AsJson(saveStatus, statusCode);

                }
                catch (Exception ex)
                {
                    Logger.Error("Post Nagios Error: " + ex.Message
                        , ex);
                    return
                        Response.AsJson(
                            OperationStatus.CreateFromException("Post Nagios Error: ".Add(ex.Message), ex),
                            HttpStatusCode.BadRequest);
                }
             };

            Patch["/"] = _ =>
                {
                    //PluralSight Building and Securing a RESTful API for Multiple Clients in ASP.NET
                    //JsonPatch?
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
                NagiosConnectorConfiguration nagiosConfig = _webAppRepo.GetNagiosConfig(configId);
                nagiosConfig.Password = nagiosConfig.Password.Decrypt();
                return Response.AsJson(nagiosConfig);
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
                OperationStatus nagiosConfigTest = this._webAppRepo.GetNagiosConfigConnectionState((int)configId);
                return Response.AsJson(nagiosConfigTest);
            };

            Get["/configtest"] = _ =>
                {
                    var opStatus = new OperationStatus { Status = true };
                try
                {
                    var nagiosConfig = this.Bind<NagiosConnectorConfiguration>();
                    nagiosConfig.Password = nagiosConfig.Password.Encrypt();
                    opStatus = _webAppRepo.GetNagiosConfigConnectionState(nagiosConfig);

                    return Response.AsJson(opStatus);
                }
                catch (Exception ex)
                {
                    Logger.Error("Nagios Check Config Error: " + ex.Message
                        , ex);
                    return
                        Response.AsJson(
                            OperationStatus.CreateFromException("Nagios Check Config Error: ", ex)
                            );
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
                                (new NagiosServiceStateFilter() { HostGroup = "test test2 test" }).ToJson()
                        });
                filters.Add(
                        new NagiosFilter
                        {
                            Active = true,
                            Filter = (new NagiosServiceStateFilter()
                            {
                                HostAlias = "test test2 test"
                            }).ToJson()
                        }
                    );
                return Response.AsJson(filters);

            };

        }
    }
}