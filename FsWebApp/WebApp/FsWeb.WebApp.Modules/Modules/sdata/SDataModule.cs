namespace FsWeb.WebApp.Modules
{
    #region

    using System;
    using System.Reflection;

    using Foreshow.Helper;

    using FsDashboard.Repository.Models;
    using FsDashboard.Repository.Models.ViewModel;

    using FsWeb.Repository;

    using log4net;

    using Nancy;
    using Nancy.ModelBinding;

    #endregion

    public class SDataModule : NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public SDataModule(IFsDashboardRepository fsDbRepo)
            : base("/sdata/")
        {
            this.Get["/healthstate/topNstateView"] = _ =>
                {
                    //var id = _.getid;
                    FsDbHealthStateFilter filter = this.Bind<FsDbHealthStateFilter>();
                    //Logger.Debug("GetId: " +id);
                    Logger.Debug("filter: " + filter.ToJsonNullIgnore());

                    return null;
                };

            this.Get["/healthstate/topNstateAnalysisView/{getProp}"] = _ =>
                {
                    //var model = this.Bind<DynamicDictionary>();
                    //Logger.Debug("Bind Model. "+ model.ToJson());
                    var dataItem = new StatusDataItem();

                    string getProp = _.getProp;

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
                    }
                        Response.AsJson(dataItem);

                    var analysisView = fsDbRepo.GetTopNHealthStateAnalysisView(filter);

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