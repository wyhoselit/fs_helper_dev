using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Foreshow.Helper;
using FsDashboard.Model;
using FsDashboard.Model.ViewModel;
using FsWeb.Repository;
using FsWeb.Repository.FsDashboard.HealthState;
using FsWeb.Repository.FsDashboard.Performance;
using FsWeb.WebApp.Helpers.Extensions;
using log4net;
using Nancy;
using Nancy.ModelBinding;

namespace FsWeb.WebApp.Modules.TstarTel.sdata
{
    public class TstarTelSdataModules : NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private static readonly InMemoryCache _cacheData = new InMemoryCache(MethodBase.GetCurrentMethod().Name);
        private readonly TimeSpan _cacheTime = TimeSpan.FromSeconds(30);

        public TstarTelSdataModules(IFsDashboardRepository fsDbRepo, IWebAppRepository webAppRepo)
            : base("/sdata/tstartel")
        {
            Get["/"] = _ =>
            {
                return Negotiate
                    .WithView("index")
                    ;
            };

            Get["/cpu"] = _ =>
            {
                //Bind Request.
                var filterWindows = new FsDbPerformanceFilter();
                try
                {
                    filterWindows = this.Bind<FsDbPerformanceFilter>();
                }
                catch (Exception)
                {
                    
                }
                filterWindows.DisplayName = "CPU.Usage.5_min_avg_Load@v1";
                var filterUnix = new FsDbPerformanceFilter(); 
                try
                {
                    filterUnix = this.Bind<FsDbPerformanceFilter>();
                }
                catch (Exception)
                {
                    
                }
                filterUnix.DisplayName = "CPU.Stats.idle@v0";
                filterUnix.Formula = "100-v";
                var perfData = new FsDbPerformanceList();

                lock (perfData)
                {
                    
                    perfData.AddRange(
                        _cacheData.GetOrSet(() =>
                    {
                        return fsDbRepo.GetFsPerformanceList(filterWindows);
                    },
                            $"GetFsPerformanceList.{filterWindows.ToJson()}",
                            TimeSpan.FromSeconds(20))
                            );
                    perfData.AddRange(
                        _cacheData.GetOrSet(() =>
                        {
                            return fsDbRepo.GetFsPerformanceList(filterUnix);
                        },
                            $"GetFsPerformanceList.{filterUnix.ToJson()}",
                            TimeSpan.FromSeconds(20))
                            );
                }

                //Logger.Debug($"/sdata/tstartel/cpu perfData All: {perfData.Count}");
                var dataItem = new StatusDataItem();
                var requestConfig = new ApiRequestConfig();
                try
                {
                    requestConfig = this.Bind<ApiRequestConfig>();
                }
                catch (Exception)
                {
                    
                }
                requestConfig.Sort = requestConfig.Sort ?? "-value,-modificationTime,alertState";

                requestConfig = requestConfig
                    .ApplyColorSchema(webAppRepo);

                var analysisView = perfData
                    .ToTopNPerfAnalysisView()
                    .ApplyAlertState(requestConfig);
                analysisView.Title = requestConfig.Title;

                if (!analysisView.PerformanceView.Any())
                {
                    Logger.Warn(
                        $"/sdata/tstartel/cpu: no data.\nWindow Fitler{filterWindows.ToJson()};\n Unix Filter{filterUnix.ToJson()}");
                    dataItem.TimeStamp = DateTime.Now;

                    dataItem.Value = analysisView;
                    return Response.AsJson(dataItem, HttpStatusCode.Accepted);
                }
                analysisView.ApplyFormatAnalysisView(requestConfig);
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


            Get["/mem"] = _ =>
            {
                //Bind Request.

                var filter = new FsDbPerformanceFilter();
                try
                {
                    filter = this.Bind<FsDbPerformanceFilter>();
                }
                catch (Exception)
                {
                    
                }
                filter.ObjectName = "Memory_usage@v[14] Physical_memory@v[14]";


                var dataItem = new StatusDataItem();
                var requestConfig = new ApiRequestConfig();
                try
                {
                    requestConfig = this.Bind<ApiRequestConfig>();
                }
                catch (Exception)
                {
                    
                }
                
                requestConfig.Sort = requestConfig.Sort ?? "-value,-modificationTime,alertState";

                requestConfig = requestConfig
                    .ApplyColorSchema(webAppRepo);

                var analysisView = _cacheData.GetOrSet(
                            () =>
                            {
                                return fsDbRepo
                                    .GetTopNPerformanceAnalysisView(filter)
                                    .ApplyAlertState(requestConfig);
                            },
                            $"GetTopNPerformanceAnalysisView.{filter.ToJson()}",
                            TimeSpan.FromSeconds(20)
                            )
                            .CreateSerializedCopy();
                analysisView.Title = requestConfig.Title;

                if (!analysisView.PerformanceView.Any())
                {
                    Logger.Warn(
                        $"/sdata/tstartel/mem: no data.\n  Fitler{filter.ToJson()}");
                    dataItem.TimeStamp = DateTime.Now;

                    dataItem.Value = analysisView;
                    return Response.AsJson(dataItem, HttpStatusCode.Accepted);
                }
                //change avg,max,min value 
                analysisView.AnalysisValue.Min = analysisView
                    .PerformanceView.Where(w => w.ObjectName.Contains("@v1"))
                    .Sum(s => s.Value);

                analysisView.AnalysisValue.Max = analysisView
                    .PerformanceView.Where(w => w.ObjectName.Contains("@v4"))
                    .Sum(s => s.Value);
                analysisView.AnalysisValue.Avg = analysisView.AnalysisValue.Min
                    .Percent(
                        analysisView.AnalysisValue.Max
                    );


                analysisView.ApplyFormatAnalysisView(requestConfig);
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


            Get["/disk"] = _ =>
            {
                //Bind Request.
                var filter = new FsDbPerformanceFilter();
                try
                {
                        filter = this.Bind<FsDbPerformanceFilter>();
                }
                catch (Exception)
                {
                }
                filter.DisplayName = "Disk.Usage.*@v[14]";


                var dataItem = new StatusDataItem();

                var requestConfig = new ApiRequestConfig();
                try
                {
                    requestConfig = this.Bind<ApiRequestConfig>();
                }
                catch (Exception)
                {
                    
                }
                requestConfig.Sort = requestConfig.Sort ?? "-value,-modificationTime,alertState";

                requestConfig = requestConfig
                    .ApplyColorSchema(webAppRepo);

                var analysisView = _cacheData.GetOrSet(
                            () =>
                            {
                                return fsDbRepo
                                    .GetTopNPerformanceAnalysisView(filter)
                                    .ApplyAlertState(requestConfig);
                            },
                            $"GetTopNPerformanceAnalysisView.{filter.ToJson()}",
                            TimeSpan.FromSeconds(20)
                            )
                            .CreateSerializedCopy();
                
                analysisView.Title = requestConfig.Title;

                if (!analysisView.PerformanceView.Any())
                {
                    Logger.Warn(
                        $"/sdata/tstartel/disk: no data.\n  Fitler{filter.ToJson()}");
                    dataItem.TimeStamp = DateTime.Now;

                    dataItem.Value = analysisView;
                    return Response.AsJson(dataItem, HttpStatusCode.Accepted);
                }
                //change avg,max,min value 
                analysisView.AnalysisValue.Min = analysisView
                    .PerformanceView
                    .Where(w => w.ObjectName.Contains("@v1")
                                && w.Unit.Contains("Gb"))
                    .Sum(s => s.Value*125);
                analysisView.AnalysisValue.Min += analysisView
                    .PerformanceView
                    .Where(w => w.ObjectName.Contains("@v1")
                                && w.Unit.Contains("MB"))
                    .Sum(s => s.Value)
                    ;

                analysisView.AnalysisValue.Max = analysisView
                    .PerformanceView
                    .Where(w => w.ObjectName.Contains("@v4")
                                && w.Unit.Contains("Gb"))
                    .Sum(s => s.Value*125);
                analysisView.AnalysisValue.Max += analysisView
                    .PerformanceView
                    .Where(w => w.ObjectName.Contains("@v4")
                                && w.Unit.Contains("MB"))
                    .Sum(s => s.Value)
                    ;
                analysisView.AnalysisValue.Avg = analysisView.AnalysisValue.Min
                                                                        .Percent(
                                                                            analysisView.AnalysisValue.Max
                                                                        );


                analysisView.ApplyFormatAnalysisView(requestConfig);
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


            Get["/posfos"] = _ =>
            {
                //Bind Request.
                var filter = new FsDbHealthStateFilter();
                try
                {
                    filter = this.Bind<FsDbHealthStateFilter>();
                }
                catch (Exception)
                {
                    
                }
                filter.MonitorName = "url";
                
                var dataItem = new StatusDataItem();

                var requestConfig =new ApiRequestConfig();
                try
                {
                    requestConfig = this.Bind<ApiRequestConfig>();
                }
                catch (Exception)
                {
                    
                }
                requestConfig.Sort = requestConfig.Sort ?? "healthState,-modificationTime";

                requestConfig = requestConfig
                    .ApplyColorSchema(webAppRepo);

                var analysisView = _cacheData.GetOrSet(() =>
                {
                    return fsDbRepo.GetTopNHealthStateHostAliasGroupAnalysisView(filter);
                },
                            $"GetTopNHealthStateHostAliasGroupAnalysisView.{filter.ToJson()}",
                            TimeSpan.FromSeconds(20))
                            .CreateSerializedCopy();
                

                if (!analysisView.FsGroupByViews.Any())
                {
                    Logger.Warn(
                        $"/sdata/tstartel/posfox: no data.\n  Fitler{filter.ToJson()}");
                    dataItem.TimeStamp = DateTime.Now;

                    dataItem.Value = new TopNHealthStateAnalysisView();
                    return Response.AsJson(dataItem, HttpStatusCode.Accepted);
                }
                analysisView.Title = requestConfig.Title;
                analysisView = analysisView.ApplyAnalysisView(requestConfig);

                //analysisView.ApplyFormatAnalysisView(requestConfig);
                dataItem.TimeStamp = analysisView.LastUpdateTime;
                dataItem.Value = analysisView;

                return Negotiate
                    .WithView("index")
                    .WithModel(analysisView.FsGroupByViews)
                    .OrPartial(dataItem)
                    //.WithHeader("Cache-Control", "no-store")
                    .WithHeader("X-Pagination",
                        this.BindTo(new Dictionary<string, string>())
                            .GetPaginationHeader(Request.Url, requestConfig, analysisView.TotalCount)
                    );
            };


            Get["/estore"] = _ =>
            {
                //Bind Request.
                var filter =  this.Bind<FsDbHealthStateFilter>();

                
                filter.MonitorName = filter.MonitorName.IsEmpty() ? "url j sql": filter.MonitorName;
                //filter.TopGroup = filter.TopGroup.IsEmpty()? "estore": filter.TopGroup;

                var dataItem = new StatusDataItem();

                var requestConfig = this.Bind<ApiRequestConfig>();
                requestConfig.Sort = requestConfig.Sort ?? "healthState,-modificationTime";

                requestConfig = requestConfig
                    .ApplyColorSchema(webAppRepo);

                var analysisView = _cacheData.GetOrSet(() =>
                {
                    return fsDbRepo.GetTopNHealthStateHostAliasGroupAnalysisView(filter);
                },
                            $"GetTopNHealthStateHostAliasGroupAnalysisView.{filter.ToJson()}",
                            TimeSpan.FromSeconds(20))
                            .CreateSerializedCopy();

                if (!analysisView.FsGroupByViews.Any())
                {
                    Logger.Warn(
                        $"/sdata/tstartel/estore: no data.\n  Fitler{filter.ToJson()}");
                    dataItem.TimeStamp = DateTime.Now;

                    dataItem.Value = new TopNHealthStateAnalysisView();
                    return Response.AsJson(dataItem, HttpStatusCode.Accepted);
                }
                analysisView.Title = requestConfig.Title;
                analysisView = analysisView.ApplyAnalysisView(requestConfig);

                //analysisView.ApplyFormatAnalysisView(requestConfig);
                dataItem.TimeStamp = analysisView.LastUpdateTime;
                dataItem.Value = analysisView;

                return Negotiate
                    .WithView("index")
                    .WithModel(analysisView.FsGroupByViews)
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