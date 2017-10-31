using System.Reflection;
using log4net;
using Nancy;

namespace FsWeb.WebApp.Elk.Modules
{
    #region

    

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