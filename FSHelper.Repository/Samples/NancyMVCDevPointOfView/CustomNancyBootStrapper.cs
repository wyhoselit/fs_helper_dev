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
        protected override void ApplicationStartup(TinyIoCContainer container, IPipelines pipelines)
        {
             //Session
            //According to my limited research there is only one built in session mechanism in Nancy. It uses browser cookie instead of server memory (good decision in my opinion). By default it is not enabled. To enable it, the default Nancy bootstrapper needs to be overridden.

            base.ApplicationStartup(container, pipelines);
            CookieBasedSessions.Enable(pipelines); //this is the line
        }
    }
}