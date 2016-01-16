namespace FsWeb.WebApp.Modules
{
    using FsWeb.WebApp.Models;

    using Nancy;

    public class IndexModule : NancyModule
    {
        //http://www.jhovgaard.com/from-aspnet-mvc-to-nancy-part-1/
        //http://www.jhovgaard.com/from-aspnet-mvc-to-nancy-part-2/
        public IndexModule()
        {
            //todo: http://www.endycahyono.com/article/nancy-from-mvc-dev/
            this.Get["/"] = parameters =>
                {
                    
                    return this.View["index"]; 
                    
                };
            this.Get["/webAppConfig"] = _ =>
                {
                    var webconfig = new WebAppConfig();
                    return this.View["webAppConfig", webconfig];
                };

            this.Get["/home"] = _ =>
                { return this.View["home"]; };
        }
    
    }
}