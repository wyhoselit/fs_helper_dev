namespace FsWeb.WebApp.Modules
{
    #region

    using System;
    using System.Linq;
    using System.Reflection;

    using Foreshow.Helper;

    using FsDashboard.Model;
    using FsDashboard.Model.ViewModel;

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
            //this.Get["/healthstate/topNstateView"] = _ =>
            //    {
            //        //var id = _.getid;
            //        FsDbHealthStateFilter filter = this.Bind<FsDbHealthStateFilter>();
            //        //Logger.Debug("GetId: " +id);
            //        Logger.Debug("filter: " + filter.ToJsonNullIgnore());

            //        return null;
            //    };

        }
    }
}