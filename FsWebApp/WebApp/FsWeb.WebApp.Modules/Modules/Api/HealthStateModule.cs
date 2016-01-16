namespace FsWeb.WebApp.Modules.Modules.Api
{
    using System.Reflection;

    using Foreshow.Helper;

    using log4net;

    using Nancy;

    public class HealthStateModule :NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public HealthStateModule()
            : base("/api/performance")
        {
            this.Get["/list"] = p =>
            {
                return "Get Performance List.".ToJson();
            };
        }
    }
}
