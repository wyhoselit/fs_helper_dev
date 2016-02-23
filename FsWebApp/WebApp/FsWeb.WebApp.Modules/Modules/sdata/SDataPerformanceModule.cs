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
    using FsWeb.Repository.Helpers.FsDashboard;

    using log4net;

    using Nancy;
    using Nancy.ModelBinding;

    #endregion

    public class SDataPerformanceModule : NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public SDataPerformanceModule(IFsDashboardRepository fsDbRepo)
            : base("/sdata/performance")
        {
            this.Get["/topNPerfView"] = _ =>
                {

                    FsDbPerformanceFilter filter = this.Bind<FsDbPerformanceFilter>();
                    Logger.Debug("filter: " + filter.ToJsonNullIgnore());

                    ApiRequestConfig requestConfig = this.Bind<ApiRequestConfig>();
                    Logger.Debug("Request Config: " + requestConfig.ToJsonNullIgnore());

                    //Default Value;
                    var dataItem = new StatusDataItem();
                    requestConfig.Sort = requestConfig.Sort ?? "-value,-modificationTime";
                    
                    var perfView = fsDbRepo
                                .GetFsPerformanceViews(filter)
                                .AsQueryable()
                                .ApplySort(requestConfig.Sort)
                                .Skip(requestConfig.PageSize * (requestConfig.Page - 1))
                                .Take(requestConfig.PageSize)
                                .ToList();
                                ;
                                dataItem.TimeStamp = perfView.OrderBy(o => o.ModificationTime).Last().ModificationTime;
                                dataItem.Value = perfView;
                                //dataItem.ItemType = analysisView.GetType();
                                return Response.AsJson(dataItem);
                };

            this.Get["/topNPerfAnalysisView"] = _ =>
            {
                //Binding Request.

                FsDbPerformanceFilter filter = this.Bind<FsDbPerformanceFilter>();
                Logger.Debug("filter: " + filter.ToJsonNullIgnore());

                ApiRequestConfig requestConfig = this.Bind<ApiRequestConfig>();
                Logger.Debug("Request Config: " + requestConfig.ToJsonNullIgnore());

                //Default Value;
                var dataItem = new StatusDataItem();
                requestConfig.Sort = requestConfig.Sort ?? "alertState,-modificationTime";

                
                var analysisView = fsDbRepo
                                .GetTopNPerformanceAnalysisView(filter)
                                ;
                var totalCount = analysisView.PerformanceView.Count();
                var totalPages = (int)Math.Ceiling((double)totalCount / requestConfig.PageSize);

                analysisView.PerformanceView = analysisView.PerformanceView
                                                        .AsQueryable()
                                                        .ApplySort(requestConfig.Sort)
                                                        .Skip(requestConfig.PageSize * (requestConfig.Page - 1))
                                                        .Take(requestConfig.PageSize)
                                                        .ToList();
                // calculate data for metadata

                //var urlHelper = new UrlHelper(Request);
                //var prevLink = page > 1 ? urlHelper.Link("ExpenseGroupsList",
                //    new
                //    {
                //        page = page - 1,
                //        pageSize = pageSize,
                //        sort = sort
                //    ,
                //        status = status,
                //        userId = userId
                //    }) : "";
                //var nextLink = page < totalPages ? urlHelper.Link("ExpenseGroupsList",
                //    new
                //    {
                //        page = page + 1,
                //        pageSize = pageSize,
                //        sort = sort
                //    ,
                //        status = status,
                //        userId = userId
                //    }) : "";


                //var paginationHeader = new
                //{
                //    currentPage = page,
                //    pageSize = pageSize,
                //    totalCount = totalCount,
                //    totalPages = totalPages,
                //    previousPageLink = prevLink,
                //    nextPageLink = nextLink
                //};

                //HttpContext.Current.Response.Headers.Add("X-Pagination",
                //   Newtonsoft.Json.JsonConvert.SerializeObject(paginationHeader));

                dataItem.TimeStamp = analysisView.LastUpdateTime;
                dataItem.Value = analysisView;
                //dataItem.ItemType = analysisView.GetType();
                return Response.AsJson(dataItem);
            };

           

            this.Get["/topNPerfAnalysisView/{getProp}"] = _ =>
                {
                    //var model = this.Bind<DynamicDictionary>();
                    //Logger.Debug("Bind Model. "+ model.ToJson());
                    

                    //Binding request.
                    FsDbPerformanceFilter filter = this.Bind<FsDbPerformanceFilter>();
                    Logger.Debug("filter: " + filter.ToJsonNullIgnore());
                    ApiRequestConfig requestConfig = this.Bind<ApiRequestConfig>();
                    Logger.Debug("requestConfig: " + requestConfig.ToJsonNullIgnore());
                    
                    string getProp = _.getProp;
                    Logger.Debug("getProp: " + getProp);
                    
                   
                    //Default Value;
                    var dataItem = new StatusDataItem();
                    requestConfig.Sort = requestConfig.Sort ?? "alertState,-modificationTime";


                    if (getProp.Match("title"))
                    {
                        dataItem.Value = filter.Title;
                        return Response.AsJson(dataItem);
                    }
                    
                    var analysisView = fsDbRepo
                                    .GetTopNPerformanceAnalysisView(filter)
                                    ;
                    var totalCount = analysisView.PerformanceView.Count();
                    var totalPages = (int)Math.Ceiling((double)totalCount / requestConfig.PageSize);

                    analysisView.PerformanceView = analysisView.PerformanceView
                                                            .AsQueryable()
                                                            .ApplySort(requestConfig.Sort)
                                                            .Skip(requestConfig.PageSize * (requestConfig.Page - 1))
                                                            .Take(requestConfig.PageSize)
                                                            .ToList();
                    // calculate data for metadata
                    
                    //var urlHelper = new UrlHelper(Request);
                    //var prevLink = page > 1 ? urlHelper.Link("ExpenseGroupsList",
                    //    new
                    //    {
                    //        page = page - 1,
                    //        pageSize = pageSize,
                    //        sort = sort
                    //    ,
                    //        status = status,
                    //        userId = userId
                    //    }) : "";
                    //var nextLink = page < totalPages ? urlHelper.Link("ExpenseGroupsList",
                    //    new
                    //    {
                    //        page = page + 1,
                    //        pageSize = pageSize,
                    //        sort = sort
                    //    ,
                    //        status = status,
                    //        userId = userId
                    //    }) : "";


                    //var paginationHeader = new
                    //{
                    //    currentPage = page,
                    //    pageSize = pageSize,
                    //    totalCount = totalCount,
                    //    totalPages = totalPages,
                    //    previousPageLink = prevLink,
                    //    nextPageLink = nextLink
                    //};

                    //HttpContext.Current.Response.Headers.Add("X-Pagination",
                    //   Newtonsoft.Json.JsonConvert.SerializeObject(paginationHeader));


                    var propValue = analysisView.GetPropertyValue(getProp);

                    if (propValue.IsNull())
                    {
                        dataItem.Value = -1;
                        return Response.AsJson(dataItem, HttpStatusCode.BadRequest);
                    }

                    if (propValue is string && !requestConfig.Replace.IsEmpty() )
                    {
                        var replaceDictionary = requestConfig.Replace.ReplaceDictionary("|", "=");
                        propValue = propValue.ToString().MultipleReplace(replaceDictionary);
                    }
                    if (propValue.IsNumeric())
                    {
                        //formula
                        if (!requestConfig.NumFormat.IsEmpty())
                        {
                            propValue = ((double)propValue).ToString(requestConfig.NumFormat);
                        }
                    }
                    if (propValue is DateTime)
                    {
                        dataItem.DisplayName = ((DateTime)propValue).ToRelativeDateString();
                    }

                    dataItem.TimeStamp = analysisView.LastUpdateTime;
                    dataItem.Value = propValue;
                    dataItem.ItemType = propValue.GetType();
                    return Response.AsJson(dataItem);
                };
        }
    }
}