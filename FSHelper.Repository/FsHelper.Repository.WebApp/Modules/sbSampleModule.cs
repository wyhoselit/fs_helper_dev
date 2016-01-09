using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsHelper.Repository.WebApp.Modules
{
    using Nancy;

    public class sbSampleModule :NancyModule
    {
        public sbSampleModule()
            : base("/sbsamples")
        {
            Get["/"] = _ =>
                { return View["index"]; };

            Get["/forms"] = _ =>
            { return View["Forms"]; };

        }
    }
}
