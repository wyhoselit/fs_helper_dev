using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Foreshow.Helper;
using FsDashboard.Model;
using FsDashboard.Model.ViewModel;
using FsHelper.Twm.Repository;
using FsWeb.Repository;
using FsWeb.WebApp.Helpers.Extensions;
using FsWeb.WebApp.Modules.Twm.Helper;
using log4net;
using Nancy;
using Nancy.ModelBinding;

namespace FsWeb.WebApp.Modules.Twm.sdata
{
    public class TwmDcmsModule : NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private static readonly InMemoryCache _cacheData = new InMemoryCache(MethodBase.GetCurrentMethod().Name);
        private readonly TimeSpan _cacheTime = TimeSpan.FromSeconds(30);

        public TwmDcmsModule(IFsDashboardRepository fsDbRepo, IWebAppRepository webAppRepo, ITwmRepository _twmRepo)
            : base("/sdata/twm")
        {
            Get["/CleanCache"] = _ => { return Response.AsJson(_twmRepo.CleanCache()); };
            Get["/CacheStatus"] = _ => { return Response.AsJson(_twmRepo.CacheStatus()); };


            //
            Get["/"] = _ =>
            {
                //monitorName=Computer.Not.Reachable pingmachine&fields=hostalias,inmaintenancecolor,healthState,healthStatecolor,modificationtime,modificationtimedisplay,owner&pagesize=30

                //Bind Request.
                var filter = this.Bind<FsDbHealthStateFilter>();
                //filter.MonitorName = "Computer.Not.Reachable pingmachine :icmpping";

                //Logger.Debug("filter: " + filter.ToJsonNullIgnore());


                var requestConfig = this.Bind<ApiRequestConfig>();
                //Logger.Debug("Request Config: "+ requestConfig.ToJsonNullIgnore());

                var dataItem = new StatusDataItem();
                //Default Value;
                requestConfig.Sort = requestConfig.Sort ?? "healthState,-inMaintenance,-modificationTime";
                requestConfig.Fields = requestConfig.Fields ??
                                       "hostalias,inmaintenancecolor,alertstate,alertstatecolor,modificationtime,modificationtimedisplay,owner,sourceConnector,updateTime,updateTimeDisplay,displayname,externalKey"
                                           .Split(",");
                var analysisView = fsDbRepo
                    .GetTopNHealthStateAnalysisView(filter);
                if (analysisView == null || !analysisView.HealthStateView.Any())
                {
                    dataItem.TimeStamp = DateTime.Now;
                    dataItem.Value = analysisView;

                    Logger.WarnFormat("/sdata/twm/: no data.\nFitler{0}", filter.ToJson());
                    return Response.AsJson(dataItem,
                        HttpStatusCode.Accepted);
                }
                analysisView.AlertSummary.OffLineCount = analysisView.AlertSummary.CriticalCount;
                analysisView.AlertSummary.OnLineCount += analysisView.AlertSummary.WarningCount;
                analysisView.HealthStateSummary.OffLineCount = analysisView.HealthStateSummary.CriticalCount;
                analysisView.HealthStateSummary.OnLineCount += analysisView.HealthStateSummary.WarningCount;

                requestConfig = requestConfig
                    .ApplyColorSchema(webAppRepo)
                    .ApplyColorRange(analysisView.AnalysisValue);

                analysisView.ApiRequestConfig = requestConfig;
                analysisView.AnalysisValue = analysisView.AnalysisValue.ApplyFormat(requestConfig);

                analysisView.HealthStateView = analysisView.HealthStateView
                    .ApplyDcms(_twmRepo)
                    .ApplyReplace(requestConfig)
                    .ApplySort(requestConfig.Sort)
                    .Skip(requestConfig.PageSize*(requestConfig.Page - 1))
                    .Take(requestConfig.PageSize)
                    .ToList()
                    ;
                if (requestConfig.Fields.IsNotNull())
                {
                    analysisView.TopNArray = analysisView
                        .HealthStateView
                        .DataShapedObject(requestConfig.Fields)
                        ;
                }
                else
                {
                    analysisView.TopNArray = analysisView
                        .HealthStateView
                        .DataShapedObject();
                }
                if (requestConfig.Fields.IsNull() || !requestConfig.Fields.Any(s => s.Match("HealthStateView")))
                {
                    //default 
                    analysisView.HealthStateView = new List<FsHealthStateView>();
                }


                dataItem.TimeStamp = analysisView.LastUpdateTime;
                dataItem.Value = analysisView;
                return Negotiate
                    .WithView("index")
                    .WithModel(analysisView.TopNArray)
                    .OrPartial(dataItem)
                    //.WithHeader("Cache-Control", "no-store")
                    .WithHeader("X-Pagination",
                        this.BindTo(new Dictionary<string, string>())
                            .GetPaginationHeader(Request.Url, requestConfig, analysisView.TotalCount)
                    );
            };

            //host.csv
            Get["/host"] = _ =>
            {
                //monitorName=Computer.Not.Reachable pingmachine&fields=hostalias,inmaintenancecolor,healthState,healthStatecolor,modificationtime,modificationtimedisplay,owner&pagesize=30

                //Bind Request.
                var filter = this.Bind<FsDbHealthStateFilter>();
                filter.MonitorName = "Computer.Not.Reachable pingmachine :icmpping";

                //Logger.Debug("filter: " + filter.ToJsonNullIgnore());


                var requestConfig = this.Bind<ApiRequestConfig>();
                //Logger.Debug("Request Config: "+ requestConfig.ToJsonNullIgnore());

                var dataItem = new StatusDataItem();
                //Default Value;
                requestConfig.Sort = requestConfig.Sort ?? "healthState,-inMaintenance,-modificationTime";
                requestConfig.Fields = requestConfig.Fields ??
                                       "hostalias,inmaintenancecolor,alertstate,alertstatecolor,modificationtime,modificationtimedisplay,owner,sourceConnector,updateTime,updateTimeDisplay,displayname,externalKey"
                                           .Split(",");
                var analysisView = fsDbRepo
                    .GetTopNHealthStateAnalysisView(filter);
                if (analysisView == null || !analysisView.HealthStateView.Any())
                {
                    dataItem.TimeStamp = DateTime.Now;
                    dataItem.Value = analysisView;

                    Logger.WarnFormat("/sdata/twm/host: no data.\nFitler{0}", filter.ToJson());
                    return Response.AsJson(dataItem,
                        HttpStatusCode.Accepted);
                }
                analysisView.AlertSummary.OffLineCount = analysisView.AlertSummary.CriticalCount;
                analysisView.AlertSummary.OnLineCount += analysisView.AlertSummary.WarningCount;
                analysisView.HealthStateSummary.OffLineCount = analysisView.HealthStateSummary.CriticalCount;
                analysisView.HealthStateSummary.OnLineCount += analysisView.HealthStateSummary.WarningCount;

                requestConfig = requestConfig
                    .ApplyColorSchema(webAppRepo)
                    .ApplyColorRange(analysisView.AnalysisValue);

                analysisView.ApiRequestConfig = requestConfig;
                analysisView.AnalysisValue = analysisView.AnalysisValue.ApplyFormat(requestConfig);

                analysisView.HealthStateView = analysisView.HealthStateView
                    .ApplyDcms(_twmRepo)
                    .ApplyReplace(requestConfig)
                    .ApplySort(requestConfig.Sort)
                    .Skip(requestConfig.PageSize*(requestConfig.Page - 1))
                    .Take(requestConfig.PageSize)
                    .ToList()
                    ;
                if (requestConfig.Fields.IsNotNull())
                {
                    analysisView.TopNArray = analysisView
                        .HealthStateView
                        .DataShapedObject(requestConfig.Fields)
                        ;
                }
                else
                {
                    analysisView.TopNArray = analysisView
                        .HealthStateView
                        .DataShapedObject();
                }
                if (requestConfig.Fields.IsNull() || !requestConfig.Fields.Any(s => s.Match("HealthStateView")))
                {
                    //default 
                    analysisView.HealthStateView = new List<FsHealthStateView>();
                }


                dataItem.TimeStamp = analysisView.LastUpdateTime;
                dataItem.Value = analysisView;
                return Negotiate
                    .WithView("index")
                    .WithModel(analysisView.TopNArray)
                    .OrPartial(dataItem)
                    //.WithHeader("Cache-Control", "no-store")
                    .WithHeader("X-Pagination",
                        this.BindTo(new Dictionary<string, string>())
                            .GetPaginationHeader(Request.Url, requestConfig, analysisView.TotalCount)
                    );
            };

            //port.csv
            Get["/port"] = _ =>
            {
                //fullName=tcpportcheck.*: porthealth&monitorName=Availability porthealth&fields=hostalias,inmaintenancecolor,healthState,healthStatecolor,modificationtime,modificationtimedisplay,owner,displayname&pagesize=30&replace=:\d*$,.*Check .*:(\d*) Health||Port $1
                //Bind Request.
                var filter = this.Bind<FsDbHealthStateFilter>();
                //Logger.Debug("filter: " + filter.ToJsonNullIgnore());
                filter.FullName = "tcpportcheck.*: porthealth";
                filter.MonitorName = "Availability porthealth";


                var requestConfig = this.Bind<ApiRequestConfig>();
                //Logger.Debug("Request Config: "+ requestConfig.ToJsonNullIgnore());
                requestConfig.Fields = requestConfig.Fields ??
                                       "hostalias,inmaintenancecolor,alertstate,alertstatecolor,modificationtime,modificationtimedisplay,owner,sourceConnector,updateTime,updateTimeDisplay,displayname,externalKey"
                                           .Split(",");
                var replaceList = requestConfig.Replace?.ToList() ?? new List<string>();
                replaceList.AddRange(@":\d*$,.*Check .*:(\d*) Health!!Port $1".Split(","));
                requestConfig.Replace = replaceList.ToArray();


                var dataItem = new StatusDataItem();

                //Default Value;
                requestConfig.Sort = requestConfig.Sort ?? "healthState,-inMaintenance,-modificationTime";
                var analysisView = fsDbRepo
                    .GetTopNHealthStateAnalysisView(filter);

                if (analysisView == null || !analysisView.HealthStateView.Any())
                {
                    dataItem.TimeStamp = DateTime.Now;
                    dataItem.Value = analysisView;

                    Logger.WarnFormat("/sdata/twm/port: no data.\nFitler{0}", filter.ToJson());
                    return Response.AsJson(dataItem,
                        HttpStatusCode.Accepted);
                }
                analysisView.AlertSummary.OffLineCount = analysisView.AlertSummary.CriticalCount;
                analysisView.AlertSummary.OnLineCount += analysisView.AlertSummary.WarningCount;
                analysisView.HealthStateSummary.OffLineCount = analysisView.HealthStateSummary.CriticalCount;
                analysisView.HealthStateSummary.OnLineCount += analysisView.HealthStateSummary.WarningCount;

                requestConfig = requestConfig
                    .ApplyColorSchema(webAppRepo)
                    .ApplyColorRange(analysisView.AnalysisValue);

                analysisView.ApiRequestConfig = requestConfig;
                analysisView.AnalysisValue = analysisView.AnalysisValue.ApplyFormat(requestConfig);

                analysisView.HealthStateView = analysisView.HealthStateView
                    .ApplyDcms(_twmRepo)
                    .ApplyReplace(requestConfig)
                    .ApplySort(requestConfig.Sort)
                    .Skip(requestConfig.PageSize*(requestConfig.Page - 1))
                    .Take(requestConfig.PageSize)
                    .ToList()
                    ;
                if (requestConfig.Fields.IsNotNull())
                {
                    analysisView.TopNArray = analysisView
                        .HealthStateView
                        .DataShapedObject(requestConfig.Fields)
                        ;
                }
                else
                {
                    analysisView.TopNArray = analysisView
                        .HealthStateView
                        .DataShapedObject();
                }
                if (requestConfig.Fields.IsNull() || !requestConfig.Fields.Any(s => s.Match("HealthStateView")))
                {
                    //default 
                    analysisView.HealthStateView = new List<FsHealthStateView>();
                }


                dataItem.TimeStamp = analysisView.LastUpdateTime;
                dataItem.Value = analysisView;
                //dataItem.ItemType = analysisView.GetType();
                return Negotiate
                    .WithView("index")
                    .WithModel(analysisView.TopNArray)
                    .OrPartial(dataItem)
                    //.WithHeader("Cache-Control", "no-store")
                    .WithHeader("X-Pagination",
                        this.BindTo(new Dictionary<string, string>())
                            .GetPaginationHeader(Request.Url, requestConfig, analysisView.TotalCount)
                    );
            };


            //database.csv
            //service.csv
            //urlcheck.csv
            //process.csv
            Get["/process"] = _ =>
            {
                //fullName=ProcessMonitoring processdown&monitorName=Availability processdown&fields=hostalias,inmaintenancecolor,healthState,healthStatecolor,modificationtime,modificationtimedisplay,owner,displayname&replace=.*Process:.&pagesize=30
                //Bind Request.
                var filter = this.Bind<FsDbHealthStateFilter>();
                //Logger.Debug("filter: " + filter.ToJsonNullIgnore());
                filter.FullName = "ProcessMonitoring processdown";
                filter.MonitorName = "Availability processdown";

                var requestConfig = this.Bind<ApiRequestConfig>();
                //Logger.Debug("Request Config: "+ requestConfig.ToJsonNullIgnore());
                requestConfig.Fields = requestConfig.Fields ??
                                       "hostalias,inmaintenancecolor,alertstate,alertstatecolor,modificationtime,modificationtimedisplay,owner,sourceConnector,updateTime,updateTimeDisplay,displayname,externalKey"
                                           .Split(",");
                var replaceList = requestConfig.Replace?.ToList() ?? new List<string>();
                replaceList.AddRange(".*Process:.".Split(","));
                requestConfig.Replace = replaceList.ToArray();

                var dataItem = new StatusDataItem();

                //Default Value;

                requestConfig.Sort = requestConfig.Sort ?? "healthState,-inMaintenance,-modificationTime";

                var analysisView = fsDbRepo
                    .GetTopNHealthStateAnalysisView(filter);

                if (analysisView == null || !analysisView.HealthStateView.Any())
                {
                    dataItem.TimeStamp = DateTime.Now;
                    dataItem.Value = analysisView;

                    Logger.WarnFormat("/sdata/twm/process: no data.\nFitler{0}", filter.ToJson());
                    return Response.AsJson(dataItem,
                        HttpStatusCode.Accepted);
                }
                analysisView.AlertSummary.OffLineCount = analysisView.AlertSummary.CriticalCount;
                analysisView.AlertSummary.OnLineCount += analysisView.AlertSummary.WarningCount;
                analysisView.HealthStateSummary.OffLineCount = analysisView.HealthStateSummary.CriticalCount;
                analysisView.HealthStateSummary.OnLineCount += analysisView.HealthStateSummary.WarningCount;


                requestConfig = requestConfig
                    .ApplyColorSchema(webAppRepo)
                    .ApplyColorRange(analysisView.AnalysisValue);

                analysisView.ApiRequestConfig = requestConfig;
                analysisView.AnalysisValue = analysisView.AnalysisValue.ApplyFormat(requestConfig);

                analysisView.HealthStateView = analysisView.HealthStateView
                    .ApplyDcms(_twmRepo)
                    .ApplyReplace(requestConfig)
                    .ApplySort(requestConfig.Sort)
                    .Skip(requestConfig.PageSize*(requestConfig.Page - 1))
                    .Take(requestConfig.PageSize)
                    .ToList()
                    ;
                if (requestConfig.Fields.IsNotNull())
                {
                    analysisView.TopNArray = analysisView
                        .HealthStateView
                        .DataShapedObject(requestConfig.Fields)
                        ;
                }
                else
                {
                    analysisView.TopNArray = analysisView
                        .HealthStateView
                        .DataShapedObject();
                }
                if (requestConfig.Fields.IsNull() || !requestConfig.Fields.Any(s => s.Match("HealthStateView")))
                {
                    //default 
                    analysisView.HealthStateView = new List<FsHealthStateView>();
                }


                dataItem.TimeStamp = analysisView.LastUpdateTime;
                dataItem.Value = analysisView;
                //dataItem.ItemType = analysisView.GetType();
                return Negotiate
                    .WithView("index")
                    .WithModel(analysisView.TopNArray)
                    .OrPartial(dataItem)
                    //.WithHeader("Cache-Control", "no-store")
                    .WithHeader("X-Pagination",
                        this.BindTo(new Dictionary<string, string>())
                            .GetPaginationHeader(Request.Url, requestConfig, analysisView.TotalCount)
                    );
            };

            //database.csv
            //service.csv
            //urlcheck.csv
            Get["/urlcheck"] = _ =>
            {
                //fullName=urlcheck&fields=displayname,inmaintenancecolor,healthState,healthStatecolor,modificationtime,modificationtimedisplay,owner&replace=.*;urlcheck:.&pagesize=30
                //Bind Request.
                var filter = this.Bind<FsDbHealthStateFilter>();
                //Logger.Debug("filter: " + filter.ToJsonNullIgnore());
                filter.FullName = "urlcheck";


                var requestConfig = this.Bind<ApiRequestConfig>();
                //Logger.Debug("Request Config: "+ requestConfig.ToJsonNullIgnore());
                requestConfig.Fields = requestConfig.Fields ??
                                       "displayName,inmaintenancecolor,alertstate,alertstatecolor,modificationtime,modificationtimedisplay,owner,sourceConnector,updateTime,updateTimeDisplay,hostalias,externalKey"
                                           .Split(",");

                var replaceList = requestConfig.Replace?.ToList() ?? new List<string>();
                replaceList.AddRange(".*;urlcheck:.".Split(","));
                requestConfig.Replace = replaceList.ToArray();

                var dataItem = new StatusDataItem();

                //Default Value;
                requestConfig.Sort = requestConfig.Sort ?? "healthState,-inMaintenance,-modificationTime";

                var analysisView = fsDbRepo
                    .GetTopNHealthStateAnalysisView(filter);

                if (analysisView == null || !analysisView.HealthStateView.Any())
                {
                    dataItem.TimeStamp = DateTime.Now;
                    dataItem.Value = analysisView;

                    Logger.WarnFormat("/sdata/twm/urlcheck: no data.\nFitler{0}", filter.ToJson());
                    return Response.AsJson(dataItem,
                        HttpStatusCode.Accepted);
                }
                analysisView.AlertSummary.OffLineCount = analysisView.AlertSummary.CriticalCount;
                analysisView.AlertSummary.OnLineCount += analysisView.AlertSummary.WarningCount;
                analysisView.HealthStateSummary.OffLineCount = analysisView.HealthStateSummary.CriticalCount;
                analysisView.HealthStateSummary.OnLineCount += analysisView.HealthStateSummary.WarningCount;

                requestConfig = requestConfig
                    .ApplyColorSchema(webAppRepo)
                    .ApplyColorRange(analysisView.AnalysisValue);
                analysisView.ApiRequestConfig = requestConfig;
                analysisView.AnalysisValue = analysisView.AnalysisValue.ApplyFormat(requestConfig);


                analysisView.HealthStateView = analysisView.HealthStateView
                    .ApplyDcms(_twmRepo)
                    .ApplyReplace(requestConfig)
                    .ApplySort(requestConfig.Sort)
                    .Skip(requestConfig.PageSize*(requestConfig.Page - 1))
                    .Take(requestConfig.PageSize)
                    .ToList()
                    ;
                if (requestConfig.Fields.IsNotNull())
                {
                    analysisView.TopNArray = analysisView
                        .HealthStateView
                        .DataShapedObject(requestConfig.Fields)
                        ;
                }
                else
                {
                    analysisView.TopNArray = analysisView
                        .HealthStateView
                        .DataShapedObject();
                }
                if (requestConfig.Fields.IsNull() || !requestConfig.Fields.Any(s => s.Match("HealthStateView")))
                {
                    //default 
                    analysisView.HealthStateView = new List<FsHealthStateView>();
                }


                dataItem.TimeStamp = analysisView.LastUpdateTime;
                dataItem.Value = analysisView;
                //dataItem.ItemType = analysisView.GetType();
                return Negotiate
                    .WithView("index")
                    .WithModel(analysisView.TopNArray)
                    .OrPartial(dataItem)
                    //.WithHeader("Cache-Control", "no-store")
                    .WithHeader("X-Pagination",
                        this.BindTo(new Dictionary<string, string>())
                            .GetPaginationHeader(Request.Url, requestConfig, analysisView.TotalCount)
                    );
            };

            //service.csv
            Get["/service"] = _ =>
            {
                //fullName=ServiceState*&monitorName=Availability&pagesize=30&replace=ServiceStateProbePage.*;&fields=hostalias,inmaintenancecolor,healthState,healthStatecolor,modificationtime,modificationtimedisplay,owner,fullname
                //Bind Request.
                var filter = this.Bind<FsDbHealthStateFilter>();
                //Logger.Debug("filter: " + filter.ToJsonNullIgnore());
                filter.FullName = "ServiceState";
                filter.MonitorName = "Availability";

                var requestConfig = this.Bind<ApiRequestConfig>();
                //Logger.Debug("Request Config: "+ requestConfig.ToJsonNullIgnore());
                requestConfig.Fields = requestConfig.Fields ??
                                       "hostalias,inmaintenancecolor,alertstate,alertstatecolor,modificationtime,modificationtimedisplay,owner,sourceConnector,updateTime,updateTimeDisplay,fullname,externalKey"
                                           .Split(",");

                var replaceList = requestConfig.Replace?.ToList() ?? new List<string>();
                replaceList.AddRange("ServiceStateProbePage.*;".Split(","));
                requestConfig.Replace = replaceList.ToArray();

                var dataItem = new StatusDataItem();

                //Default Value;
                requestConfig.Sort = requestConfig.Sort ?? "healthState,-inMaintenance,-modificationTime";

                var analysisView = fsDbRepo
                    .GetTopNHealthStateAnalysisView(filter);

                if (analysisView == null || !analysisView.HealthStateView.Any())
                {
                    dataItem.TimeStamp = DateTime.Now;
                    dataItem.Value = analysisView;

                    Logger.WarnFormat("/sdata/twm/service: no data.\nFitler{0}", filter.ToJson());
                    return Response.AsJson(dataItem,
                        HttpStatusCode.Accepted);
                }
                analysisView.AlertSummary.OffLineCount = analysisView.AlertSummary.CriticalCount;
                analysisView.AlertSummary.OnLineCount += analysisView.AlertSummary.WarningCount;
                analysisView.HealthStateSummary.OffLineCount = analysisView.HealthStateSummary.CriticalCount;
                analysisView.HealthStateSummary.OnLineCount += analysisView.HealthStateSummary.WarningCount;

                requestConfig = requestConfig
                    .ApplyColorSchema(webAppRepo)
                    .ApplyColorRange(analysisView.AnalysisValue);


                analysisView.ApiRequestConfig = requestConfig;
                analysisView.AnalysisValue = analysisView.AnalysisValue.ApplyFormat(requestConfig);

                analysisView.HealthStateView = analysisView.HealthStateView
                    .ApplyDcms(_twmRepo)
                    .ApplyReplace(requestConfig)
                    .ApplySort(requestConfig.Sort)
                    .Skip(requestConfig.PageSize*(requestConfig.Page - 1))
                    .Take(requestConfig.PageSize)
                    .ToList()
                    ;
                if (requestConfig.Fields.IsNotNull())
                {
                    analysisView.TopNArray = analysisView
                        .HealthStateView
                        .DataShapedObject(requestConfig.Fields)
                        ;
                }
                else
                {
                    analysisView.TopNArray = analysisView
                        .HealthStateView
                        .DataShapedObject();
                }
                if (requestConfig.Fields.IsNull() || !requestConfig.Fields.Any(s => s.Match("HealthStateView")))
                {
                    //default 
                    analysisView.HealthStateView = new List<FsHealthStateView>();
                }


                dataItem.TimeStamp = analysisView.LastUpdateTime;
                dataItem.Value = analysisView;
                //dataItem.ItemType = analysisView.GetType();
                return Negotiate
                    .WithView("index")
                    .WithModel(analysisView.TopNArray)
                    .OrPartial(dataItem)
                    //.WithHeader("Cache-Control", "no-store")
                    .WithHeader("X-Pagination",
                        this.BindTo(new Dictionary<string, string>())
                            .GetPaginationHeader(Request.Url, requestConfig, analysisView.TotalCount)
                    );
            };

            //database.csv
            Get["/database"] = _ =>
            {
                //fullName=Microsoft.SQL.*Database:.*&monitorName=Availability&fields=hostalias,inmaintenancecolor,healthState,healthStatecolor,modificationtime,modificationtimedisplay,owner,displayname&pagesize=30
                //Bind Request.
                var filter = this.Bind<FsDbHealthStateFilter>();
                //Logger.Debug("filter: " + filter.ToJsonNullIgnore());
                filter.FullName = "Microsoft.SQL.*Database:.*";
                filter.MonitorName = "Availability";

                var requestConfig = this.Bind<ApiRequestConfig>();
                //Logger.Debug("Request Config: "+ requestConfig.ToJsonNullIgnore());
                requestConfig.Fields = requestConfig.Fields ??
                                       "hostalias,inmaintenancecolor,alertstate,alertstatecolor,modificationtime,modificationtimedisplay,owner,sourceConnector,updateTime,updateTimeDisplay,displayname,externalKey"
                                           .Split(",");

                var dataItem = new StatusDataItem();

                //Default Value;
                requestConfig.Sort = requestConfig.Sort ?? "healthState,-inMaintenance,-modificationTime";

                var analysisView = fsDbRepo
                    .GetTopNHealthStateAnalysisView(filter);


                if (analysisView == null || !analysisView.HealthStateView.Any())
                {
                    dataItem.TimeStamp = DateTime.Now;
                    dataItem.Value = analysisView;

                    Logger.WarnFormat("/sdata/twm/database: no data.\nFitler{0}", filter.ToJson());
                    return Response.AsJson(dataItem,
                        HttpStatusCode.Accepted);
                }

                analysisView.AlertSummary.OffLineCount = analysisView.AlertSummary.CriticalCount;
                analysisView.AlertSummary.OnLineCount += analysisView.AlertSummary.WarningCount;
                analysisView.HealthStateSummary.OffLineCount = analysisView.HealthStateSummary.CriticalCount;
                analysisView.HealthStateSummary.OnLineCount += analysisView.HealthStateSummary.WarningCount;

                requestConfig = requestConfig
                    .ApplyColorSchema(webAppRepo)
                    .ApplyColorRange(analysisView.AnalysisValue);

                analysisView.ApiRequestConfig = requestConfig;
                analysisView.AnalysisValue = analysisView.AnalysisValue.ApplyFormat(requestConfig);

                analysisView.HealthStateView = analysisView.HealthStateView
                    .ApplyDcms(_twmRepo)
                    .ApplyReplace(requestConfig)
                    .ApplySort(requestConfig.Sort)
                    .Skip(requestConfig.PageSize*(requestConfig.Page - 1))
                    .Take(requestConfig.PageSize)
                    .ToList()
                    ;
                if (requestConfig.Fields.IsNotNull())
                {
                    analysisView.TopNArray = analysisView
                        .HealthStateView
                        .DataShapedObject(requestConfig.Fields)
                        ;
                }
                else
                {
                    analysisView.TopNArray = analysisView
                        .HealthStateView
                        .DataShapedObject();
                }
                if (requestConfig.Fields.IsNull() || !requestConfig.Fields.Any(s => s.Match("HealthStateView")))
                {
                    //default 
                    analysisView.HealthStateView = new List<FsHealthStateView>();
                }
                //return analysisView;


                dataItem.TimeStamp = analysisView.LastUpdateTime;
                dataItem.Value = analysisView;
                //dataItem.ItemType = analysisView.GetType();
                return Negotiate
                    .WithView("index")
                    .WithModel(analysisView.TopNArray)
                    .OrPartial(dataItem)
                    //.WithHeader("Cache-Control", "no-store")
                    .WithHeader("X-Pagination",
                        this.BindTo(new Dictionary<string, string>())
                            .GetPaginationHeader(Request.Url, requestConfig, analysisView.TotalCount)
                    );
            };
        }
    }
}