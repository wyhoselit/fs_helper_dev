using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsHelper.Repository.WebApp.Modules
{
    using Nancy;

    public class AdminLTE2Module : NancyModule
    {
        public AdminLTE2Module()
            : base("/AdminLTE2")
        {
            Get["/"] = _ =>
                { return View["Index"]; };
        }
    }
}
