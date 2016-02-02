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

    using Nancy;

    using log4net;

    using Nancy.ModelBinding;

    public class SDataModule: NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public SDataModule()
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
                //var id = _.getid;
                FsDbHealthStateFilter filter = this.Bind<FsDbHealthStateFilter>();
                //Logger.Debug("GetId: " +id);
                Logger.Debug("filter: " + filter.ToJsonNullIgnore());
                var analysisView = new TopNHealthStateAnalysisView();
                    analysisView.Title = "THis is TItle";
                    analysisView.HealthStateSummary.CriticalCount = 10;
                    analysisView.HealthStateView.AddRange(
                        new []
                            {
                                new FsHealthStateView
                            {
                                DisplayName = "Display Name 0",
                                Group = "Group0"
                            },
                            new FsHealthStateView
                            {
                                DisplayName = "Display Name 1",
                                Group = "Group1 "
                            },
                            new FsHealthStateView
                                {
                                    DisplayName = "DisplayName 2",
                                    Group="Group2"
                                }
                            }
                        
                        );

                    var propValue = analysisView.GetPropertyValue(getProp);
                    var dataItem = new StatusDataItem();
                    if (propValue.IsNull())
                    {
                        dataItem.Value = -1;
                        return Response.AsJson(dataItem, HttpStatusCode.NoContent);
                        
                    }
                    
                    dataItem.TimeStamp = analysisView.LastUpdateTime;
                    dataItem.Value = propValue;
                    dataItem.ItemType = propValue.GetType();
                return Response.AsJson(dataItem);
            };

        }
    }
}
