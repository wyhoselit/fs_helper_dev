using System;
using FsDashboard.Model.ViewModel;
using FsWeb.Elk.Repository;
using FsWeb.WebApp.Elk.Models;
using FsWeb.WebApp.Helpers.Extensions;
using Nancy;
using Nancy.ModelBinding;

namespace FsWeb.WebApp.Elk.Modules
{
    public class IndexModule : NancyModule
    {
        //http://www.jhovgaard.com/from-aspnet-mvc-to-nancy-part-1/
        //http://www.jhovgaard.com/from-aspnet-mvc-to-nancy-part-2/
        public IndexModule(IWebAppElkRepository webAppRepo)
        {
            //todo: http://www.endycahyono.com/article/nancy-from-mvc-dev/
            Get["/"] =
                Get["/fsconnector"] =
                    _ =>
                    {
                        return null;
                        //return GetFsConnectorState(webAppRepo);
                    };

            Get["/webAppConfig"] = _ =>
            {
                var webconfig = new WebAppConfig();
                return View["webAppConfig", webconfig];
            };

            Get["/home"] = _ => { return View["home"]; };
        }

        private dynamic GetFsConnectorState(IWebAppElkRepository webAppRepo)
        {
            try
            {
                var requestConfig = this.Bind<ApiRequestConfig>();
                requestConfig.Sort = requestConfig.Sort ?? "-active,-stopped,-numberOfRetry,-lastUpdateTime";
                return null;
                //var fsState = webAppRepo.GetFsConnectorStateView();

                //fsState.ConnectorInfos = fsState.ConnectorInfos?
                //    .ApplySort(requestConfig.Sort)
                //    .ToList();

                //return Negotiate
                //    .WithView("index")
                //    .WithModel(fsState)
                //    .OrPartial(fsState);
            }
            catch (Exception exp)
            {
                var err = (Response) $"Error: {exp.Message}\n";
                err.StatusCode = HttpStatusCode.InternalServerError;
                return err;
            }
        }
    }
}