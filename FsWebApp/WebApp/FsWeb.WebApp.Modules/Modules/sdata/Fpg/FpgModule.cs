namespace FsWeb.WebApp.Modules.Modules.sdata.Fpg
{
    #region

    using System.Collections.Generic;
    using System.Linq;

    using Foreshow.Helper;

    using FsDashboard.Model;
    using FsDashboard.Model.ViewModel;

    using FsWeb.Models;
    using FsWeb.Repository;
    using FsWeb.WebApp.Modules.Extensions;
    using FsWeb.WebApp.Modules.Helper;

    using Nancy;
    using Nancy.ModelBinding;

    #endregion

    public class SdataFpgModule : NancyModule
    {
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

                    var filters = new List<FsDbPerformanceFilter>()
                                      {
                                          new FsDbPerformanceFilter()
                                              {
                                                  ObjectName = "'Processor;% Processor Time;_Total' 'Memory;PercentMemoryUsed' 'LogicalDisk;% Free Space'"
                                              }
                                      };

                    if (filter.IsNotNull())
                    {
                        filters.Add(filter);
                    }

                    var perfView = fsDbRepo
                        .GetFsPerformanceViews(filters)
                        .AsQueryable()
                        ;
                    if (!perfView.Any())
                    {
                        dataItem.Value = new TopNAnalysisView();

                        return this.Response.AsJson(dataItem, HttpStatusCode.NoContent);
                    }

                    //requestConfig = requestConfig.ApplyColorSchema(webAppRepo);

                    var topNAnalysis = perfView.ToFpgPerformanceFormat(requestConfig);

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

                    return Response.AsJson(dataItem)
                        .WithHeader(
                            "X-Pagination",
                            this.BindTo(new Dictionary<string, string>())
                                .GetPaginationHeader(Request.Url, requestConfig, totalCount));


                };
            this.Get["/winrt"] = _ =>
                {
                    FsDbPerformanceFilter filter = this.Bind<FsDbPerformanceFilter>();
                    ApiRequestConfig requestConfig = this.Bind<ApiRequestConfig>();

                    var dataItem = new StatusDataItem();
                    requestConfig.Sort = requestConfig.Sort ?? "alertstate,-modificationTime";
                    var filters = new List<FsDbPerformanceFilter>()
                                      {
                                          new FsDbPerformanceFilter()
                                              {
                                                  MonitorName = "WINRT.*Availability"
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

                        return this.Response.AsJson(dataItem, HttpStatusCode.NoContent);
                    }

                    requestConfig = requestConfig.ApplyColorSchema(webAppRepo);

                    var topNAnalysis = perfView.ToWinRtDataTableFormat(requestConfig);

                    topNAnalysis.TopNArray.AsQueryable()
                        .ApplySort(requestConfig.Sort);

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

                    return Response.AsJson(dataItem)
                        .WithHeader(
                            "X-Pagination",
                            this.BindTo(new Dictionary<string, string>())
                                .GetPaginationHeader(Request.Url, requestConfig, totalCount));
                };
        }
    }
}