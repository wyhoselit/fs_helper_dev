using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FromMvcToNancy.Admin
{
    using FromMvcToNancy.Models;

    using Nancy;

    public class AdminModule : NancyModule
    {
        public AdminModule(WebApplicationService webApplicationService)
            : base ("/admin")
        {
            Get["/"] = _ =>
                {
                    var model = new IndexModel
                                    {
                                        CreationDate = webApplicationService.GetcDateTime(),
                                        TotalRequests = webApplicationService.TimeRequest()
                                    };
                    return View["Index", model];
                };

        }
    }
}