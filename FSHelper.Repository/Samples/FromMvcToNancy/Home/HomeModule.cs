using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FromMvcToNancy.Home
{
    using FromMvcToNancy.Models;

    using Nancy;
    using Nancy.ModelBinding;

    public class HomeModule :NancyModule
    {
        public HomeModule()
        {
            Get["/"] = _ =>
                {
                    return View["Index"];
                };

            Get["/blog"] = _ =>
                {
                    var blogPost = new BlogPost
                                       {
                                           Id = 1,
                                           Title = "From MVC to Nancy",
                                           Content = "Tutorial Nancy......",
                                           Tags = { "C#", "MVC", "Nancy" }
                                       };

                    return View["BlogPost", blogPost];
                };
            Get["/new/"] = _ =>
                {
                    var blogPost = new BlogPost();
                    return View["BlogNew", blogPost];
                };

            Post["/new"] = _ =>
                {
                    var blogPost = this.Bind<BlogPost>();
                    return Response.AsRedirect("/?status=added&title=" + blogPost.Title);

                };
        }

    }
}