using Nancy;

namespace FsHelper.Repository.WebApp.Modules
{
    using FsHelper.Repository.WebApp.Models;

    public class IndexModule : NancyModule
    {
        //http://www.jhovgaard.com/from-aspnet-mvc-to-nancy-part-1/
        //http://www.jhovgaard.com/from-aspnet-mvc-to-nancy-part-2/
        public IndexModule()
        {
            //todo: http://www.endycahyono.com/article/nancy-from-mvc-dev/
            Get["/"] = parameters =>
                {
                    
                    return View["index"]; 
                    
                };
            Get["/webAppConfig"] = _ =>
                {
                    var webconfig = new WebAppConfig();
                    return View["webAppConfig", webconfig];
                };

            Get["/home"] = _ =>
                { return View["home"]; };
        }
    
    }
}