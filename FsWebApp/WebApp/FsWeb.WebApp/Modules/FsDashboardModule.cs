namespace FsWeb.WebApp.Modules
{
    #region

    using System.Reflection;

    using log4net;

    using Nancy;

    #endregion

    public class FsDashboardModule : NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public FsDashboardModule()
            : base("/fsdashboard")
        {
            Get["/"] = _ => { return View["index"]; };
        }
    }
}