namespace FsWeb.WebApp.Modules
{
    #region

    using System;
    using System.Linq;
    using System.Reflection;

    using Foreshow.Helper;

    using FsDashboard.Model;
    using FsDashboard.Model.ViewModel;

    using FsWeb.Models;
    using FsWeb.Repository;

    using log4net;

    using Nancy;
    using Nancy.ModelBinding;
    using System.Collections.Generic;
    using Extensions;
    using Foreshow.Helper.Statistics;
    using Helper;
    using System.Text.RegularExpressions;
    #endregion

    public class SDataHealthStateModule : NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public SDataHealthStateModule(IFsDashboardRepository fsDbRepo, IWebAppRepository webAppRepo)
            : base("/sdata/healthstate")
        {
            this.Get["/topNstateView"] = _ =>
                {
                    //var id = _.getid;
                    FsDbHealthStateFilter filter = this.Bind<FsDbHealthStateFilter>();
                    //Logger.Debug("GetId: " +id);
                    //Logger.Debug("filter: " + filter.ToJsonNullIgnore());

                    ApiRequestConfig requestConfig = this.Bind<ApiRequestConfig>();
                    //Logger.Debug("Request Config: " + requestConfig.ToJsonNullIgnore());

                    //Default Value;
                    var dataItem = new StatusDataItem();
                    requestConfig.Sort = requestConfig.Sort ?? "-value,-modificationTime";

                    var stateView = fsDbRepo
                        .GetFsHealthStateViews(filter)
                            .ApplyReplace(requestConfig)
                            .AsQueryable()
                        .ApplySort(requestConfig.Sort);

                    var totalCount = stateView.Count();
                    if (!stateView.Any())
                    {

                        Logger.WarnFormat("/sdata/healthstate/topNstateView: no data.\nFitler{0}", filter.ToJson());

                        dataItem.Value = new List<FsHealthStateView>();

                        return Response.AsJson(dataItem, HttpStatusCode.NoContent);
                    }

                    dataItem.TimeStamp = stateView.Max(o => o.ModificationTime);

                    var analysisValue = stateView.Select(v => v.Value).ToList().GetAnalysisData();
                    requestConfig = requestConfig
                                                .ApplyColorSchema(webAppRepo)
                                                .ApplyColorRange(analysisValue);

                    dataItem.Value =
                        stateView
                            .Skip(requestConfig.PageSize * (requestConfig.Page - 1))
                            .Take(requestConfig.PageSize)
                            .ToList()
                            //.ApplyColor(requestConfig)
                            .DataShapedObject(requestConfig.Fields);

                    return Response
                        .AsJson(dataItem)
                            .WithHeader("X-Pagination",
                            this.BindTo(new Dictionary<string, string>())
                            .GetPaginationHeader(Request.Url, requestConfig, totalCount)
                            )
                            ;
                };

            this.Get["/topNstateAnalysisView"] = _ =>
            {
                //Bind Request.
                FsDbHealthStateFilter filter = this.Bind<FsDbHealthStateFilter>();
                //Logger.Debug("filter: " + filter.ToJsonNullIgnore());
                

                ApiRequestConfig requestConfig = this.Bind<ApiRequestConfig>();
                //Logger.Debug("Request Config: "+ requestConfig.ToJsonNullIgnore());

                var dataItem = new StatusDataItem();

               //Default Value;
                requestConfig.Sort = requestConfig.Sort ??  "alertState,-modificationTime";

                
                
                var analysisView = fsDbRepo
                                .GetTopNHealthStateAnalysisView(filter)
                                ;
                var totalCount = analysisView.HealthStateView.Count();

                if(totalCount <= 0)
                {
                    dataItem.TimeStamp = DateTime.Now;
                    dataItem.Value = analysisView;

                    Logger.WarnFormat("/sdata/healthstate/topNstateAnalysisView: no data.\nFitler{0}", filter.ToJson());
                    return Response.AsJson(dataItem,
                            HttpStatusCode.NoContent);
                    
                }

                requestConfig = requestConfig
                           .ApplyColorSchema(webAppRepo)
                           .ApplyColorRange(analysisView.AnalysisValue);

                analysisView.ApiRequestConfig = requestConfig;

                analysisView.AnalysisValue = analysisView.AnalysisValue.ApplyFormat(requestConfig);

                analysisView.HealthStateView = analysisView.HealthStateView
                                                        .ApplyReplace(requestConfig)
                                                        .AsQueryable()
                                                        .ApplySort(requestConfig.Sort)
                                                        .Skip(requestConfig.PageSize * (requestConfig.Page - 1))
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
                return Response.AsJson(dataItem).WithHeader(
                            "X-Pagination",
                            this.BindTo(new Dictionary<string, string>())
                                .GetPaginationHeader(Request.Url, requestConfig, totalCount)); 
            };

            this.Get["/topNstateAnalysisView/{getProp}"] = _ =>
                {
                    //var model = this.Bind<DynamicDictionary>();
                    //Logger.Debug("Bind Model. "+ model.ToJson());

                    //Binding request.
                    var filter = this.Bind<FsDbHealthStateFilter>();
                    //Logger.Debug("filter: " + filter.ToJsonNullIgnore());
                    ApiRequestConfig requestConfig = this.Bind<ApiRequestConfig>();
                    //Logger.Debug("requestConfig: " + requestConfig.ToJsonNullIgnore());


                    var dataItem = new StatusDataItem();

                    string getProp = _.getProp;

                    if (getProp.Match("title"))
                    {
                        dataItem.Value = requestConfig.Title;
                        return Response.AsJson(dataItem);
                    }
                                        
                    var analysisView = fsDbRepo
                                    .GetTopNHealthStateAnalysisView(filter)
                                    ;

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
                                Match match = matches[0];
                                int index = int.Parse(match.Groups[2].Success ? match.Groups[2].Value : match.Groups[4].Value); //the regex guarantees that the second group is an integer, so no further check is needed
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
                            Match match = matches[0];
                            int index = int.Parse(match.Groups[2].Success ? match.Groups[2].Value : match.Groups[4].Value); //the regex guarantees that the second group is an integer, so no further check is needed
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
                    var totalPages = (int)Math.Ceiling((double)totalCount / requestConfig.PageSize);

                    analysisView.HealthStateView = analysisView.HealthStateView
                                                            .ApplyReplace(requestConfig)
                                                            .AsQueryable()
                                                            .ApplySort(requestConfig.Sort)
                                                            .Skip(requestConfig.PageSize * (requestConfig.Page - 1))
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
                            string thisValue = string.Empty;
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
                        dataItem.DisplayName = ((DateTime)propValue).ToRelativeShortString();
                    }
                   

                    dataItem.TimeStamp = analysisView.LastUpdateTime;

                    dataItem.Value = propValue;

                
                    //dataItem.ItemType = propValue.GetType();
                    return Response.AsJson(dataItem)
                       .WithHeader(
                            "X-Pagination",
                            this.BindTo(new Dictionary<string, string>())
                                .GetPaginationHeader(Request.Url, requestConfig, totalCount));
                    ;
                };
            
        }
    }
}