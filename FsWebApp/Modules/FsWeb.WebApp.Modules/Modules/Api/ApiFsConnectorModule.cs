using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nancy;
using log4net;
using System.Reflection;
using Foreshow.Helper;
using FsDashboard.Model.ViewModel;
using FsWeb.Models;
using FsWeb.Repository;
using FsWeb.Repository.Helpers;
using FsWeb.WebApp.Helpers.Extensions;
using Nancy.ModelBinding;

namespace FsWeb.WebApp.Modules.Modules.Api
{
    
    public class ApiFsConnectorModule : NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private static bool _menuAdded;

        static ApiFsConnectorModule()
        {
            _menuAdded = false;
        }
        public ApiFsConnectorModule(IWebAppRepository webAppRepo, IFsDashboardRepository fsdbRepository)
            : base("/api/fsconnector")
        {
            if (!_menuAdded)
            {
                //Logger.Debug("TwmModule: Add SideMenus");
                webAppRepo.SideMenus.AddMenu("FS Connector", "Connector Status", "/api/fsconnector");
                _menuAdded = true;
            }

            Get["/"] = _ =>
            {
                var requestConfig = this.Bind<ApiRequestConfig>();
                requestConfig.Sort = requestConfig.Sort ?? "-active,-stopped,-numberOfRetry,-lastUpdateTime";


                var fsState = webAppRepo.GetFsConnectorStateView();
                fsState.ConnectorInfos = fsState.ConnectorInfos
                    .AsQueryable()
                    .ApplySort(requestConfig.Sort)
                    .ToList();


                return Negotiate
                    .WithView("index")
                    .WithModel(fsState)
                    .OrPartial(fsState);
            };
            Get["/CleanCache"] = _ => { return Response.AsJson(fsdbRepository.CleanCache()); };

            Get["CacheStatus"] = _ =>
            {
                return Response.AsJson(
                    fsdbRepository.GetCacheStatus());
            };

        }
    }
}
