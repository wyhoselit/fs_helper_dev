using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FsHelper.Twm.Repository;
using Nancy;
using Nancy.TinyIoc;

namespace FsWeb.WebApp.Modules.Twm.Core
{
    public class Bootstrapper : DefaultNancyBootstrapper
    {
        protected override void ConfigureApplicationContainer(TinyIoCContainer container)
        {
            base.ConfigureApplicationContainer(container);
            var twmpRepo = new TwmRepository();
            container.Register((c, p) => twmpRepo);
        }
    }
}
