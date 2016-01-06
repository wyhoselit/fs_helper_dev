using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsHelper.Repository.WebApp.Modules.Api
{
    using System.Reflection;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    using log4net;

    using Nancy;
    using Nancy.Security;

    public class PerformanceModule : NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public PerformanceModule() 
            : base("/api/performance")
        {
            //this.RequiresAuthentication();
            Func<Request, bool> _isNotApiClient = request => !request.Headers.UserAgent.Match("curl");

            Get["/list", ctx=> _isNotApiClient.Invoke(ctx.Request)] = p =>
            {
                return "Get Performance List.";
            };

            Get["/list"] = p =>
                {
                    var message = "Get Performance List API.";
                    return Response.AsJson(message);
                };
        }
    }
}
