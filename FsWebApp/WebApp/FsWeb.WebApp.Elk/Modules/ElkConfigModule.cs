using System.Reflection;
using log4net;
using Nancy;

namespace FsWeb.WebApp.Elk.Modules
{
    public class ElkConfigModule : NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public ElkConfigModule()
            : base("/Admin/elkconfig")
        {
            Get["/"] = _ => { return View["index"]; };
        }
    }
}