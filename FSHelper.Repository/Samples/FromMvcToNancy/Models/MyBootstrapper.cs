using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FromMvcToNancy.Models
{
    using Nancy;
    using Nancy.Bootstrapper;
    using Nancy.TinyIoc;

    public class MyBootstrapper: DefaultNancyBootstrapper
    {
        protected override void ApplicationStartup(TinyIoCContainer container, IPipelines pipelines)
        {
            base.ApplicationStartup(container, pipelines);
            //I know. Freaking overrides and stuff. But actually most of this stuff is standard code. The only thing to notice here is this line:
            container.Register<WebApplicationService>().AsSingleton();
        }
    }
    
}