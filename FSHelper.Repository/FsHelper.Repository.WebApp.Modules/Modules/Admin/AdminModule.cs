using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsHelper.Repository.WebApp.Modules.Modules.Admin
{
    using System.Reflection;

    using Foreshow.Helper;

    using log4net;

    using Nancy;
    using Nancy.Security;

    public class AdminModule : NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        public AdminModule()
            : base("/admin")
        {
            //this.RequiresAuthentication();
            Get["/"] = _ =>
                { return View["Index"]; };
            Get["/add"] = _ =>
            { return View["Add"]; };

            Get["/list"] = _ =>
            {
                return "Get Performance List.".ToJson();
            };
        }
    }
}
