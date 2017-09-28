using System.Reflection;
using log4net;
using Nancy;

namespace FsWeb.WebApp.Elk.Modules
{
    #region

    

    #endregion

    public class ConfigurationModule : NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public ConfigurationModule()
            : base("/admin/configuration")
        {
            Get["/"] = _ => { return View["index"]; };
        }
    }
}