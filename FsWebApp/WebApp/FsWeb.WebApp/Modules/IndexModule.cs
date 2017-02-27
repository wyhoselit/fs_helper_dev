using System;
using System.Linq;
using Foreshow.Helper;
using FsDashboard.Model.ViewModel;
using FsWeb.Repository;
using FsWeb.WebApp.Helpers.Extensions;
using FsWeb.WebApp.Models;
using Nancy;
using Nancy.ModelBinding;

namespace FsWeb.WebApp.Modules
{
    public class IndexModule : NancyModule
    {
        //http://www.jhovgaard.com/from-aspnet-mvc-to-nancy-part-1/
        //http://www.jhovgaard.com/from-aspnet-mvc-to-nancy-part-2/
        public IndexModule(IWebAppRepository webAppRepo)
        {
            //todo: http://www.endycahyono.com/article/nancy-from-mvc-dev/
            Get["/"] = _ => { return GetFsConnectorState(webAppRepo); };
            Get["/fsconnector"] = _ => { return GetFsConnectorState(webAppRepo); };
            Get["/webAppConfig"] = _ =>
            {
                var webconfig = new WebAppConfig();
                return View["webAppConfig", webconfig];
            };

            Get["/home"] = _ => { return View["home"]; };
        }

        private dynamic GetFsConnectorState(IWebAppRepository webAppRepo)
        {
            try
            {
                var requestConfig = this.Bind<ApiRequestConfig>();
                requestConfig.Sort = requestConfig.Sort ?? "-active,-stopped,-numberOfRetry,-lastUpdateTime";

                var fsState = webAppRepo.GetFsConnectorStateView();

                fsState.ConnectorInfos = fsState.ConnectorInfos?.AsQueryable().ApplySort(requestConfig.Sort).ToList();

                return Negotiate
                    .WithView("index")
                    .WithModel(fsState)
                    .OrPartial(fsState);
            }
            catch (Exception exp)
            {
                var err = (Response)$"Error: {exp.Message}\n";
                err.StatusCode = HttpStatusCode.InternalServerError;
                return err;
            }
            
        }
    }
}