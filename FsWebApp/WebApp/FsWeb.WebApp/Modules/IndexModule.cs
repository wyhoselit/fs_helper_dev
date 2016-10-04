using System.Linq;
using Foreshow.Helper;
using FsDashboard.Model.ViewModel;
using FsWeb.Repository;
using FsWeb.WebApp.Modules.Extensions;
using Nancy.ModelBinding;

namespace FsWeb.WebApp.Modules
{
    using FsWeb.WebApp.Models;

    using Nancy;

    public class IndexModule : NancyModule
    {
        //http://www.jhovgaard.com/from-aspnet-mvc-to-nancy-part-1/
        //http://www.jhovgaard.com/from-aspnet-mvc-to-nancy-part-2/
        public IndexModule(IWebAppRepository webAppRepo)
        {
            //todo: http://www.endycahyono.com/article/nancy-from-mvc-dev/
            this.Get["/"] = _ =>
                {
                    return GetFsConnectorState(webAppRepo);
                };
            this.Get["/fsconnector"] = _ =>
            {
                return GetFsConnectorState(webAppRepo);
            };
            this.Get["/webAppConfig"] = _ =>
                {
                    var webconfig = new WebAppConfig();
                    return this.View["webAppConfig", webconfig];
                };

            this.Get["/home"] = _ =>
                { return this.View["home"]; };
        }

        private dynamic GetFsConnectorState(IWebAppRepository webAppRepo)
        {
            
            var requestConfig = this.Bind<ApiRequestConfig>();
            requestConfig.Sort = requestConfig.Sort ?? "-active,-stopped,-numberOfRetry,-lastUpdateTime";

            var fsState = webAppRepo.GetFsConnectorStateView();
            fsState.ConnectorInfos = fsState.ConnectorInfos.AsQueryable().ApplySort(requestConfig.Sort).ToList();

            return Negotiate
                .WithView("index")
                .WithModel(fsState)
                .OrPartial(fsState);
        }
    }
}