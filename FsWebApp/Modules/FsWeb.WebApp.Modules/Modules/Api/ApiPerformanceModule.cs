using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Foreshow.Helper;
using Foreshow.Helper.Statistics;
using FsDashboard.Model;
using FsDashboard.Model.ViewModel;
using FsWeb.Repository;
using FsWeb.Repository.Helpers;
using FsWeb.WebApp.Helpers.Extensions;
using log4net;
using Nancy;
using Nancy.ModelBinding;

namespace FsWeb.WebApp.Modules.Api
{

    #region

    #endregion

    public class ApiPerformanceModule : NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private static bool _menuAdded;
        private static readonly InMemoryCache _cacheData = new InMemoryCache(MethodBase.GetCurrentMethod().DeclaringType?.Name ?? "DefaultCache");
        private readonly TimeSpan _cacheTime = TimeSpan.FromSeconds(30);

        static ApiPerformanceModule()
        {
            Logger.Debug("ApiHealthStateModule: menuAdd?" + _menuAdded);
            _menuAdded = false;
        }

        public ApiPerformanceModule(IFsDashboardRepository fsDbRepo, IWebAppRepository webAppRepo)
            : base("/api/performance")
        {
            if (!_menuAdded)
            {
                Logger.Debug("ApiHealthStateModule: Add SideMenus");
                webAppRepo.SideMenus.AddMenu("FS Dashboard", "Performance", "/fsdashboard#/performance");
                _menuAdded = true;
            }

            //this.RequiresAuthentication();
            //Func<Request, bool> _isNotApiClient = request => !request.Headers.UserAgent.Match("curl");

            //http://www.codeproject.com/Articles/886139/CRUD-Operations-in-NancyFx-using-ASP-NET-and
            //http://alexboyd.me/2014/03/nancyfx-ef-crud/
            //http://www.codeproject.com/Articles/680119/Creating-a-REST-Server-for-a-CRUD-Web-Application
            //http://www.c-sharpcorner.com/UploadFile/g_arora/crud-operations-in-nancyfx-using-Asp-Net-and-fluentnhibernat/

            var dbConfig = webAppRepo.GetFsDashboardConfigCache();

            Get["/urlTest"] = _ =>
            {
                //http://stackoverflow.com/questions/17002179/get-nancy-request-information
                var responseThing = new
                {
                    Request.Headers,
                    Request.Query,
                    Request.Form,
                    //this.Request.Session,
                    Request.Method,
                    Request.Url,
                    Request.Path
                };

                //    "query": {
                //        "sort": "-value,-modificationTime",
                //        "pagesize": "100"
                //    },
                //    "url": {
                //        "scheme": "http",
                //        "hostName": "",
                //        "port": null,
                //        "basePath": "",
                //        "path": "/api/performance/urlTest",
                //        "query": "?sort=-value%2c-modificationTime&pagesize=100",
                //        "siteBase": "http://",
                //        "isSecure": false
                //    },
                return Response.AsJson(responseThing);
            };

            Get["/"] = _ =>
            {
                var filter = this.Bind<FsDbPerformanceFilter>();

                //Logger.Debug("filter: " + filter.ToJsonNullIgnore());
                var requestConfig = this.Bind<ApiRequestConfig>();

                //Logger.Debug("Request Config: " + requestConfig.ToJsonNullIgnore());

                requestConfig.Sort = requestConfig.Sort ?? "-value,-modificationTime,healthState";

                requestConfig = requestConfig.ApplyColorSchema(webAppRepo);


                var perfViews = _cacheData.GetOrSet(
                            () =>
                            {
                                return fsDbRepo
                                    .GetFsPerformanceViews(filter);
                            },
                            $"GetFsPerformanceViews.{filter.ToJson()}",
                            TimeSpan.FromSeconds(20)
                            );
                if (!perfViews.Any())
                {
                    Logger.Debug($"Api/Get/: perfViews.Filter: {perfViews.Count}/ {filter.ToJson()}");
                    var empty = new List<FsPerformanceView>
                    {
                        new FsPerformanceView("NA")
                    };
                    return
                        Negotiate
                            .WithView("index")
                            .WithModel(empty)
                            .OrPartial(empty)
                            .WithStatusCode(HttpStatusCode.Accepted);
                }

                // calculate data for metadata
                var totalCount = perfViews.Count();

                perfViews = perfViews
                    .ApplyReplace(requestConfig)
                    .ApplyAlertState(requestConfig);
                var analysisValue = perfViews.Select(v => v.Value).ToList().GetAnalysisData();

                requestConfig = requestConfig.ApplyColorRange(analysisValue);
                perfViews = perfViews
                    .ApplySort(requestConfig.Sort)
                    .ApplyRowNumber();
                // ensure the page size isn't larger than the maximum.
                //if (pageSize > maxPageSize)
                //{
                //    pageSize = maxPageSize;
                //}


                //if (requestConfig.ColorRangeScheme.IsNull() || !requestConfig.ColorRangeScheme.Any())
                //{
                //    requestConfig.ColorRangeScheme = new[]
                //                                         {
                //                                             dbConfig["informationcolor"], dbConfig["warningcolor"],
                //                                             dbConfig["criticalcolor"]
                //                                         };
                //}


                var returnView =
                    perfViews
                        .Skip(requestConfig.PageSize*(requestConfig.Page - 1))
                        .Take(requestConfig.PageSize)
                        .ToList()
                        .ApplyColor(requestConfig);

                return Negotiate
                    .WithView("index")
                    .WithModel(returnView)
                    .OrPartial(returnView)
                    //.WithHeader("Cache-Control", "no-store")
                    .WithHeader("X-Pagination",
                        this.BindTo(new Dictionary<string, string>())
                            .GetPaginationHeader(Request.Url, requestConfig, totalCount)
                    );

                //return Response.AsJson(returnView)
                //    .WithHeader(
                //        "X-Pagination",
                //        this.BindTo(new Dictionary<string, string>())
                //            .GetPaginationHeader(Request.Url, requestConfig, totalCount));
            };

            Post["/"] = _ => { return HttpStatusCode.NotImplemented; };

            Put["/{id:int}"] = _ => { return HttpStatusCode.NotImplemented; };

            Delete["/{id:int}"] = _ => { return HttpStatusCode.NotImplemented; };

            Patch["/{id:int}"] = _ => { return HttpStatusCode.NotImplemented; };

            //Get["/list", ctx => _isNotApiClient.Invoke(ctx.Request)] = p => { return "Get Performance List."; };

            Get["/list"] = p =>
            {
                var message = "Get Performance List API.";
                return Response.AsJson(message);
            };

            Get["/Property"] = _ =>
            {
                var filter = new FsDbPerformanceFilter();
                var perfView = new FsPerformanceView();
                var requestConfig = new ApiRequestConfig();
                return Response.AsJson(new
                {
                    filter,
                    perfView,
                    requestConfig
                });
            };

            Get["/field/{getProp}/{search?}"] = _ =>
            {
                //Binding request.
                var filter = this.Bind<FsDbPerformanceFilter>();
                //Logger.Debug("filter: " + filter.ToJsonNullIgnore());
                var requestConfig = this.Bind<ApiRequestConfig>();
                //Logger.Debug("requestConfig: " + requestConfig.ToJsonNullIgnore());

                string getProp = _.getProp;
                string search = _.search;

                Logger.Debug("getProp: " + getProp);

                //http://stackoverflow.com/questions/19540674/linq-group-by-query-using-reflected-property-name
                try
                {
                    var perfView = _cacheData.GetOrSet(
                            () =>
                            {
                                return fsDbRepo
                                    .GetFsPerformanceViews(filter);
                            },
                            $"GetFsPerformanceViews.{filter.ToJson()}",
                            TimeSpan.FromSeconds(20)
                            );
                    var analysisValue = perfView.Select(v => v.Value).ToList().GetAnalysisData();
                    requestConfig = requestConfig
                        .ApplyColorSchema(webAppRepo)
                        .ApplyColorRange(analysisValue);
                    perfView = perfView
                        .ApplyAlertState(requestConfig)
                        .ApplySort(requestConfig.Sort)
                        .ToList();
                    //c.GetType().GetProperty(getProp).GetValue(c, null)
                    var totalcount = perfView.Count();

                    if (!perfView.Any())
                    {
                        var data = new List<string>();
                        Response.AsJson(data, HttpStatusCode.Accepted);
                    }


                    var propList =
                        perfView
                            .GroupBy(c => c.GetPropertyValue(getProp))
                            .Select(t => t.Key as string)
                            .Where(s => s != string.Empty && s.StringFilter(search, filter.SplitBy))
                            .Take(requestConfig.PageSize)
                            .ToList();

                    return Response.AsJson(propList);
                }
                catch (Exception exp)
                {
                    return Response.AsJson(exp, HttpStatusCode.InternalServerError);
                }
            };
        }
    }
}