using System;
using System.Collections.Generic;
using System.Dynamic;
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

    public class SDataPerformanceModule : NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private static bool _menuAdded;
        public dynamic Model = new ExpandoObject();

        static SDataPerformanceModule()
        {
            _menuAdded = false;
        }

        public SDataPerformanceModule(IFsDashboardRepository fsDbRepo, IWebAppRepository webAppRepo)
            : base("/sdata/performance")
        {
            if (!_menuAdded)
            {
                webAppRepo.SideMenus.AddMenu(
                    "Status API",
                    "Performance",
                    "/sdata/performance"
                    );
                _menuAdded = true;
            }

            Get["/"] = _ => { return View["index"]; };

            Get["tv"] =
                Get["topNView"] =
                    Get["/topNPerfView"] = _ =>
                    {
                        var filter = this.Bind<FsDbPerformanceFilter>();
                        //Logger.Debug("filter: " + filter.ToJsonNullIgnore());

                        var requestConfig = this.Bind<ApiRequestConfig>();
                        //Logger.Debug("Request Config: " + requestConfig.ToJsonNullIgnore());

                        //Default Value;
                        var dataItem = new StatusDataItem();
                        requestConfig.Sort = requestConfig.Sort ?? "-value,-modificationTime,healthState";

                        var perfView = fsDbRepo
                            .GetFsPerformanceViews(filter);
                        if (perfView == null || !perfView.Any())
                        {
                            dataItem.Value = new List<FsPerformanceView>();
                            Logger.WarnFormat("/sdata/performance/topNPerfView: no data.\nFitler{0}", filter.ToJsonNullIgnore());
                            return Response.AsJson(dataItem, HttpStatusCode.Accepted);
                        }

                        var analysisValue = perfView
                            .ApplyReplace(requestConfig)
                            .Select(v => v.Value)
                            .ToList()
                            .GetAnalysisData();
                        requestConfig = requestConfig
                            .ApplyColorSchema(webAppRepo)
                            .ApplyColorRange(analysisValue);

                        perfView = perfView
                            .ApplyAlertState(requestConfig)
                            .AsQueryable()
                            .ApplySort(requestConfig.Sort)
                            .ToList();

                        var totalCount = perfView.Count();

                        dataItem.TimeStamp = perfView.Max(o => o.ModificationTime);

                        dataItem.Value =
                            perfView
                                .Skip(requestConfig.PageSize*(requestConfig.Page - 1))
                                .Take(requestConfig.PageSize)
                                .ToList()
                                .ApplyColor(requestConfig)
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


                        //    return Response
                        //.AsJson(dataItem)
                        //.WithHeader("X-Pagination",
                        //    this.BindTo(new Dictionary<string, string>())
                        //        .GetPaginationHeader(Request.Url, requestConfig, totalCount)
                        //)
                        //;
                    };

            Get["tav"] =
                Get["topNAnalysisView"] =
                    Get["/topNPerfAnalysisView"] = _ =>
                    {
                        //Binding Request.

                        var filter = this.Bind<FsDbPerformanceFilter>();
                        //Logger.Debug("filter: " + filter.ToJsonNullIgnore());

                        var requestConfig = this.Bind<ApiRequestConfig>();
                        //Logger.Debug("Request Config: " + requestConfig.ToJsonNullIgnore());

                        //Default Value;
                        var dataItem = new StatusDataItem();
                        requestConfig.Sort = requestConfig.Sort ?? "-value,-modificationTime,healthState";

                        var analysisView = fsDbRepo.GetTopNPerformanceAnalysisView(filter);

                        if (analysisView == null || !analysisView.PerformanceView.Any())
                        {
                            Logger.WarnFormat("/sdata/performance/topNPerfAnalysisView: no data.\nFitler{0}",
                                filter.ToJson());

                            dataItem.TimeStamp = DateTime.Now;

                            dataItem.Value = analysisView;
                            return Response.AsJson(dataItem, HttpStatusCode.Accepted);
                        }

                        analysisView.Title = requestConfig.Title;
                        requestConfig = requestConfig
                            .ApplyColorSchema(webAppRepo)
                            .ApplyColorRange(analysisView.AnalysisValue);
                        analysisView.ApiRequestConfig = requestConfig;
                        analysisView.AnalysisValue = analysisView.AnalysisValue.ApplyFormat(requestConfig);


                        analysisView = analysisView.ApplyAnalysisColor(requestConfig);


                        var totalCount = analysisView.PerformanceView.Count();

                        analysisView.PerformanceView =
                            analysisView.PerformanceView
                                .ApplyReplace(requestConfig)
                                .ApplyAlertState(requestConfig);
                        try
                        {
                            analysisView.AlertSummary = analysisView.PerformanceView
                                .Select(s => s.AlertState)
                                .GetAlertStateSummary();
                        }
                        catch (Exception exp)
                        {
                            Logger.Error(analysisView.PerformanceView
                                .Select(s => s.AlertState).ToJson());
                            Logger.Error("topNPerfAnalysisView: AlertSummary Error", exp);
                        }

                        analysisView.AlertState =
                            analysisView.PerformanceView.Min(m => m.AlertState);
                        var config = FsDashboardRepository.FsDbConfig;
                        analysisView.AlertStateColor = config[AlertState.Unknown + "Color"];
                        try
                        {
                            if (analysisView.AlertState != null)
                            {
                                var thisAlertState = (AlertState) (int) analysisView.AlertState;
                                analysisView.AlertStateColor = config[thisAlertState + "Color"];
                            }
                        }
                        catch (Exception)
                        {
                        }


                        //analysisView.AlertState = (double) alertState.Value;
                        //try
                        //{
                        //    analysisView.AlertStateColor = config[alertState + "Color"];
                        //}
                        //catch (Exception)
                        //{
                        //    Logger.WarnFormat("ToTopNPerfAnalysisView: Alert {0} Color Not Found:", alertState);
                        //    analysisView.AlertStateColor = config[AlertState.Unknown + "Color"];
                        //}


                        analysisView.PerformanceView = analysisView.PerformanceView
                            .AsQueryable()
                            .ApplySort(requestConfig.Sort)
                            .Skip(requestConfig.PageSize*(requestConfig.Page - 1))
                            .Take(requestConfig.PageSize)
                            .ToList()
                            .ApplyColor(requestConfig)
                            ;

                        if (requestConfig.Fields.IsNotNull())
                        {
                            analysisView.TopNArray = analysisView
                                .PerformanceView
                                .DataShapedObject(requestConfig.Fields)
                                ;
                        }
                        else
                        {
                            analysisView.TopNArray = analysisView
                                .PerformanceView
                                .DataShapedObject();
                        }

                        if (requestConfig.Fields.IsNull() || !requestConfig.Fields.Any(s => s.Match("PerformanceView")))
                        {
                            //default 
                            analysisView.PerformanceView = new List<FsPerformanceView>();
                        }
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
                                    .GetPaginationHeader(Request.Url, requestConfig, totalCount)
                            );
                        //return Response.AsJson(dataItem)
                        //    .WithHeader(
                        //        "X-Pagination",
                        //        this.BindTo(new Dictionary<string, string>())
                        //            .GetPaginationHeader(Request.Url, requestConfig, totalCount));
                        //;
                    };

            Get["tnv/{getProp}"] =
                Get["/topNAnalysisView/{getProp}"] =
                    Get["/topNPerfAnalysisView/{getProp}"] = _ =>
                    {
                        //var model = this.Bind<DynamicDictionary>();
                        //Logger.Debug("Bind Model. "+ model.ToJson());

                        //Binding request.
                        var filter = this.Bind<FsDbPerformanceFilter>();
                        //Logger.Debug("filter: " + filter.ToJsonNullIgnore());
                        var requestConfig = this.Bind<ApiRequestConfig>();
                        //Logger.Debug("requestConfig: " + requestConfig.ToJsonNullIgnore());

                        string getProp = _.getProp;
                        //Logger.Debug("getProp: " + getProp);

                        //Default Value;
                        var dataItem = new StatusDataItem();
                        requestConfig.Sort = requestConfig.Sort ?? "-value,-modificationTime";

                        if (getProp.Match("title"))
                        {
                            dataItem.Value = requestConfig.Title;
                            return Response.AsJson(dataItem);
                        }

                        var analysisView = fsDbRepo.GetTopNPerformanceAnalysisView(filter);

                        if (analysisView == null || !analysisView.PerformanceView.Any())
                        {
                            Logger.Warn(
                                $"/sdata/performance/topNPerfAnalysisView/{getProp}: no data.\nFitler{filter.ToJson()}");

                            dataItem.TimeStamp = DateTime.Now;

                            dataItem.Value = analysisView;
                            return Response.AsJson(dataItem, HttpStatusCode.Accepted);
                        }


                        if (getProp.Match(@"PerformanceView\."))
                        {
                            getProp = getProp.ToLower()
                                .Replace("PerformanceView.".ToLower(), "PerformanceView_0.");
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
                                        int.Parse(match.Groups[2].Success
                                            ? match.Groups[2].Value
                                            : match.Groups[4].Value);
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

                        var totalCount = analysisView.PerformanceView.Count();

                        requestConfig = requestConfig
                            .ApplyColorSchema(webAppRepo)
                            .ApplyColorRange(analysisView.AnalysisValue);

                        analysisView.ApiRequestConfig = requestConfig;

                        analysisView.AnalysisValue = analysisView.AnalysisValue.ApplyFormat(requestConfig);


                        analysisView.PerformanceView =
                            analysisView.PerformanceView
                                .ApplyReplace(requestConfig)
                                .AsQueryable()
                                .ApplySort(requestConfig.Sort)
                                .Skip(requestConfig.PageSize*(requestConfig.Page - 1))
                                .Take(requestConfig.PageSize)
                                .ToList()
                                .ApplyColor(requestConfig);
                        if (requestConfig.Fields.IsNotNull())
                        {
                            analysisView.TopNArray = analysisView
                                .PerformanceView
                                .DataShapedObject(requestConfig.Fields);
                        }
                        else
                        {
                            analysisView.TopNArray = analysisView
                                .PerformanceView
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
                                    thisValue =
                                        thisValue.AddString(analysisView.GetPropertyValue(thisProp).ToString() + " ");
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