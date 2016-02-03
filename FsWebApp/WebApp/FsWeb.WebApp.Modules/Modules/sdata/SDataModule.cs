using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace FsWeb.WebApp.Modules
{
    using System.Reflection;

    using Foreshow.Helper;

    using FsDashboard.Repository.Models;
    using FsDashboard.Repository.Models.ViewModel;

    using FsWeb.Repository;
    using FsWeb.Repository.Helpers.FsDashboard;

    using Nancy;

    using log4net;

    using Nancy.ModelBinding;

    public class SDataModule: NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public SDataModule(IFsDashboardRepository fsDbRepo)
            :base("/sdata/")
        {
            
            this.Get["/healthstate/topNstateView"] = _ =>
                {
                    //var id = _.getid;
                    FsDbHealthStateFilter filter = this.Bind<FsDbHealthStateFilter>();
                    //Logger.Debug("GetId: " +id);
                    Logger.Debug("filter: "+ filter.ToJsonNullIgnore());


                    return null;
                };

            this.Get["/healthstate/topNstateAnalysisView/{getProp}"] = _ =>
                {

                    var model = this.Bind<DynamicDictionary>();
                    Logger.Debug("Bind Model. "+ model.ToJson());

                    string getProp = _.getProp;
                    string replaceString = this.Request.Query["replace"];
                    string formatNumber = this.Request.Query["numFormat"] ?? "##.#";

                //var id = _.getid;
                FsDbHealthStateFilter filter = this.Bind<FsDbHealthStateFilter>();
                //Logger.Debug("GetId: " +id);
                Logger.Debug("filter: " + filter.ToJsonNullIgnore());


                    var analysisView = fsDbRepo.GetTopNHealthStateAnalysisView(filter);
                    
                    var propValue = analysisView.GetPropertyValue(getProp);
                    var dataItem = new StatusDataItem();
                    if (propValue.IsNull())
                    {
                        dataItem.Value = -1;
                        return Response.AsJson(dataItem, HttpStatusCode.NoContent);
                        
                    }

                    if (propValue is string && !replaceString.IsEmpty())
                    {
                        var replaceDictionary = replaceString.ReplaceDictionary("|","=");
                        dataItem.DisplayName = propValue.ToString().MultipleReplace(replaceDictionary);
                    }
                    if (propValue is int)
                    {
                        //formula
                        dataItem.DisplayName = ((int) propValue).ToString(formatNumber);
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
