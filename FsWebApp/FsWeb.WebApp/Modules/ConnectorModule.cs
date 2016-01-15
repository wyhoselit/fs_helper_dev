namespace FsWeb.WebApp.Modules
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;

    using Foreshow.Helper;

    using FsWeb.Models;
    using FsWeb.WebApp.ViewModels;

    using log4net;

    using Nancy;

    public class ConnectorModule : NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public List<FsConnectorConfiguration> GetConfig()
        {
            var connectorConfig = new List<FsConnectorConfiguration>();

            connectorConfig.AddRange(
                new []
                    {
                        new FsConnectorConfiguration
                            {
                                Id = 1,
                                CacheDbSec = 60,
                                ConnectorType = "Nagios",
                                Database = "Nagios",
                                Password = "dja;u3123;",
                                Server = "localhost",
                                Username = "dbuser"
                            },
                        new FsConnectorConfiguration
                            {
                                Id = 2,
                                CacheDbSec = 60,
                                ConnectorType = "Scom",
                                Database = "OperationManager",
                                Password = "dja;u3123;",
                                Server = "localhost",
                                Username = "dbuser"
                            }
                        }
                );
            return connectorConfig;
        }
        public ConnectorModule()
            : base("/Connector")
        {
            
            //this.RequiresAuthentication();
            this.Get["/"] = _ =>
                {
                    var configJson = this.GetConfig(); //.ToJson();
                    return this.View["Index", configJson];
                };

            this.Get["/add"] = _ =>
            { return this.View["Add"]; };

            this.Get["/list"] = _ =>
            {
                return "Get Connector List.".ToJson();
            };

            this.Get["/Details/{id}"] = _ =>
                {
                    var id = _.id;
                    var filter = this.Request.Query["filter"];

                    if (id == null)
                    {
                        return HttpStatusCode.BadRequest;
                    }
                    var config = this.GetConfig().FirstOrDefault(w => w.Id == id);
                    if (config == null)
                    {
                        return HttpStatusCode.NotFound;
                    }
                    var configViewModel = new WebAppConnectorViewConfigViewModel();
                    configViewModel.CopyFrom(config);
                    configViewModel.OperationStatus.Status = true;
                    configViewModel.OperationStatus.Message = "Get Data From View Model.";
                    return this.View["Details", configViewModel];
                };
        }
    }
}
