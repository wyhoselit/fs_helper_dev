using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FromMvcToNancy.Home
{
    using FromMvcToNancy.Models;

    using Nancy;

    public class HomeModule :NancyModule
    {
        public HomeModule()
        {
            Get["/"] = _ =>
                { return View["Index"]; };

            Get["/blog"] = _ =>
                {
                    var blogPost = new BlogPost
                                       {
                                           Id = 1,
                                           Title = "From MVC to Nancy",
                                           Content = "Tutorial Nancy......",
                                           Tags = { "C#", "MVC", "Nancy"}
                                       };
                    
                    return View["BlogPost", blogPost];
                };


        }
    }
}