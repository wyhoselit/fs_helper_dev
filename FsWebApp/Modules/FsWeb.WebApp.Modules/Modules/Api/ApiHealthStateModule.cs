using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using Foreshow.Helper;
using FsDashboard.Model;
using FsDashboard.Model.ViewModel;
using FsWeb.Repository;
using FsWeb.Repository.Helpers;
using log4net;
using Nancy;
using Nancy.ModelBinding;
using FsWeb.WebApp.Helpers.Extensions;

namespace FsWeb.WebApp.Modules.Api
{
    public class ApiHealthStateModule : NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private static bool _menuAdded;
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

                requestConfig.Sort = requestConfig.Sort ?? "alertState,-modificationTime";

                var sViews = fsDbRepo.GetFsHealthStateViews(filter)
                    .ApplyReplace(requestConfig)
                    .AsQueryable()
                    .ApplySort(requestConfig.Sort);
                if (!sViews.Any())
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

                var sViews = fsDbRepo
                    .GetFsDbHealthStateList(filter)
                    .AsQueryable()
                    .ApplySort(requestConfig.Sort)
                    .GroupBy(c => c.GetType().GetProperty(getProp).GetValue(c, null))
                    .Select(t => t.Key)
                    .Where(s => search.IsEmpty()
                                || s.ToString()
                                    .Match(search, RegexOptions.IgnoreCase));
                if (!sViews.Any())
                {
                    return Response.AsJson(new List<FsHealthStateView>
                    {
                        new FsHealthStateView()
                    },
                        HttpStatusCode.Accepted);
                }
                var totalCount = sViews.Count();

                var resultData = sViews
                    .Take(requestConfig.PageSize)
                    .ToList();
                ;
                return Response.AsJson(resultData)
                    .WithHeader(
                        "X-Pagination",
                        this.BindTo(new Dictionary<string, string>())
                            .GetPaginationHeader(Request.Url, requestConfig, totalCount));
            };
        }
    }
}