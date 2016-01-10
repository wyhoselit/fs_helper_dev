using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NancyMVCDevPointOfView.Modules
{
    using System.IO;
    using System.Runtime.InteropServices.ComTypes;

    using Nancy;
    using Nancy.ModelBinding;

    using NancyMVCDevPointOfView.Hello;

    //http://www.endycahyono.com/article/nancy-from-mvc-dev/
    //But Nancy allows different source code organization. My favorite is to have one folder for each module (the folder name matches the module name) and put all relevant views and viewmodels into the same folder. For example the HelloModule:
    //Create Hello folder.
    //Put HelloModule into Hello folder.
    //Create Index.cshtml inside Hello folder.
    //Create IndexModel.cs (viewmodel) inside Hello folder.
    public class HelloModule : NancyModule
    {
        public HelloModule()
        {
            //In MVC controller name ends with 'Controller'. In Nancy module name ends with 'Module'.
            //In MVC all routing rules are defined in 'App_Start\RouteConfig.cs'. In Nancy each module specifies what kind of route pattern it will handle.

            Get["/"] = Index;
            // assign a function to a route 'pattern' to handle requests that match the pattern
            // there are Get and Post collections

            // Redirect
            Get["/newlocation"] = _ =>
                {
                    var sesdata = Session["a"]; //get session data
                    Session.Delete("a");  //remove data from session
                    return sesdata; // will return 'brown fox to browser
                };

            Get["/WithLayout"] = _ =>
                {
                    ViewBag.title = "Layout Sample";
                    return View["WithLayout"];
                };

            //            HTML Helpers
            //Html.ActionLink, Html.BeginForm, Html.TextBox, etc are not available.
            //But! For creating links, you can just use ~. For example: <a href="~/otherpage">Go there</a>. The ~ can be used in other places too, like the form tag: <form action="~/theurl">.

            //Example of a filter inside a module:
            Before += ctx => null; //a Before filter


            Get["/error"] = _ =>
                { return new Response { StatusCode = HttpStatusCode.NotFound }; };


//            Require HTTPS
//Can be implemented as BeforeRequest filter.

//Output Cache, Generic Cache
//As far as I know, there is no built in one. But there is a sample code on how to implement output cache.
//https://github.com/NancyFx/Nancy/tree/master/src/Nancy.Demo.Caching

            //Returning Files /Binary
        //https://groups.google.com/forum/#!topic/nancy-web-framework/YOejlrL4DHI
//            In MVC, there is a 'File' response type. It is used like this:
//return File(output, "application/pdf");

            Get["/GetPdf"] = _ =>
                {
                    var file = new Response();
                    file.Headers["Content-Disposition"] = "attachment; filename=afile.pdf";
                    file.ContentType = "application/pdf";
                    file.Contents = str =>
                        {
                            using (var writer = new StreamWriter(str))
                            {
                                writer.Write("This is a Test");
                            }
                            ;
                        };
                    return file;
                    
                };
            Get["/GetFile"] = _ =>
                {
                    //return Response.AsFile("file", "contenttype");

                    //return Response.FromStream(stream).AsAttachment("default.png", "image/png");
                    //about Nancy is the Negotiate() keyword
                    var model = new IndexModel();
                    return Negotiate.WithModel(model).WithView("index");
                    //Now I can access
                    //http://server.tld/module/index.html
                    //which will render the model with the view or
                    //http://server.tld/module/index.json
                    //which will return the model as json or
                    //http://server.tld/module/index.xml
                    //which will return the model as xml
                };
        }

        //this is action
        private dynamic Index(dynamic parameters)
        {
            Session["a"] = "brown fox"; //save to session.

            return new Nancy.Responses.RedirectResponse("/newlocation");
//            Tempdata
//Looks like there is no TempData equivalent in Nancy for now, so message passing in Post-Redirect-Get scenario should use session.

            // note the ~ at the beginning
            return Response.AsRedirect("~/newlocation");

            // don't do this because the ~ won't work
            // return new Nancy.Responses.RedirectResponse("~/newlocation");

            //In MVC it is possible to bind to a list of objects or to a dictionary with query parameters that look like:
            //This is not yet supported in Nancy. So for dictionary or a list of objects, the payload has to be in the request body as JSON or XML.
            var input = this.Bind<IndexModel>();

            var data = new IndexModel();
            data.Code = "Sample Hello";
            //In MVC action's return type is ActionResult. In Nancy action's return type is dynamic.
            //In Nancy there is always only one action parameter, and the parameter type is dynamic.
            
            //In MVC there are ViewData and ViewBag. Nancy has ViewBag, but not ViewData. Usage is very similar to MVC:
            this.ViewBag.data = "send some data";

            
            
            return View["Index",data];
        }
    }
}