using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsWeb.WebApp.Modules.Modules.Api
{
    using System.IO;
    using System.Reflection;

    using Foreshow.Helper;

    using FsDashboard.Model.status;

    using log4net;

    using Nancy;

    public class ApiStatusModule :NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public ApiStatusModule(IRootPathProvider pathProvider)
            :base("/api/status")
        {
            var statusTypeXml = Path.Combine(pathProvider.GetRootPath(), "App_Data", "TopView.xml");

            Get["/type/{search?}"] = _ =>
                {
                    var data = new List<string>();
                    if (File.Exists(statusTypeXml))
                    {
                        var xml = File.ReadAllText(statusTypeXml);
                        var exportType = xml.ParseXML<ExportType>();

                    }


                    return Response.AsJson(data.ToArray());
                };

        }
    }
}
