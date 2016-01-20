namespace FsWeb.WebApp.Modules.Api
{
    using System;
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
            //this.RequiresAuthentication();
            Func<Request, bool> _isNotApiClient = request => !request.Headers.UserAgent.Match("curl");

        //http://www.codeproject.com/Articles/886139/CRUD-Operations-in-NancyFx-using-ASP-NET-and
        //http://alexboyd.me/2014/03/nancyfx-ef-crud/
        //http://www.codeproject.com/Articles/680119/Creating-a-REST-Server-for-a-CRUD-Web-Application
        //http://www.c-sharpcorner.com/UploadFile/g_arora/crud-operations-in-nancyfx-using-Asp-Net-and-fluentnhibernat/

            
            Get["/"] = _ =>
                { return HttpStatusCode.NotImplemented; };

            Post["/"] = _ =>
            { return HttpStatusCode.NotImplemented; };

            Put["/{id:int}"] = _ =>
            { return HttpStatusCode.NotImplemented; };

            Delete["/{id:int}"] = _ =>
            { return HttpStatusCode.NotImplemented; };

            Patch["/{id:int}"] = _ =>
            { return HttpStatusCode.NotImplemented; };

            this.Get["/list", ctx=> _isNotApiClient.Invoke(ctx.Request)] = p =>
            {
                return "Get Performance List.";
            };

            this.Get["/list"] = p =>
                {
                    var message = "Get Performance List API.";
                    return this.Response.AsJson(message);
                };
        }
    }
}
