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
                    string getProp = _.getProp;
                //var id = _.getid;
                FsDbHealthStateFilter filter = this.Bind<FsDbHealthStateFilter>();
                //Logger.Debug("GetId: " +id);
                Logger.Debug("filter: " + filter.ToJsonNullIgnore());
                var analysisView = new TopNHealthStateAnalysisView();
                    analysisView.Title = "THis is TItle";
                    analysisView.HealthStateSummary.CriticalCount = 10;


                    var prop1Value = analysisView.GetPropertyValue(getProp);
                    
                return prop1Value;
            };

        }
    }
}
