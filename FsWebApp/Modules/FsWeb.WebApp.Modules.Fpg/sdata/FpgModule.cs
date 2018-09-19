using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Foreshow.Helper;
using FsDashboard.Model;
using FsDashboard.Model.ViewModel;
using FsWeb.Repository;
using FsWeb.Repository.Helpers;
using FsWeb.WebApp.Helpers.Extensions;
using FsWeb.WebApp.Modules.Fpg.Extensions;
using log4net;
using Nancy;
using Nancy.ModelBinding;

namespace FsWeb.WebApp.Modules.Fpg.sdata
{
    #region

    

    #endregion

    public class SdataFpgModule : NancyModule
    {
        private static InMemoryCache cacheMemory = new InMemoryCache(MethodBase.GetCurrentMethod().DeclaringType?.Name ?? "DefaultCache");
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private static bool _menuAdded;
        //private ITwmRepository _twmRepo;
        static SdataFpgModule()
        {
            _menuAdded = false;
        }
        public SdataFpgModule(IFsDashboardRepository fsDbRepo, IWebAppRepository webAppRepo)
            : base("/sdata/fpg")
        {
            if (!_menuAdded)
            {
                //Logger.Debug("TwmModule: Add SideMenus");
                webAppRepo.SideMenus.AddMenu("FPG", "ScomPerf", "/sdata/fpg/scomperf");
                _menuAdded = true;
            }

            this.Get["/scomperf"] = _ =>
                {
                    //% Processor Time|_Total
                    //Memory|PercentMemoryUsed|
                    //LogicalDisk|% Free Space
                    //LogicalDisk|Avg. Disk sec/Transfer
                    FsDbPerformanceFilter filter = this.Bind<FsDbPerformanceFilter>();
                    ApiRequestConfig requestConfig = this.Bind<ApiRequestConfig>();

                    var dataItem = new StatusDataItem();
                    requestConfig.Sort = requestConfig.Sort ?? "server";

                    var filters = new List<FsDbPerformanceFilter>
                                      {
                                          new FsDbPerformanceFilter
                                              {
                                                  ObjectName =
                                                      "'Processor.*;% Processor Time;_Total' 'Memory;PercentMemoryUsed' 'LogicalDisk;% Free Space' 'LogicalDisk;% Idle Time'"
                                              }
                                      };

                    if (filter.IsNotNull())
                    {
                        filters.Add(filter);
                    }

                    var perfView = fsDbRepo
                    .GetFsPerformanceViews(filters);
                    if (!perfView.Any())
                    {
                        dataItem.Value = new TopNAnalysisView();

                        return this.Response.AsJson(dataItem, HttpStatusCode.Accepted);
                    }

                    //requestConfig = requestConfig.ApplyColorSchema(webAppRepo);

                    var topNAnalysis = cacheMemory.GetOrSet(
                        () => perfView.ToFpgPerformanceFormat(requestConfig),
                        this.GetType().FullName + filters.ToJsonNullIgnore(),
                        TimeSpan.FromSeconds(10));

                    //topNAnalysis.TopNArray.AsQueryable()
                    //    .ApplySort(requestConfig.Sort);

                    var totalCount = topNAnalysis.TotalCount;

                    dataItem.TimeStamp = topNAnalysis.LastUpdateTime;

                    dataItem.Value = topNAnalysis;

                    return Negotiate
                        .WithView("index")
                        .WithModel(dataItem.Value)
                        .OrPartial(dataItem)
                        .WithHeader("X-Pagination",
                            this.BindTo(new Dictionary<string, string>())
                                .GetPaginationHeader(Request.Url, requestConfig, totalCount)
                        );

                    
                };

            this.Get["/winrt"] = _ =>
                {
                    FsDbPerformanceFilter filter = this.Bind<FsDbPerformanceFilter>();
                    ApiRequestConfig requestConfig = this.Bind<ApiRequestConfig>();

                    var dataItem = new StatusDataItem();
                    requestConfig.Sort = requestConfig.Sort ?? "alertstate,-modificationTime";
                    var filters = new List<FsDbPerformanceFilter>
                                      {
                                          new FsDbPerformanceFilter
                                              {
                                                  MonitorName =
                                                      "WINRT.*Availability"
                                              }
                                      };

                    if (filter.IsNotNull())
                    {
                        filters.Add(filter);
                    }
                    var perfView = fsDbRepo.GetFsPerformanceViews(filters).ApplySort(requestConfig.Sort);
                    if (!perfView.Any())
                    {
                        dataItem.Value = new TopNAnalysisView();

                        return this.Response.AsJson(dataItem, HttpStatusCode.Accepted);
                    }

                    requestConfig = requestConfig.ApplyColorSchema(webAppRepo);

                    var topNAnalysis = cacheMemory.GetOrSet(
                        () => perfView.ToWinRtDataTableFormat(requestConfig),
                        this.GetType().FullName + filters.ToJsonNullIgnore(),
                        TimeSpan.FromSeconds(10));

                    //topNAnalysis.TopNArray.ApplySort(requestConfig.Sort);

                    var totalCount = topNAnalysis.TotalCount;

                    if (requestConfig.Fields.IsNotNull())
                    {
                        topNAnalysis.TopNArray =
                            topNAnalysis.TopNArray.Skip(requestConfig.PageSize * (requestConfig.Page - 1))
                                .Take(requestConfig.PageSize)
                                .DataShapedObject(requestConfig.Fields);
                    }
                    else
                    {
                        topNAnalysis.TopNArray =
                            topNAnalysis.TopNArray.Skip(requestConfig.PageSize * (requestConfig.Page - 1))
                                .Take(requestConfig.PageSize)
                                .DataShapedObject();
                    }

                    dataItem.TimeStamp = topNAnalysis.LastUpdateTime;

                    dataItem.Value = topNAnalysis;

                    return Negotiate
                        .WithView("index")
                        .WithModel(dataItem.Value)
                        .OrPartial(dataItem)
                        .WithHeader("X-Pagination",
                            this.BindTo(new Dictionary<string, string>())
                                .GetPaginationHeader(Request.Url, requestConfig, totalCount)
                        );
                    
                };
        }
    }
}