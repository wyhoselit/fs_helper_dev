namespace FsWeb.WebApp.Modules.Modules.Api
{
    using System;
    using System.Reflection;

    using Foreshow.Helper;

    using log4net;

    using Nancy;

    public class PerformanceModule : NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public PerformanceModule() 
            : base("/api/performance")
        {
            //this.RequiresAuthentication();
            Func<Request, bool> _isNotApiClient = request => !request.Headers.UserAgent.Match("curl");

            this.Get["/list", ctx=> _isNotApiClient.Invoke(ctx.Request)] = p =>
            {
                return "Get Performance List.";
            };

            this.Get["/list"] = p =>
                {
                    var message = "Get Performance List API.";
                    return this.Response.AsJson(message);
                };
        }
    }
}
