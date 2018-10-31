using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Foreshow.Helper;
using FsDashboard.Model;
using FsDashboard.Model.ViewModel;
using FsWeb.Repository;
using FsWeb.WebApp.Helpers.Extensions;
using log4net;
using Nancy;
using Nancy.ModelBinding;

namespace FsWeb.WebApp.Modules.Modules.ExtraData
{
    public class ExtraDataModule : NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private static bool _menuAdded;

        public ExtraDataModule(IWebAppRepository webAppRepo, IFsDashboardRepository fsDbRepo)
            : base("/extradata")
        {

            Get["/healthstate"] = _ =>
            {
                var filter = this.Bind<FsDbHealthStateFilter>();
                //Logger.Debug(filter.ToJsonNullIgnore());
                var requestConfig = this.Bind<ApiRequestConfig>();

                Logger.Debug($"/extradata/healthstate: {requestConfig.ToJsonNullIgnore()}");



                var sViews = fsDbRepo.CacheData.GetOrSet(() =>
                {
                    return fsDbRepo.GetExtraDataView(filter,requestConfig.Fields);
                },
                            $"GetFsExtraDataHealthStateView.{filter.ToJson()}+{requestConfig.Fields.ToJson()}",
                            TimeSpan.FromSeconds(20));
                Logger.Debug($"ExtraDataModule/healthstate: filter{filter.ToJson()} return : # {sViews.Count}");

                if (!sViews.Any())
                {
                    var empty = new List<FsExtraDataView>
                    {
                        new FsExtraDataView()
                    };
                    return
                        Negotiate
                            .WithView("index")
                            .WithModel(empty)
                            .OrPartial(empty)
                            .WithStatusCode(HttpStatusCode.Accepted);
                }


                return Negotiate
                            .WithView("index")
                            .WithModel(sViews)
                            .OrPartial(sViews);
            };


            Get["/performance"] = _ =>
            {
                var filter = this.Bind<FsDbPerformanceFilter>();
                //Logger.Debug(filter.ToJsonNullIgnore());
                var requestConfig = this.Bind<ApiRequestConfig>();
                
                Logger.Debug($"/extradata/performance {requestConfig.ToJsonNullIgnore()}");

                var sViews = fsDbRepo.CacheData.GetOrSet(() =>
                {
                    return fsDbRepo.GetExtraDataView(filter, requestConfig.Fields);
                },
                            $"GetFsExtraDataPerformanceView.{filter.ToJson()}+{requestConfig.Fields.ToJson()}",
                            TimeSpan.FromSeconds(20));
                Logger.Debug($"ExtraDataModule/performance: filter{filter.ToJson()} return : # {sViews.Count}");

                if (!sViews.Any())
                {
                    var empty = new List<FsExtraDataView>
                    {
                        new FsExtraDataView()
                    };
                    return
                        Negotiate
                            .WithView("index")
                            .WithModel(empty)
                            .OrPartial(empty)
                            .WithStatusCode(HttpStatusCode.Accepted);
                }

                return Negotiate
                            .WithView("index")
                            .WithModel(sViews)
                            .OrPartial(sViews);
            };
        }
    }
}