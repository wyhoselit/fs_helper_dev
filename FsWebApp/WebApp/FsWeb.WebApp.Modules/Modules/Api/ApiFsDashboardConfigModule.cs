using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsWeb.WebApp.Modules.Modules.Api
{
    using System.Reflection;

    using FsWeb.Repository;

    using log4net;

    using Nancy;

    public class ApiFsDashboardConfigModule : NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public ApiFsDashboardConfigModule(IWebAppRepository webAppRepo)
            : base("/api/fsdashboard")
        {
            Get["/"] = _ =>
                {
                    return Response.AsJson(webAppRepo.GetFsDashboardConfig());
                    
                };
        }
    }
}
