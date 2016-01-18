using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsWeb.WebApp.Modules
{
    using System.Reflection;

    using Foreshow.Helper;

    using FsWeb.WebApp.Helpers;

    using FsWeb.Repository;
    using FsWeb.WebApp.Models;

    using log4net;

    using Nancy;

    public class ConfigurationModule : NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        public ConfigurationModule()
            :base("/admin/configuration")
        {
            Get["/"] = _ =>
                { return View["index"]; };
             
        }
                
        

    }
}
