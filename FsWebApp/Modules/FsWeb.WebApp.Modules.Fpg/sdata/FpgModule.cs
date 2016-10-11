using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Foreshow.Helper;
using FsDashboard.Model;
using FsDashboard.Model.ViewModel;
using FsWeb.Repository;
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
        private static InMemoryCache cacheMemory = new InMemoryCache();
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public SdataFpgModule(IFsDashboardRepository fsDbRepo, IWebAppRepository webAppRepo)
            : base("/sdata/fpg")
        {
            this.Get["/scomperf"] = _ =>
                {
                    //% Processor Time|_Total
                    //Memory|PercentMemoryUsed|
                    //LogicalDisk|% Free Space
                    //LogicalDisk|Avg. Disk sec/Transfer
                    FsDbPerformanceFilter filter = this.Bind<FsDbPerformanceFilter>();
                    ApiRequestConfig requestConfig = this.Bind<ApiRequestConfig>();

                    var dataItem = new StatusDataItem();
                    requestConfig.Sort = requestConfig.Sort ?? "alertstate,-modificationTime";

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

                    var perfView = fsDbRepo.GetFsPerformanceViews(filters).AsQueryable();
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

                    //if (requestConfig.Fields.IsNotNull())
                    //{
                    //    topNAnalysis.TopNArray =
                    //        topNAnalysis.TopNArray.Skip(requestConfig.PageSize * (requestConfig.Page - 1))
                    //            .Take(requestConfig.PageSize)
                    //            .DataShapedObject(requestConfig.Fields);
                    //}
                    //else
                    //{
                    //    topNAnalysis.TopNArray =
                    //        topNAnalysis.TopNArray.Skip(requestConfig.PageSize * (requestConfig.Page - 1))
                    //            .Take(requestConfig.PageSize)
                    //            .DataShapedObject();
                    //}

                    dataItem.TimeStamp = topNAnalysis.LastUpdateTime;

                    dataItem.Value = topNAnalysis;

                    return this.Response.AsJson(dataItem)
                        .WithHeader(
                            "X-Pagination",
                            this.BindTo(new Dictionary<string, string>())
                                .GetPaginationHeader(this.Request.Url, requestConfig, totalCount));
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
                    var perfView = fsDbRepo.GetFsPerformanceViews(filters).AsQueryable().ApplySort(requestConfig.Sort);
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

                    //topNAnalysis.TopNArray.AsQueryable().ApplySort(requestConfig.Sort);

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

                    return this.Response.AsJson(dataItem)
                        .WithHeader(
                            "X-Pagination",
                            this.BindTo(new Dictionary<string, string>())
                                .GetPaginationHeader(this.Request.Url, requestConfig, totalCount));
                };
        }
    }
}