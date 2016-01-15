namespace FsWeb.WebApp.Modules.Modules.Admin
{
    using System.Reflection;

    using Foreshow.Helper;

    using log4net;

    using Nancy;

    public class AdminModule : NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        public AdminModule()
            : base("/admin")
        {
            //this.RequiresAuthentication();
            this.Get["/"] = _ =>
                { return this.View["Index"]; };
            this.Get["/add"] = _ =>
            { return this.View["Add"]; };

            this.Get["/list"] = _ =>
            {
                return "Get Performance List.".ToJson();
            };
        }
    }
}
