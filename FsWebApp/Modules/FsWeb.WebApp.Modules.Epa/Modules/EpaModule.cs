using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Foreshow.Helper;
using Foreshow.Helper.Statistics;
using FsDashboard.Model;
using FsDashboard.Model.ViewModel;
using FsWeb.Repository;
using FsWeb.WebApp.Helpers.Extensions;
using log4net;
using Nancy;
using Nancy.ModelBinding;

namespace FsWeb.WebApp.Modules.Epa.Modules
{
    public class EpaModule : NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private static readonly bool _menuAdded;

        static EpaModule()
        {
            _menuAdded = false;
        }

        public EpaModule(IFsDashboardRepository fsDbRepo, IWebAppRepository webAppRepo)
            : base("/sdata/epa")
        {
            if (!_menuAdded)
            {
                //Logger.Debug("TwmModule: Add SideMenus");
                //webAppRepo.SideMenus.AddMenu("EPA", "Icinga", "/sdata/epa/perf");
                //_menuAdded = true;
            }
            Get["/topNSqlServer"] = _ =>
            {
                var filter = this.Bind<FsDbPerformanceFilter>();
                var requestConfig = this.Bind<ApiRequestConfig>();

                var dataItem = new StatusDataItem();
                //set default value
                filter.MonitorName = filter.MonitorName ?? "MSSQL_ActiveSession";
                filter.DisplayName = filter.DisplayName ?? "ActiveSession@v1 empty@v1";
                requestConfig.Sort = requestConfig.Sort ?? "healthState,-value,-modificationTime";

                requestConfig = requestConfig
                            .ApplyColorSchema(webAppRepo);

                var analysisView = fsDbRepo.CacheData.GetOrSet(
                            () =>
                            {
                                var perfAnalysis =  fsDbRepo
                                    .GetTopNPerformanceAnalysisView(filter)
                                    .ApplyAlertState(requestConfig);


                                //1. update sesson healthState to gray. 灰燈(空值) 
                                perfAnalysis.PerformanceView.Select(p =>
                                {
                                    p.HealthState = (double)AlertState.Unknown;
                                    p.HealthStateColor = requestConfig.UnkownColor;
                                    p.HealthStateDesc = AlertState.Unknown.ToString();
                                    return p;
                                }).ToList();

                                var filterStatus = filter.CreateSerializedCopy();

                                filterStatus.MonitorName = "MSSQL_ServerStatus";
                                filterStatus.DisplayName = "@v1";
                                //2. update status with 綠燈(1) 紅燈(3) 
                                foreach (var h in fsDbRepo.GetFsPerformanceViews(filterStatus)
                                    .GroupBy(g => g.HostPath)
                                    .Select(s =>
                                        s.OrderByDescending(o => o.ModificationTime)
                                            .First())
                                    //.Where(w => w.Value > 0)
                                    )
                                {

                                    perfAnalysis.PerformanceView.Where(w => w.HostPath == h.HostPath
                                        )
                                        .Select(p =>
                                        {
                                            if (h.Value == 1.0)
                                            {
                                                p.HealthState = (double)AlertState.OnLine;
                                                p.HealthStateDesc = AlertState.OnLine.ToString();
                                                p.HealthStateColor = requestConfig.OnLineColor;

                                                return p;
                                            }
                                            if (h.Value == 3.0)
                                            {
                                                p.HealthState = (double)AlertState.Critical;
                                                p.HealthStateDesc = AlertState.Critical.ToString();
                                                p.HealthStateColor = requestConfig.CriticalColor;

                                                return p;
                                            }

                                            //Logger.Debug($"topNSqlServer: {h.HostPath};{h.FullName} {h.Value} default gray");
                                            return p;
                                        }).ToList();
                                }

                                perfAnalysis.HealthStateSummary.CriticalCount = perfAnalysis.PerformanceView.Count(w => w.HealthState == (double)AlertState.Critical);
                                perfAnalysis.HealthStateSummary.OnLineCount = perfAnalysis.PerformanceView.Count(w => w.HealthState == (double)AlertState.OnLine);
                                perfAnalysis.HealthStateSummary.UnKnownCount = perfAnalysis.PerformanceView.Count(w => w.HealthState == (double)AlertState.Unknown);

                                return perfAnalysis;
                            },
                            $"EPAtopNSqlServer.{filter.ToJson()}.{requestConfig.ToJson()}",
                            TimeSpan.FromSeconds(20)
                            )
                            .CreateSerializedCopy();
                analysisView.Title = requestConfig.Title;

                if (!analysisView.PerformanceView.Any())
                {
                    Logger.Warn($"/sdata/epa/topNSqlServer: no data.\nFitler{filter.ToJson()}");

                    dataItem.TimeStamp = DateTime.Now;

                    dataItem.Value = analysisView;
                    return Response.AsJson(dataItem, HttpStatusCode.Accepted);
                }

                analysisView.ApplyFormatAnalysisView(requestConfig);


                dataItem.TimeStamp = analysisView.LastUpdateTime;
                dataItem.Value = analysisView;
                

                return Response.AsJson(dataItem,
                    HttpStatusCode.OK);
            };

            Get["/topNSqlBufferCache"] = _ =>
            {
                var filter = this.Bind<FsDbPerformanceFilter>();
                var requestConfig = this.Bind<ApiRequestConfig>();

                var dataItem = new StatusDataItem();
                //set default value
                filter.MonitorName = filter.MonitorName ?? "MSSQL_BufferCacheHitRatio";
                filter.DisplayName = filter.DisplayName ?? "BufferCacheHitRatio@v1";
                requestConfig.Sort = requestConfig.Sort ?? "healthState,value,-modificationTime";

                requestConfig = requestConfig
                            .ApplyColorSchema(webAppRepo);

                var analysisView = fsDbRepo.CacheData.GetOrSet(
                            () =>
                            {
                                var perfAnalysis = fsDbRepo
                                    .GetTopNPerformanceAnalysisView(filter)
                                    .ApplyAlertState(requestConfig);


                                //1. update sesson healthState to gray. 灰燈(空值) 
                                perfAnalysis.PerformanceView.Select(p =>
                                {
                                    p.HealthState = (double)AlertState.Unknown;
                                    p.HealthStateColor = requestConfig.UnkownColor;
                                    p.HealthStateDesc = AlertState.Unknown.ToString();
                                    return p;
                                }).ToList();

                                var filterStatus = filter.CreateSerializedCopy();

                                filterStatus.MonitorName = "MSSQL_ServerStatus";
                                filterStatus.DisplayName = "@v1";
                                //2. update status with 綠燈(1) 紅燈(3) 
                                foreach (var h in fsDbRepo.GetFsPerformanceViews(filterStatus)
                                    .GroupBy(g => g.HostPath)
                                    .Select(s =>
                                        s.OrderByDescending(o => o.ModificationTime)
                                            .First())
                                    //.Where(w => w.Value > 0)
                                    )
                                {

                                    perfAnalysis.PerformanceView.Where(w => w.HostPath == h.HostPath
                                        )
                                        .Select(p =>
                                        {
                                            if (h.Value == 1.0)
                                            {
                                                p.HealthState = (double)AlertState.OnLine;
                                                p.HealthStateDesc = AlertState.OnLine.ToString();
                                                p.HealthStateColor = requestConfig.OnLineColor;

                                                return p;
                                            }
                                            if (h.Value == 3.0)
                                            {
                                                p.HealthState = (double)AlertState.Critical;
                                                p.HealthStateDesc = AlertState.Critical.ToString();
                                                p.HealthStateColor = requestConfig.CriticalColor;

                                                return p;
                                            }

                                            //Logger.Debug($"topNSqlServer: {h.HostPath};{h.FullName} {h.Value} default gray");
                                            return p;
                                        }).ToList();
                                }

                                perfAnalysis.HealthStateSummary.CriticalCount = perfAnalysis.PerformanceView.Count(w => w.HealthState == (double)AlertState.Critical);
                                perfAnalysis.HealthStateSummary.OnLineCount = perfAnalysis.PerformanceView.Count(w => w.HealthState == (double)AlertState.OnLine);
                                perfAnalysis.HealthStateSummary.UnKnownCount = perfAnalysis.PerformanceView.Count(w => w.HealthState == (double)AlertState.Unknown);

                                return perfAnalysis;
                            },
                            $"EPAtopNSqlServer.{filter.ToJson()}.{requestConfig.ToJson()}",
                            TimeSpan.FromSeconds(20)
                            )
                            .CreateSerializedCopy();
                analysisView.Title = requestConfig.Title;

                if (!analysisView.PerformanceView.Any())
                {
                    Logger.Warn($"/sdata/epa/topNSqlServer: no data.\nFitler{filter.ToJson()}");

                    dataItem.TimeStamp = DateTime.Now;

                    dataItem.Value = analysisView;
                    return Response.AsJson(dataItem, HttpStatusCode.Accepted);
                }

                analysisView.ApplyFormatAnalysisView(requestConfig);


                dataItem.TimeStamp = analysisView.LastUpdateTime;
                dataItem.Value = analysisView;


                return Response.AsJson(dataItem,
                    HttpStatusCode.OK);
            };
        }
    }
}