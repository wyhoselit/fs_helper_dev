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
                filter.DisplayName = filter.DisplayName ?? "@v1";
                requestConfig.Sort = requestConfig.Sort ?? "healthState,-value,-modificationTime";
                



                var perfView = fsDbRepo.GetFsPerformanceViews(filter);
                if (!perfView.Any())
                {
                    dataItem.Value = new TopNAnalysisView();
                    return Response.AsJson(dataItem, HttpStatusCode.Accepted);
                }

                var analysisValue = perfView
                    .ApplyReplace(requestConfig)
                    .Select(v => v.Value)
                    .ToList()
                    .GetAnalysisData();

                requestConfig = requestConfig.ApplyColorSchema(webAppRepo)
                    .ApplyColorRange(analysisValue);

                //1. update sesson healthState to gray. 灰燈(空值) 
                perfView.Select(p =>
                {
                    p.HealthState = (double) AlertState.Unknown;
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
                   
                    perfView.Where(w => w.HostPath == h.HostPath
                        )
                        .Select(p =>
                        {
                            if (h.Value == 1.0)
                            {
                                p.HealthState = (double) AlertState.OnLine;
                                p.HealthStateDesc = AlertState.OnLine.ToString();
                                p.HealthStateColor = requestConfig.OnLineColor;

                                return p;
                            }
                            if (h.Value == 3.0)
                            {
                                p.HealthState = (double) AlertState.Critical;
                                p.HealthStateDesc = AlertState.Critical.ToString();
                                p.HealthStateColor = requestConfig.CriticalColor;
                               
                                return p;
                            }
                            
                            Logger.Debug($"topNSqlServer: {h.HostPath};{h.FullName} {h.Value} default gray");
                            return p;
                        }).ToList();
                }


                perfView = perfView.ApplyAlertState(requestConfig)
                .ApplySort(requestConfig.Sort)
                    .ApplyRowNumber();
                //var totalcount = perfView.Count();
                dataItem.TimeStamp = perfView.Max(o => o.ModificationTime);
                dataItem.Value = perfView
                    .Skip(requestConfig.PageSize * (requestConfig.Page - 1))
                    .Take(requestConfig.PageSize)
                    .ToList()
                    .ApplyColor(requestConfig)
                    .DataShapedObject(requestConfig.Fields);


                return Response.AsJson(dataItem,
                    HttpStatusCode.OK);
            };
        }
    }
}