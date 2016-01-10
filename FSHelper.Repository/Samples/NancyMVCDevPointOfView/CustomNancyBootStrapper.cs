using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NancyMVCDevPointOfView
{
    using Nancy;
    using Nancy.Bootstrapper;
    using Nancy.Session;
    using Nancy.TinyIoc;

    public class CustomNancyBootStrapper : DefaultNancyBootstrapper
    {
        protected override void RequestStartup(TinyIoCContainer container, IPipelines pipelines, NancyContext context)
        {
            base.RequestStartup(container, pipelines, context);

            //hooking up filters
            pipelines.BeforeRequest += CheckSomething;
            pipelines.AfterRequest += ModifyResult;
            pipelines.OnError += HandleThisError;
        }

        protected override void ApplicationStartup(TinyIoCContainer container, IPipelines pipelines)
        {
             //Session
            //According to my limited research there is only one built in session mechanism in Nancy. It uses browser cookie instead of server memory (good decision in my opinion). By default it is not enabled. To enable it, the default Nancy bootstrapper needs to be overridden.

            base.ApplicationStartup(container, pipelines);
            CookieBasedSessions.Enable(pipelines); //this is the line
        }

        public Response CheckSomething(NancyContext ctx)
        {
            return null;
            if (ctx.Request.Headers["Magic-World"].FirstOrDefault() != "Please")
            {
                return new Response
                           {
                               StatusCode = HttpStatusCode.BadRequest
                           };
            }
            //if you return null, nancy will proceed to module
            return null;
        }

        public void ModifyResult(NancyContext ctx)
        {
            //you can modify response
            ctx.Response.Headers["X-Powered-By"] = "Nancy";
        }

        public Response HandleThisError(NancyContext ctx, Exception ex)
        {
            return null;
        }
    }
}