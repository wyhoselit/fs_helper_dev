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

    #endregion

    public class SDataHealthStateModule : NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public SDataHealthStateModule(IFsDashboardRepository fsDbRepo)
            : base("/sdata/healthstate")
        {
            this.Get["/topNstateView"] = _ =>
                {
                    //var id = _.getid;
                    FsDbHealthStateFilter filter = this.Bind<FsDbHealthStateFilter>();
                    //Logger.Debug("GetId: " +id);
                    Logger.Debug("filter: " + filter.ToJsonNullIgnore());

                    return null;
                };

            this.Get["/topNstateAnalysisView"] = _ =>
            {
                //Bind Request.
                FsDbHealthStateFilter filter = this.Bind<FsDbHealthStateFilter>();
                Logger.Debug("filter: " + filter.ToJsonNullIgnore());
                

                ApiRequestConfig requestConfig = this.Bind<ApiRequestConfig>();
                Logger.Debug("Request Config: "+ requestConfig.ToJsonNullIgnore());

                var dataItem = new StatusDataItem();

               //Default Value;
                requestConfig.Sort = requestConfig.Sort ??  "alertState,-modificationTime";

                
                
                var analysisView = fsDbRepo
                                .GetTopNHealthStateAnalysisView(filter)
                                ;
                var totalCount = analysisView.HealthStateView.Count();
                var totalPages = (int)Math.Ceiling((double)totalCount / requestConfig.PageSize);

                analysisView.HealthStateView = analysisView.HealthStateView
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

            this.Get["/topNstateAnalysisView/{getProp}"] = _ =>
                {
                    //var model = this.Bind<DynamicDictionary>();
                    //Logger.Debug("Bind Model. "+ model.ToJson());
                    var dataItem = new StatusDataItem();

                    string getProp = _.getProp;
                    string sortBy = this.Request.Query["sort"];
                    if (sortBy.IsEmpty())
                    {
                        sortBy = "alertState,-modificationTime";
                    }
                    int page = this.Request.Query["page"];
                    if (page.IsNull() || page < 1)
                    {
                        page = 1;
                    }
                    int pageSize = this.Request.Query["pagesize"];
                    if (pageSize.IsNull() || pageSize < 1)
                    {
                        pageSize = 100;
                    }

                    string replaceString = this.Request.Query["replace"];
                    string formatNumber = this.Request.Query["numFormat"];
                    //if(formatNumber.IsEmpty()) 
                    //    formatNumber = "##.#";
                    //var id = _.getid;
                    FsDbHealthStateFilter filter = this.Bind<FsDbHealthStateFilter>();

                    //Logger.Debug("GetId: " +id);
                    Logger.Debug("filter: " + filter.ToJsonNullIgnore());
                    if (getProp.Match("title"))
                    {
                        dataItem.Value = filter.Title;
                        Response.AsJson(dataItem);
                    }
                    
                    var analysisView = fsDbRepo
                                    .GetTopNHealthStateAnalysisView(filter)
                                    ;
                    var totalCount = analysisView.HealthStateView.Count();
                    var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

                    analysisView.HealthStateView = analysisView.HealthStateView
                                                            .AsQueryable()
                                                            .ApplySort(sortBy)
                                                            .Skip(pageSize * (page - 1))
                                                            .Take(pageSize)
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

                    if (propValue is string && !replaceString.IsEmpty())
                    {
                        var replaceDictionary = replaceString.ReplaceDictionary("|", "=");
                        propValue = propValue.ToString().MultipleReplace(replaceDictionary);
                    }
                    if (propValue.IsNumeric())
                    {
                        //formula
                        if (!formatNumber.IsEmpty())
                        {
                            propValue = ((double)propValue).ToString(formatNumber);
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