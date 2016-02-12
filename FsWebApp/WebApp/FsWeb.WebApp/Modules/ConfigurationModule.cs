namespace FsWeb.WebApp.Modules
{
    #region

    using System.Reflection;

    using log4net;

    using Nancy;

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