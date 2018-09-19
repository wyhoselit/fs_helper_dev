using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using Foreshow.Helper;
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
    public class ApiHealthStateModule : NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private static bool _menuAdded;
        private static readonly InMemoryCache _cacheData = new InMemoryCache(MethodBase.GetCurrentMethod().DeclaringType?.Name ?? "DefaultCache");
        private readonly TimeSpan _cacheTime = TimeSpan.FromSeconds(30);

        static ApiHealthStateModule()
        {
            Logger.Debug("ApiHealthStateModule: menuAdd?" + _menuAdded);
            _menuAdded = false;
        }

        public ApiHealthStateModule(IFsDashboardRepository fsDbRepo, IWebAppRepository webAppRepo)
            : base("/api/healthstate")
        {
            if (!_menuAdded)
            {
                Logger.Debug("ApiHealthStateModule: Add SideMenus");
                webAppRepo.SideMenus.AddMenu("FS Dashboard", "Healthstate", "/fsdashboard#/healthstate");
                _menuAdded = true;
            }

            //var dbConfig = webAppRepo.GetFsDashboardConfigCache();

            Get["/"] = _ =>
            {
                var filter = this.Bind<FsDbHealthStateFilter>();
                //Logger.Debug(filter.ToJsonNullIgnore());
                var requestConfig = this.Bind<ApiRequestConfig>();

                requestConfig.Sort = requestConfig.Sort ?? "healthState,-modificationTime";

                var sViews = _cacheData.GetOrSet(() =>
                {
                    return fsDbRepo.GetFsHealthStateViews(filter);
                },
                            $"GetFsHealthStateViews.{filter.ToJson()}",
                            TimeSpan.FromSeconds(20));
                
                if (sViews == null || !sViews.Any())
                {
                    var empty = new List<FsHealthStateView>
                    {
                        new FsHealthStateView()
                    };
                    return
                        Negotiate
                            .WithView("index")
                            .WithModel(empty)
                            .OrPartial(empty)
                            .WithStatusCode(HttpStatusCode.Accepted);
                }
                sViews = sViews
                    .ApplyReplace(requestConfig)
                    .ApplySort(requestConfig.Sort)
                    .ApplyRowNumber();

                var totalCount = sViews.Count();

                var resultData = sViews
                    .Skip(requestConfig.PageSize*(requestConfig.Page - 1))
                    .Take(requestConfig.PageSize)
                    ;

                return Negotiate
                    .WithView("index")
                    .WithModel(resultData)
                    .OrPartial(resultData)
                    //.WithHeader("Cache-Control", "no-store")
                    .WithHeader("X-Pagination",
                        this.BindTo(new Dictionary<string, string>())
                            .GetPaginationHeader(Request.Url, requestConfig, totalCount)
                    );

                //return Response.AsJson(resultData)
                //    .WithHeader(
                //        "X-Pagination",
                //        this.BindTo(new Dictionary<string, string>())
                //            .GetPaginationHeader(Request.Url, requestConfig, totalCount));
            };

            Get["/list"] = p => { return "Get Health State List.".ToJson(); };


            Get["/field/{getProp}/{search?}"] = _ =>
            {
                //Binding request.
                var filter = this.Bind<FsDbHealthStateFilter>();
                //Logger.Debug("filter: " + filter.ToJsonNullIgnore());
                var requestConfig = this.Bind<ApiRequestConfig>();
                //Logger.Debug("requestConfig: " + requestConfig.ToJsonNullIgnore());

                string getProp = _.getProp;
                string search = _.search;

                //Logger.Debug("getProp: " + getProp);

                //http://stackoverflow.com/questions/19540674/linq-group-by-query-using-reflected-property-name

                var sView = _cacheData.GetOrSet(() =>
                {
                    return fsDbRepo.GetFsHealthStateViews(filter);
                },
                            $"GetFsHealthStateViews.{filter.ToJson()}",
                            TimeSpan.FromSeconds(20));
                if (sView == null || !sView.Any())
                {
                    return Response.AsJson(new List<FsHealthStateView>
                    {
                        new FsHealthStateView()
                    },
                        HttpStatusCode.Accepted);
                }
                var spropViews = sView
                    .ApplySort(requestConfig.Sort)
                    .GroupBy(c => c.GetType().GetProperty(getProp).GetValue(c, null))
                    .Select(t => t.Key)
                    .Where(s => search.IsEmpty()
                                || s.ToString()
                                    .Match(search, RegexOptions.IgnoreCase));
                var totalCount = spropViews.Count();

                var resultData = spropViews
                    .Take(requestConfig.PageSize)
                    .ToList();
                ;
                return Response.AsJson(resultData)
                    .WithHeader(
                        "X-Pagination",
                        this.BindTo(new Dictionary<string, string>())
                            .GetPaginationHeader(Request.Url, requestConfig, totalCount));
            };

            Get["/Property"] = _ =>
            {
                var filter = new FsDbHealthStateFilter();
                var stateView = new FsHealthStateView();
                var requestConfig = new ApiRequestConfig();
                return Response.AsJson(new
                {
                    filter,
                    stateView,
                    requestConfig
                });
            };

            Get["/field/{getProp}/{search?}"] = _ =>
            {
                //Binding request.
                var filter = this.Bind<FsDbHealthStateFilter>();
                //Logger.Debug("filter: " + filter.ToJsonNullIgnore());
                var requestConfig = this.Bind<ApiRequestConfig>();
                //Logger.Debug("requestConfig: " + requestConfig.ToJsonNullIgnore());

                string getProp = _.getProp;
                string search = _.search;

                Logger.Debug("getProp: " + getProp);

                //http://stackoverflow.com/questions/19540674/linq-group-by-query-using-reflected-property-name
                try
                {

                    var resultList = _cacheData.GetOrSet(() =>
                    {
                        return fsDbRepo.GetFsHealthStateViews(filter);
                    },
                            $"GetFsHealthStateViews.{filter.ToJson()}",
                            TimeSpan.FromSeconds(20));
                    
                    
                    //c.GetType().GetProperty(getProp).GetValue(c, null)
                    //var totalcount = resultList.Count();

                    if (resultList == null || !resultList.Any())
                    {
                        var data = new List<string>();
                        Response.AsJson(data, HttpStatusCode.Accepted);
                    }
                    resultList = resultList
                        .ApplySort(requestConfig.Sort);
                    var propList =
                        resultList.GroupBy(c => c.GetPropertyValue(getProp))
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