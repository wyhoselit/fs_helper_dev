namespace FsWeb.WebApp.Modules.Api
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using System.Text.RegularExpressions;

    using Foreshow.Helper;
    using Foreshow.Helper.Statistics;

    using FsDashboard.Model;
    using FsDashboard.Model.ViewModel;

    using FsWeb.Models;
    using FsWeb.Repository;
    using FsWeb.WebApp.Modules.Extensions;
    using FsWeb.WebApp.Modules.Helper;

    using log4net;

    using Nancy;
    using Nancy.ModelBinding;

    #endregion

    public class ApiPerformanceModule : NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public ApiPerformanceModule(IFsDashboardRepository fsDbRepo, IWebAppRepository webAppRepo)
            : base("/api/performance")
        {
            //this.RequiresAuthentication();
            Func<Request, bool> _isNotApiClient = request => !request.Headers.UserAgent.Match("curl");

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
                                                this.Request.Headers,
                                                this.Request.Query,
                                                this.Request.Form,
                                                //this.Request.Session,
                                                this.Request.Method,
                                                this.Request.Url,
                                                this.Request.Path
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
            Get["/Property"] = _ =>
                {
                    var filter = new FsPerformanceView();
                    var requestConfig = new ApiRequestConfig();
                    return Response.AsJson(new
                                               {
                                                   filter, 
                                                   requestConfig
                                               });

                };
            Get["/"] = _ =>
                {
                    FsDbPerformanceFilter filter = this.Bind<FsDbPerformanceFilter>();

                    //if (Request.Query["filter"])
                    //{
                    //    try
                    //    {
                    //        var queryFilter = Request.Query["filter"].ToString().FromJson<FsDbPerformanceFilter>();
                    //        filter = queryFilter.IsNull() ? filter : queryFilter;
                    //    }
                    //    catch (Exception)
                    //    {
                    //     }
                        
                       
                    //}
                    Logger.Debug("filter: " + filter.ToJsonNullIgnore());
                    ApiRequestConfig requestConfig = this.Bind<ApiRequestConfig>();
                    //if (Request.Query["config"])
                    //{
                    //    try
                    //    {
                    //        var queryConfig = Request
                    //    }
                    //    catch (Exception)
                    //    {
                            
                    //    }
                    //}

                    Logger.Debug("Request Config: " + requestConfig.ToJsonNullIgnore());

                    requestConfig.Sort = requestConfig.Sort ?? "-value,-modificationTime";

                    var perfView = fsDbRepo.GetFsPerformanceViews(filter)
                        .AsQueryable()
                        .ApplySort(requestConfig.Sort);

                    if (!perfView.Any())
                    {
                        return Response.AsJson(new List<FsPerformanceView>()
                                                   {
                                                       new FsPerformanceView("NA")
                                                   }, 
                            HttpStatusCode.NoContent);
                    }
                    var analysisValue = perfView.Select(v => v.Value).ToList().GetAnalysisData();

                    requestConfig = requestConfig.ApplyColorSchema(webAppRepo);
                    requestConfig = requestConfig.ApplyColorRange(analysisValue);

                    // ensure the page size isn't larger than the maximum.
                    //if (pageSize > maxPageSize)
                    //{
                    //    pageSize = maxPageSize;
                    //}

                    // calculate data for metadata
                    var totalCount = perfView.Count();

                    //if (requestConfig.ColorRangeScheme.IsNull() || !requestConfig.ColorRangeScheme.Any())
                    //{
                    //    requestConfig.ColorRangeScheme = new[]
                    //                                         {
                    //                                             dbConfig["informationcolor"], dbConfig["warningcolor"],
                    //                                             dbConfig["criticalcolor"]
                    //                                         };
                    //}
                    

                    var returnView =
                        perfView.Skip(requestConfig.PageSize * (requestConfig.Page - 1))
                            .Take(requestConfig.PageSize)
                            .ToList()
                            .ApplyReplace(requestConfig)
                            .ApplyColor(requestConfig);

                    return Response.AsJson(returnView)
                        .WithHeader(
                            "X-Pagination",
                            this.BindTo(new Dictionary<string, string>())
                                .GetPaginationHeader(Request.Url, requestConfig, totalCount));
                };

            Post["/"] = _ => { return HttpStatusCode.NotImplemented; };

            Put["/{id:int}"] = _ => { return HttpStatusCode.NotImplemented; };

            Delete["/{id:int}"] = _ => { return HttpStatusCode.NotImplemented; };

            Patch["/{id:int}"] = _ => { return HttpStatusCode.NotImplemented; };

            this.Get["/list", ctx => _isNotApiClient.Invoke(ctx.Request)] = p => { return "Get Performance List."; };

            this.Get["/list"] = p =>
                {
                    var message = "Get Performance List API.";
                    return this.Response.AsJson(message);
                };

            this.Get["/field/{getProp}/{search?}"] = _ =>
                {
                    //Binding request.
                    FsDbPerformanceFilter filter = this.Bind<FsDbPerformanceFilter>();
                    Logger.Debug("filter: " + filter.ToJsonNullIgnore());
                    ApiRequestConfig requestConfig = this.Bind<ApiRequestConfig>();
                    Logger.Debug("requestConfig: " + requestConfig.ToJsonNullIgnore());

                    string getProp = _.getProp;
                    string search = _.search;

                    Logger.Debug("getProp: " + getProp);

                    //http://stackoverflow.com/questions/19540674/linq-group-by-query-using-reflected-property-name
                    try
                    {
                        var perfList = fsDbRepo.GetFsPerformanceViews(filter)
                            .AsQueryable()
                            .ApplySort(requestConfig.Sort);
                        //c.GetType().GetProperty(getProp).GetValue(c, null)
                        var totalcount = perfList.Count();

                        if (!perfList.Any())
                        {
                            var data = new List<string>();
                            Response.AsJson(data, HttpStatusCode.NoContent);
                        }
                        var propList =
                            perfList.GroupBy(c => c.GetPropertyValue(getProp))
                                .Select(t => t.Key)
                                .Where(s => search.IsEmpty() || s.ToString().Match(search, RegexOptions.IgnoreCase))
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