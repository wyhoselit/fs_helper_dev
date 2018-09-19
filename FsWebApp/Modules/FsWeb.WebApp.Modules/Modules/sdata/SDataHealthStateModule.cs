using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Foreshow.Helper;
using Foreshow.Helper.Statistics;
using FsDashboard.Model;
using FsDashboard.Model.ViewModel;
using FsWeb.Repository;
using FsWeb.Repository.Helpers;
using FsWeb.WebApp.Helpers.Extensions;
using log4net;
using Nancy;
using Nancy.ModelBinding;

namespace FsWeb.WebApp.Modules
{

    #region

    #endregion

    public class SDataHealthStateModule : NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private static bool _menuAdded;

        private static readonly ICache _cacheData = new InMemoryCache(MethodBase.GetCurrentMethod().DeclaringType?.Name ?? "DefaultCache");

        static SDataHealthStateModule()
        {
            _menuAdded = false;
        }

        public SDataHealthStateModule(IFsDashboardRepository fsDbRepo, IWebAppRepository webAppRepo)
            : base("/sdata/healthstate")
        {
            if (!_menuAdded)
            {
                webAppRepo.SideMenus.AddMenu(
                    "Status API",
                    "HealthState",
                    "/sdata/healthstate"
                    );
                _menuAdded = true;
            }
            Get["/"] = _ => { return View["index"]; };

            Get["/tv"] =
                Get["/tnv"] =
                    Get["/topNView"] =
                        Get["/topNstateView"] = _ =>
                        {
                            //var id = _.getid;
                            var filter = this.Bind<FsDbHealthStateFilter>();
                            //Logger.Debug("GetId: " +id);
                            //Logger.Debug("filter: " + filter.ToJsonNullIgnore());

                            var requestConfig = this.Bind<ApiRequestConfig>();
                            //Logger.Debug("Request Config: " + requestConfig.ToJsonNullIgnore());

                            //Default Value;
                            var dataItem = new StatusDataItem();
                            requestConfig.Sort = requestConfig.Sort ?? "healthState,-modificationTime";

                            var stateView =
                                _cacheData.GetOrSet(() => { return fsDbRepo.GetFsHealthStateViews(filter); },
                                    $"GetFsHealthStateViews.{filter.ToJson()}",
                                    TimeSpan.FromSeconds(20))
                                    .CreateSerializedCopy();

                            if (stateView == null || !stateView.Any())
                            {
                                Logger.WarnFormat("/sdata/healthstate/topNstateView: no data.\nFitler{0}",
                                    filter.ToJson());

                                dataItem.Value = new List<FsHealthStateView>();

                                return Response.AsJson(dataItem, HttpStatusCode.Accepted);
                            }
                            stateView = stateView
                                .ApplyReplace(requestConfig)
                                .ApplySort(requestConfig.Sort)
                                .ApplyRowNumber();

                            var totalCount = stateView.Count();


                            dataItem.TimeStamp = stateView.Max(o => o.ModificationTime);

                            var analysisValue = stateView.Select(v => v.Value).ToList().GetAnalysisData();
                            requestConfig = requestConfig
                                .ApplyColorSchema(webAppRepo)
                                .ApplyColorRange(analysisValue);

                            dataItem.Value =
                                stateView
                                    .Skip(requestConfig.PageSize*(requestConfig.Page - 1))
                                    .Take(requestConfig.PageSize)
                                    .ToList()
                                    //.ApplyColor(requestConfig)
                                    .DataShapedObject(requestConfig.Fields);

                            return Negotiate
                                .WithView("index")
                                .WithModel(dataItem.Value)
                                .OrPartial(dataItem)
                                //.WithHeader("Cache-Control", "no-store")
                                .WithHeader("X-Pagination",
                                    this.BindTo(new Dictionary<string, string>())
                                        .GetPaginationHeader(Request.Url, requestConfig, totalCount)
                                );

                            //return Response
                            //    .AsJson(dataItem)
                            //    .WithHeader("X-Pagination",
                            //        this.BindTo(new Dictionary<string, string>())
                            //            .GetPaginationHeader(Request.Url, requestConfig, totalCount)
                            //    )
                            //    ;
                        };

            Get["/tav"] =
                Get["/tnav"] =
                    Get["/topNAnalysisView"] =
                        Get["/topNstateAnalysisView"] = _ =>
                        {
                            //Bind Request.
                            var filter = this.Bind<FsDbHealthStateFilter>();
                            //Logger.Debug("filter: " + filter.ToJsonNullIgnore());


                            var requestConfig = this.Bind<ApiRequestConfig>();
                            //Logger.Debug("Request Config: "+ requestConfig.ToJsonNullIgnore());

                            var dataItem = new StatusDataItem();

                            //Default Value;
                            requestConfig.Sort = requestConfig.Sort ?? "healthState,-modificationTime";
                            requestConfig = requestConfig
                                .ApplyColorSchema(webAppRepo);

                            var analysisView =
                                _cacheData.GetOrSet(() => { return fsDbRepo.GetTopNHealthStateAnalysisView(filter); },
                                    $"GetTopNHealthStateAnalysisView.{filter.ToJson()}",
                                    TimeSpan.FromSeconds(20))
                                    .CreateSerializedCopy();

                            if (analysisView == null || !analysisView.HealthStateView.Any())
                            {
                                dataItem.TimeStamp = DateTime.Now;
                                dataItem.Value = analysisView;

                                Logger.WarnFormat("/sdata/healthstate/topNstateAnalysisView: no data.\nFitler{0}",
                                    filter.ToJsonNullIgnore());
                                return Response.AsJson(dataItem,
                                    HttpStatusCode.Accepted);
                            }

                            analysisView = analysisView.ApplyAnalysisView(requestConfig);
                            //requestConfig = requestConfig
                            //    .ApplyColorRange(analysisView.AnalysisValue);

                            //analysisView.ApiRequestConfig = requestConfig;
                            //analysisView.AnalysisValue = analysisView.AnalysisValue
                            //    .ApplyFormat(requestConfig);


                            //analysisView.HealthStateView = analysisView.HealthStateView
                            //    .ApplyReplace(requestConfig)
                            //    .ApplySort(requestConfig.Sort)
                            //    .ApplyRowNumber()
                            //    .Skip(requestConfig.PageSize*(requestConfig.Page - 1))
                            //    .Take(requestConfig.PageSize)
                            //    .ToList()
                            //    ;
                            //if (requestConfig.Fields.IsNotNull())
                            //{
                            //    analysisView.TopNArray = analysisView
                            //        .HealthStateView
                            //        .DataShapedObject(requestConfig.Fields)
                            //        ;

                            //    //analysisView.MergeTopNDataTable(analysisView.HealthStateView.ToDataTable(true, requestConfig.Fields));
                            //    //analysisView.TopNArray = analysisView
                            //    //    .HealthStateView
                            //    //    .ToDataTable(true, requestConfig.Fields)
                            //    //    .ToDynamic()
                            //    //    ;
                            //}
                            //else
                            //{
                            //    analysisView.TopNArray = analysisView
                            //        .HealthStateView
                            //        .DataShapedObject();
                            //    //analysisView.MergeTopNDataTable(analysisView.HealthStateView.ToDataTable());
                            //    //analysisView.TopNArray = analysisView
                            //    //    .HealthStateView
                            //    //    .ToDataTable()
                            //    //    .ToDynamic();
                            //}
                            //if (requestConfig.Fields.IsNull() || !requestConfig.Fields.Any(s => s.Match("HealthStateView")))
                            //{
                            //    //default 
                            //    analysisView.HealthStateView = new List<FsHealthStateView>();
                            //}
                            dataItem.TimeStamp = analysisView.LastUpdateTime;
                            dataItem.Value = analysisView;
                            //dataItem.ItemType = analysisView.GetType();
                            return Negotiate
                                .WithView("index")
                                .WithModel(dataItem.Value)
                                .OrPartial(dataItem)
                                //.WithHeader("Cache-Control", "no-store")
                                .WithHeader("X-Pagination",
                                    this.BindTo(new Dictionary<string, string>())
                                        .GetPaginationHeader(Request.Url, requestConfig, analysisView.TotalCount)
                                );

                            //return Response.AsJson(dataItem).WithHeader(
                            //    "X-Pagination",
                            //    this.BindTo(new Dictionary<string, string>())
                            //        .GetPaginationHeader(Request.Url, requestConfig, totalCount));
                        };

            Get["/topNAnalysisView/{getProp}"] =
                Get["/topNstateAnalysisView/{getProp}"] = _ =>
                {
                    //var model = this.Bind<DynamicDictionary>();
                    //Logger.Debug("Bind Model. "+ model.ToJson());

                    //Binding request.
                    var filter = this.Bind<FsDbHealthStateFilter>();
                    //Logger.Debug("filter: " + filter.ToJsonNullIgnore());
                    var requestConfig = this.Bind<ApiRequestConfig>();
                    //Logger.Debug("requestConfig: " + requestConfig.ToJsonNullIgnore());


                    var dataItem = new StatusDataItem();

                    string getProp = _.getProp;

                    if (getProp.Match("title"))
                    {
                        dataItem.Value = requestConfig.Title;
                        return Response.AsJson(dataItem);
                    }

                    var analysisView =
                        _cacheData.GetOrSet(() => { return fsDbRepo.GetTopNHealthStateAnalysisView(filter); },
                            $"GetTopNHealthStateAnalysisView.{filter.ToJson()}",
                            TimeSpan.FromSeconds(20))
                            .CreateSerializedCopy();


                    if (analysisView == null || !analysisView.HealthStateView.Any())
                    {
                        dataItem.TimeStamp = DateTime.Now;
                        dataItem.Value = analysisView;

                        Logger.Warn(
                            $"/sdata/healthstate/topNstateAnalysisView/{getProp}: no data.\nFitler{filter.ToJson()}");
                        return Response.AsJson(dataItem,
                            HttpStatusCode.Accepted);
                    }


                    if (getProp.Match(@"HealthStateView\."))
                    {
                        getProp = getProp.ToLower()
                            .Replace("HealthStateView.".ToLower(), "HealthStateView_0.");
                    }
                    var pattern = @"^(.*)\[(\d+)\]|(.*)_(\d+)";
                    if (getProp.Match(","))
                    {
                        foreach (var thisProp in getProp.Split(","))
                        {
                            if (thisProp.Match(pattern))
                            {
                                var matches = thisProp.RegMatchs(pattern);
                                var match = matches[0];
                                var index =
                                    int.Parse(match.Groups[2].Success ? match.Groups[2].Value : match.Groups[4].Value);
                                //the regex guarantees that the second group is an integer, so no further check is needed
                                if (index > 0)
                                {
                                    //from 0
                                    if (requestConfig.PageSize <= index)
                                    {
                                        requestConfig.PageSize = index + 1;
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        if (getProp.Match(pattern))
                        {
                            var matches = getProp.RegMatchs(pattern);
                            var match = matches[0];
                            var index =
                                int.Parse(match.Groups[2].Success ? match.Groups[2].Value : match.Groups[4].Value);
                            //the regex guarantees that the second group is an integer, so no further check is needed
                            if (index > 0)
                            {
                                //from 0
                                if (requestConfig.PageSize <= index)
                                {
                                    requestConfig.PageSize = index + 1;
                                }
                            }
                        }
                    }


                    var totalCount = analysisView.HealthStateView.Count();

                    requestConfig = requestConfig
                        .ApplyColorSchema(webAppRepo)
                        .ApplyColorRange(analysisView.AnalysisValue);

                    analysisView.ApiRequestConfig = requestConfig;
                    var totalPages = (int) Math.Ceiling((double) totalCount/requestConfig.PageSize);

                    analysisView.HealthStateView = analysisView.HealthStateView
                        .ApplyReplace(requestConfig)
                        .ApplySort(requestConfig.Sort)
                        .ApplyRowNumber()
                        .Skip(requestConfig.PageSize*(requestConfig.Page - 1))
                        .Take(requestConfig.PageSize)
                        .ToList();
                    if (requestConfig.Fields.IsNotNull())
                    {
                        analysisView.TopNArray = analysisView
                            .HealthStateView
                            .DataShapedObject(requestConfig.Fields);
                    }
                    else
                    {
                        analysisView.TopNArray = analysisView
                            .HealthStateView
                            .DataShapedObject();
                    }

                    object propValue = null;
                    Logger.Debug("GetProp:" + getProp);

                    try
                    {
                        if (getProp.Match(","))
                        {
                            var thisValue = string.Empty;
                            foreach (var thisProp in getProp.Split(","))
                            {
                                thisValue = thisValue.AddString(analysisView.GetPropertyValue(thisProp).ToString() + " ");
                            }
                            propValue = thisValue;
                        }
                        else
                        {
                            propValue = analysisView.GetPropertyValue(getProp);
                        }
                    }
                    catch (Exception)
                    {
                        //throw;
                    }

                    if (propValue.IsNull())
                    {
                        dataItem.Value = -1;
                        return Response.AsJson(dataItem, HttpStatusCode.BadRequest);
                    }

                    if (propValue is DateTime)
                    {
                        dataItem.DisplayName = ((DateTime) propValue).ToRelativeShortString();
                    }


                    dataItem.TimeStamp = analysisView.LastUpdateTime;

                    dataItem.Value = propValue;


                    //dataItem.ItemType = propValue.GetType();
                    return Response.AsJson(dataItem)
                        .WithHeader(
                            "X-Pagination",
                            this.BindTo(new Dictionary<string, string>())
                                .GetPaginationHeader(Request.Url, requestConfig, totalCount));
                    
                };
        }
    }
}