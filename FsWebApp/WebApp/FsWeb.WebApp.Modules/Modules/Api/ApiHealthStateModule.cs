using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using Foreshow.Helper;
using FsDashboard.Model;
using FsDashboard.Model.ViewModel;
using FsWeb.Models;
using FsWeb.Repository;
using FsWeb.WebApp.Modules.Extensions;
using FsWeb.WebApp.Modules.Helper;
using log4net;
using Nancy;
using Nancy.ModelBinding;

namespace FsWeb.WebApp.Modules.Api
{
    public class ApiHealthStateModule : NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public ApiHealthStateModule(IFsDashboardRepository fsDbRepo, IWebAppRepository webAppRepo)
            : base("/api/healthstate")
        {
//    {
//    "group": "Windows Server 2008 Full Computer Group;Windows Server 2008 Computer Group;Windows Server Computer Group;Windows Server Instances Group;代理程式管理的電腦群組;所有 Windows 電腦;G_DBA_AS -fpg;ERP_FSDashboard;G_DBA -fpg",
//    "host": "mlas30.tw.fpg.com",
//    "owner": "",
//    "location": "",
//    "isHidden": false,
//    "hostAlias": "mlas30",
//    "hostPath": "mlas30.tw.fpg.com",
//    "displayName": "MicrosoftR Windows ServerR 2008 Enterprise ",
//    "fullName": "Microsoft.Windows.OperatingSystem:mlas30.tw.fpg.com",
//    "monitorName": "Core Windows Services Rollup",
//    "description": "Microsoft.Windows.Server.2008.OperatingSystem.CoreServicesRollup;Core Windows Services Rollup",
//    "modificationTime": "2016-01-18T17:52:09.513+08:00",
//    "modificationTimeDisplay": "79 D+",
//    "ageInSecond": 6900854.9711865,
//    "inMaintenance": false,
//    "inMaintenanceColor": "",
//    "isAvailableColor": "",
//    "isAvailable": false,
//    "alertState": 20.0,
//    "alertStateDesc": "Critical",
//    "alertStateColor": "#C71585",
//    "value": 20.0,
//    "sourceConnector": "ScomRepo.10.2.5.15.OperationsManager_TPMTW.dashboard"
//}
            var dbConfig = webAppRepo.GetFsDashboardConfigCache();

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