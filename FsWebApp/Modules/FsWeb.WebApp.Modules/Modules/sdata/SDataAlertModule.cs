using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Reflection;
using Foreshow.Helper;
using FsDashboard.Model;
using FsDashboard.Model.ViewModel;
using FsWeb.Repository;
using FsWeb.Repository.Helpers;
using FsWeb.WebApp.Helpers.Extensions;
using log4net;
using Nancy;
using Nancy.ModelBinding;

namespace FsWeb.WebApp.Modules.Modules.sdata
{
    public class SDataAlertModule : NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private static bool _menuAdded;
        private static readonly InMemoryCache _cacheData = new InMemoryCache(MethodBase.GetCurrentMethod().Name);
        private readonly TimeSpan _cacheTime = TimeSpan.FromSeconds(30);
        public dynamic Model = new ExpandoObject();

        static SDataAlertModule()
        {
            _menuAdded = false;
        }

        public SDataAlertModule(IFsDashboardRepository fsDbRepo, IWebAppRepository webAppRepo)
            : base("/sdata/alert")
        {
            if (!_menuAdded)
            {
                webAppRepo.SideMenus.AddMenu(
                    "Status API",
                    "Alert",
                    "/sdata/alert"
                    );
                _menuAdded = true;
            }
            Get["/"] = _ => { return View["index"]; };

            Get["tva"] =
                Get["topNActiveView"] = _ =>
                {
                    var requestConfig = this.Bind<ApiRequestConfig>();
                    // Default Value;
                    var dataItem = new StatusDataItem();
                    requestConfig.Sort = requestConfig.Sort ?? "alertState,-modificationTime,-repeatCount";


                    var alertView = _cacheData.GetOrSet(
                        () =>
                        {
                            return fsDbRepo
                                .GetFsAlertViews()
                                .Where(w => w.ResolutionState < (int) ResolutionState.Closed)
                                .AsQueryable()
                                .ApplySort(requestConfig.Sort)
                                .ToList();
                        },
                        "sdata.Alert" + requestConfig.ToJson(),
                        _cacheTime
                        );

                    var totalCount = 0;
                    if (alertView != null && alertView.Any())
                    {
                        totalCount = alertView.Count();
                        dataItem.TimeStamp = alertView.Max(m => m.UpdateTime);
                        dataItem.Value = new
                        {
                            TopNArray = alertView
                                .Skip(requestConfig.PageSize*(requestConfig.Page - 1))
                                .Take(requestConfig.PageSize)
                                .DataShapedObject(requestConfig.Fields)
                        };
                    }
                    else
                    {
                        dataItem.Value = new {TopNArray = new List<FsAlertView>()};
                    }
                    return Negotiate
                        .WithView("index")
                        .WithModel(dataItem.Value)
                        .OrPartial(dataItem)
                        .WithHeader("X-Pagination",
                            this.BindTo(new Dictionary<string, string>())
                                .GetPaginationHeader(Request.Url, requestConfig, totalCount)
                        );
                };

            Get["tv"] =
                Get["topNView"] = _ =>
                {
                    var requestConfig = this.Bind<ApiRequestConfig>();
                    // Default Value;
                    var dataItem = new StatusDataItem();
                    requestConfig.Sort = requestConfig.Sort ?? "alertState,-modificationTime,-repeatCount";


                    var alertView = _cacheData.GetOrSet(
                        () =>
                        {
                            return fsDbRepo
                                .GetFsAlertViews()
                                .AsQueryable()
                                .ApplySort(requestConfig.Sort).ToList();
                        },
                        "sdata.Alert." + requestConfig.ToJson(),
                        _cacheTime
                        );
                    var totalCount = 0;
                    if (alertView != null && alertView.Any())
                    {
                        totalCount = alertView.Count();
                        dataItem.TimeStamp = alertView.Max(m => m.UpdateTime);
                        dataItem.Value = new
                        {
                            TopNArray = alertView
                                .Skip(requestConfig.PageSize*(requestConfig.Page - 1))
                                .Take(requestConfig.PageSize)
                                .DataShapedObject(requestConfig.Fields)
                        };
                    }
                    else
                    {
                        dataItem.Value = new {TopNArray = new List<FsAlertView>()};
                    }
                    return Negotiate
                        .WithView("index")
                        .WithModel(dataItem.Value)
                        .OrPartial(dataItem)
                        .WithHeader("X-Pagination",
                            this.BindTo(new Dictionary<string, string>())
                                .GetPaginationHeader(Request.Url, requestConfig, totalCount)
                        );
                };
        }
    }
}