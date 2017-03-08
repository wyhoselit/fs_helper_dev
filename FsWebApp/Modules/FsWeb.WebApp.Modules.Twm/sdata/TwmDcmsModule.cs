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

            //host.csv
            Get["/host"] = _ =>
            {
                //monitorName=Computer.Not.Reachable pingmachine&fields=hostalias,inmaintenancecolor,healthState,healthStatecolor,modificationtime,modificationtimedisplay,owner&pagesize=30

                //Bind Request.
                var filter = this.Bind<FsDbHealthStateFilter>();
                filter.MonitorName = "Computer.Not.Reachable pingmachine";

                //Logger.Debug("filter: " + filter.ToJsonNullIgnore());


                var requestConfig = this.Bind<ApiRequestConfig>();
                //Logger.Debug("Request Config: "+ requestConfig.ToJsonNullIgnore());

                var dataItem = new StatusDataItem();
                //Default Value;
                requestConfig.Sort = requestConfig.Sort ?? "healthState,-inMaintenance,-modificationTime";
                requestConfig.Fields = requestConfig.Fields ??
                                       "hostalias,inmaintenancecolor,healthState,healthStatecolor,modificationtime,modificationtimedisplay,owner,sourceConnector,externalKey"
                                           .Split(",");
                var returnData = _cacheData.GetOrSet(
                    () =>
                    {
                        var analysisView = fsDbRepo
                            .GetTopNHealthStateAnalysisView(filter)
                            ;

                        analysisView.AlertSummary.OffLineCount = analysisView.AlertSummary.CriticalCount;
                        analysisView.AlertSummary.OnLineCount += analysisView.AlertSummary.WarningCount;
                        analysisView.HealthStateSummary.OffLineCount = analysisView.HealthStateSummary.CriticalCount;
                        analysisView.HealthStateSummary.OnLineCount += analysisView.HealthStateSummary.WarningCount;

                        requestConfig = requestConfig
                            .ApplyColorSchema(webAppRepo)
                            .ApplyColorRange(analysisView.AnalysisValue);

                        analysisView.ApiRequestConfig = requestConfig;
                        analysisView.AnalysisValue = analysisView.AnalysisValue.ApplyFormat(requestConfig);

                        if (!analysisView.HealthStateView.Any())
                        {
                            return analysisView;
                        }
                        analysisView.HealthStateView = analysisView.HealthStateView
                            .ApplyDcms(_twmRepo)
                            .ApplyReplace(requestConfig)
                            .AsQueryable()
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
                        return analysisView;
                    }
                    , "twm.host:" + filter.ToJson() + requestConfig.ToJson()
                    , _cacheTime
                    );

                if (!returnData.HealthStateView.Any())
                {
                    dataItem.TimeStamp = DateTime.Now;
                    dataItem.Value = returnData;

                    return Response.AsJson(dataItem,
                        HttpStatusCode.Accepted);
                }

                dataItem.TimeStamp = returnData.LastUpdateTime;
                dataItem.Value = returnData;
                return Negotiate
                    .WithView("index")
                    .WithModel(returnData.TopNArray)
                    .OrPartial(dataItem)
                    //.WithHeader("Cache-Control", "no-store")
                    .WithHeader("X-Pagination",
                        this.BindTo(new Dictionary<string, string>())
                            .GetPaginationHeader(Request.Url, requestConfig, returnData.TotalCount)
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
                                       "hostalias,inmaintenancecolor,healthState,healthStatecolor,modificationtime,modificationtimedisplay,owner,displayname,sourceConnector,externalKey"
                                           .Split(",");
                var replaceList = requestConfig.Replace?.ToList() ?? new List<string>();
                replaceList.AddRange(@":\d*$,.*Check .*:(\d*) Health!!Port $1".Split(","));
                requestConfig.Replace = replaceList.ToArray();


                var dataItem = new StatusDataItem();

                //Default Value;
                requestConfig.Sort = requestConfig.Sort ?? "healthState,-inMaintenance,-modificationTime";
                var resultData = _cacheData.GetOrSet(
                    () =>
                    {
                        var analysisView = fsDbRepo
                            .GetTopNHealthStateAnalysisView(filter)
                            ;
                        analysisView.AlertSummary.OffLineCount = analysisView.AlertSummary.CriticalCount;
                        analysisView.AlertSummary.OnLineCount += analysisView.AlertSummary.WarningCount;
                        analysisView.HealthStateSummary.OffLineCount = analysisView.HealthStateSummary.CriticalCount;
                        analysisView.HealthStateSummary.OnLineCount += analysisView.HealthStateSummary.WarningCount;

                        requestConfig = requestConfig
                            .ApplyColorSchema(webAppRepo)
                            .ApplyColorRange(analysisView.AnalysisValue);

                        analysisView.ApiRequestConfig = requestConfig;
                        analysisView.AnalysisValue = analysisView.AnalysisValue.ApplyFormat(requestConfig);
                        if (!analysisView.HealthStateView.Any())
                        {
                            return analysisView;
                        }


                        analysisView.HealthStateView = analysisView.HealthStateView
                            .ApplyDcms(_twmRepo)
                            .ApplyReplace(requestConfig)
                            .AsQueryable()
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
                        return analysisView;
                    }
                    , "twm.port" + filter.ToJson() + requestConfig.ToJson()
                    , _cacheTime
                    );

                if (!resultData.HealthStateView.Any())
                {
                    dataItem.TimeStamp = DateTime.Now;
                    dataItem.Value = resultData;

                    Logger.WarnFormat("/sdata/twm/port: no data.\nFitler{0}", filter.ToJson());
                    return Response.AsJson(dataItem,
                        HttpStatusCode.Accepted);
                }

                dataItem.TimeStamp = resultData.LastUpdateTime;
                dataItem.Value = resultData;
                //dataItem.ItemType = analysisView.GetType();
                return Negotiate
                    .WithView("index")
                    .WithModel(resultData.TopNArray)
                    .OrPartial(dataItem)
                    //.WithHeader("Cache-Control", "no-store")
                    .WithHeader("X-Pagination",
                        this.BindTo(new Dictionary<string, string>())
                            .GetPaginationHeader(Request.Url, requestConfig, resultData.TotalCount)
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
                                       "hostalias,inmaintenancecolor,healthState,healthStatecolor,modificationtime,modificationtimedisplay,owner,displayname,sourceConnector,externalKey"
                                           .Split(",");
                var replaceList = requestConfig.Replace?.ToList() ?? new List<string>();
                replaceList.AddRange(".*Process:.".Split(","));
                requestConfig.Replace = replaceList.ToArray();

                var dataItem = new StatusDataItem();

                //Default Value;

                requestConfig.Sort = requestConfig.Sort ?? "healthState,-inMaintenance,-modificationTime";

                var resultData = _cacheData.GetOrSet(() =>
                {
                    var analysisView = fsDbRepo
                        .GetTopNHealthStateAnalysisView(filter)
                        ;
                    analysisView.AlertSummary.OffLineCount = analysisView.AlertSummary.CriticalCount;
                    analysisView.AlertSummary.OnLineCount += analysisView.AlertSummary.WarningCount;
                    analysisView.HealthStateSummary.OffLineCount = analysisView.HealthStateSummary.CriticalCount;
                    analysisView.HealthStateSummary.OnLineCount += analysisView.HealthStateSummary.WarningCount;


                    requestConfig = requestConfig
                        .ApplyColorSchema(webAppRepo)
                        .ApplyColorRange(analysisView.AnalysisValue);

                    analysisView.ApiRequestConfig = requestConfig;
                    analysisView.AnalysisValue = analysisView.AnalysisValue.ApplyFormat(requestConfig);
                    if (!analysisView.HealthStateView.Any())
                    {
                        return analysisView;
                    }


                    analysisView.HealthStateView = analysisView.HealthStateView
                        .ApplyDcms(_twmRepo)
                        .ApplyReplace(requestConfig)
                        .AsQueryable()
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
                    return analysisView;
                }
                    , "twm.process." + filter.ToJson() + requestConfig.ToJson()
                    , _cacheTime
                    );

                if (!resultData.HealthStateView.Any())
                {
                    dataItem.TimeStamp = DateTime.Now;
                    dataItem.Value = resultData;

                    Logger.WarnFormat("/sdata/twm/process: no data.\nFitler{0}", filter.ToJson());
                    return Response.AsJson(dataItem,
                        HttpStatusCode.Accepted);
                }

                dataItem.TimeStamp = resultData.LastUpdateTime;
                dataItem.Value = resultData;
                //dataItem.ItemType = analysisView.GetType();
                return Negotiate
                    .WithView("index")
                    .WithModel(resultData.TopNArray)
                    .OrPartial(dataItem)
                    //.WithHeader("Cache-Control", "no-store")
                    .WithHeader("X-Pagination",
                        this.BindTo(new Dictionary<string, string>())
                            .GetPaginationHeader(Request.Url, requestConfig, resultData.TotalCount)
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
                                       "displayname,inmaintenancecolor,healthState,healthStatecolor,modificationtime,modificationtimedisplay,owner,sourceConnector,externalKey"
                                           .Split(",");

                var replaceList = requestConfig.Replace?.ToList() ?? new List<string>();
                replaceList.AddRange(".*;urlcheck:.".Split(","));
                requestConfig.Replace = replaceList.ToArray();

                var dataItem = new StatusDataItem();

                //Default Value;
                requestConfig.Sort = requestConfig.Sort ?? "healthState,-inMaintenance,-modificationTime";

                var resultData = _cacheData.GetOrSet(() =>
                {
                    var analysisView = fsDbRepo
                        .GetTopNHealthStateAnalysisView(filter)
                        ;
                    analysisView.AlertSummary.OffLineCount = analysisView.AlertSummary.CriticalCount;
                    analysisView.AlertSummary.OnLineCount += analysisView.AlertSummary.WarningCount;
                    analysisView.HealthStateSummary.OffLineCount = analysisView.HealthStateSummary.CriticalCount;
                    analysisView.HealthStateSummary.OnLineCount += analysisView.HealthStateSummary.WarningCount;

                    requestConfig = requestConfig
                        .ApplyColorSchema(webAppRepo)
                        .ApplyColorRange(analysisView.AnalysisValue);
                    analysisView.ApiRequestConfig = requestConfig;
                    analysisView.AnalysisValue = analysisView.AnalysisValue.ApplyFormat(requestConfig);
                    if (!analysisView.HealthStateView.Any())
                    {
                        return analysisView;
                    }


                    analysisView.HealthStateView = analysisView.HealthStateView
                        .ApplyDcms(_twmRepo)
                        .ApplyReplace(requestConfig)
                        .AsQueryable()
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
                    return analysisView;
                },
                    "twm.urlcheck" + filter.ToJson() + requestConfig.ToJson(),
                    _cacheTime
                    );


                if (!resultData.HealthStateView.Any())
                {
                    dataItem.TimeStamp = DateTime.Now;
                    dataItem.Value = resultData;

                    Logger.WarnFormat("/sdata/twm/urlcheck: no data.\nFitler{0}", filter.ToJson());
                    return Response.AsJson(dataItem,
                        HttpStatusCode.Accepted);
                }

                dataItem.TimeStamp = resultData.LastUpdateTime;
                dataItem.Value = resultData;
                //dataItem.ItemType = analysisView.GetType();
                return Negotiate
                    .WithView("index")
                    .WithModel(resultData.TopNArray)
                    .OrPartial(dataItem)
                    //.WithHeader("Cache-Control", "no-store")
                    .WithHeader("X-Pagination",
                        this.BindTo(new Dictionary<string, string>())
                            .GetPaginationHeader(Request.Url, requestConfig, resultData.TotalCount)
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
                                       "hostalias,inmaintenancecolor,healthState,healthStatecolor,modificationtime,modificationtimedisplay,owner,fullname,sourceConnector,externalKey"
                                           .Split(",");

                var replaceList = requestConfig.Replace?.ToList() ?? new List<string>();
                replaceList.AddRange("ServiceStateProbePage.*;".Split(","));
                requestConfig.Replace = replaceList.ToArray();

                var dataItem = new StatusDataItem();

                //Default Value;
                requestConfig.Sort = requestConfig.Sort ?? "healthState,-inMaintenance,-modificationTime";

                var resultData = _cacheData.GetOrSet(
                    () =>
                    {
                        var analysisView = fsDbRepo
                            .GetTopNHealthStateAnalysisView(filter)
                            ;
                        analysisView.AlertSummary.OffLineCount = analysisView.AlertSummary.CriticalCount;
                        analysisView.AlertSummary.OnLineCount += analysisView.AlertSummary.WarningCount;
                        analysisView.HealthStateSummary.OffLineCount = analysisView.HealthStateSummary.CriticalCount;
                        analysisView.HealthStateSummary.OnLineCount += analysisView.HealthStateSummary.WarningCount;

                        requestConfig = requestConfig
                            .ApplyColorSchema(webAppRepo)
                            .ApplyColorRange(analysisView.AnalysisValue);


                        analysisView.ApiRequestConfig = requestConfig;
                        analysisView.AnalysisValue = analysisView.AnalysisValue.ApplyFormat(requestConfig);

                        if (!analysisView.HealthStateView.Any())
                        {
                            return analysisView;
                        }

                        analysisView.HealthStateView = analysisView.HealthStateView
                            .ApplyDcms(_twmRepo)
                            .ApplyReplace(requestConfig)
                            .AsQueryable()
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
                        return analysisView;
                    },
                    "twm.service" + filter.ToJson() + requestConfig.ToJson()
                    , _cacheTime
                    );


                if (!resultData.HealthStateView.Any())
                {
                    dataItem.TimeStamp = DateTime.Now;
                    dataItem.Value = resultData;

                    Logger.WarnFormat("/sdata/twm/service: no data.\nFitler{0}", filter.ToJson());
                    return Response.AsJson(dataItem,
                        HttpStatusCode.Accepted);
                }


                dataItem.TimeStamp = resultData.LastUpdateTime;
                dataItem.Value = resultData;
                //dataItem.ItemType = analysisView.GetType();
                return Negotiate
                    .WithView("index")
                    .WithModel(resultData.TopNArray)
                    .OrPartial(dataItem)
                    //.WithHeader("Cache-Control", "no-store")
                    .WithHeader("X-Pagination",
                        this.BindTo(new Dictionary<string, string>())
                            .GetPaginationHeader(Request.Url, requestConfig, resultData.TotalCount)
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
                                       "hostalias,inmaintenancecolor,healthState,healthStatecolor,modificationtime,modificationtimedisplay,owner,displayname,sourceConnector,externalKey"
                                           .Split(",");

                var dataItem = new StatusDataItem();

                //Default Value;
                requestConfig.Sort = requestConfig.Sort ?? "healthState,-inMaintenance,-modificationTime";

                var resultData = _cacheData.GetOrSet(
                    () =>
                    {
                        var analysisView = fsDbRepo
                            .GetTopNHealthStateAnalysisView(filter)
                            ;
                        analysisView.AlertSummary.OffLineCount = analysisView.AlertSummary.CriticalCount;
                        analysisView.AlertSummary.OnLineCount += analysisView.AlertSummary.WarningCount;
                        analysisView.HealthStateSummary.OffLineCount = analysisView.HealthStateSummary.CriticalCount;
                        analysisView.HealthStateSummary.OnLineCount += analysisView.HealthStateSummary.WarningCount;

                        requestConfig = requestConfig
                            .ApplyColorSchema(webAppRepo)
                            .ApplyColorRange(analysisView.AnalysisValue);

                        analysisView.ApiRequestConfig = requestConfig;
                        analysisView.AnalysisValue = analysisView.AnalysisValue.ApplyFormat(requestConfig);
                        if (!analysisView.HealthStateView.Any())
                        {
                            return analysisView;
                        }

                        analysisView.HealthStateView = analysisView.HealthStateView
                            .ApplyDcms(_twmRepo)
                            .ApplyReplace(requestConfig)
                            .AsQueryable()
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
                        return analysisView;
                    },
                    "twm.database" + filter.ToJson() + requestConfig.ToJson(),
                    _cacheTime
                    );


                if (!resultData.HealthStateView.Any())
                {
                    dataItem.TimeStamp = DateTime.Now;
                    dataItem.Value = resultData;

                    Logger.WarnFormat("/sdata/twm/database: no data.\nFitler{0}", filter.ToJson());
                    return Response.AsJson(dataItem,
                        HttpStatusCode.Accepted);
                }


                dataItem.TimeStamp = resultData.LastUpdateTime;
                dataItem.Value = resultData;
                //dataItem.ItemType = analysisView.GetType();
                return Negotiate
                    .WithView("index")
                    .WithModel(resultData.TopNArray)
                    .OrPartial(dataItem)
                    //.WithHeader("Cache-Control", "no-store")
                    .WithHeader("X-Pagination",
                        this.BindTo(new Dictionary<string, string>())
                            .GetPaginationHeader(Request.Url, requestConfig, resultData.TotalCount)
                    );
            };
        }
    }
}