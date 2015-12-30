using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsHelper.Repository.WebApp.Modules.Api
{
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
            Get["/list"] = p =>
                {
                    return  "Get Performance List.".ToJson(); 
                };
        }
    }
}
