using Nancy;

namespace FsHelper.Repository.WebApp
{
    using Nancy.Bootstrapper;
    using Nancy.Conventions;
    using Nancy.Diagnostics;
    using Nancy.TinyIoc;

    public class Bootstrapper : DefaultNancyBootstrapper
    {
        // The bootstrapper enables you to reconfigure the composition of the framework,
        // by overriding the various methods and properties.
        // For more information https://github.com/NancyFx/Nancy/wiki/Bootstrapper
    
        //Todo: cache all Data here. timer
        protected override IRootPathProvider RootPathProvider
        {
            get
            {
                return new ServiceRootPathProvider();
            }
        }
        protected override DiagnosticsConfiguration DiagnosticsConfiguration
        {
            //http://w7dev2013:55555/_Nancy
            get { return new DiagnosticsConfiguration { Password = "97417849" }; }
        }

        protected override void ApplicationStartup(TinyIoCContainer container, IPipelines pipelines)
        {
            StaticConfiguration.EnableRequestTracing = true;
        }

        protected override void RequestStartup(TinyIoCContainer container, IPipelines pipelines, NancyContext context)
        {
            //var formsAuthConfiguration = new FormsAuthenticationConfiguration()
            //{
            //    RedirectUrl = "~/signin",
            //    UserMapper = requestContainer.Resolve<IUserMapper>(),
            //    CryptographyConfiguration = CustomCryptographyConfiguration.Default
            //};

            //FormsAuthentication.Enable(pipelines, formsAuthConfiguration);

            base.RequestStartup(container, pipelines, context);
        }

        protected override void ConfigureConventions
            (Nancy.Conventions.NancyConventions nancyConventions)
        {
            base.ConfigureConventions(nancyConventions);
            nancyConventions.StaticContentsConventions.Add(StaticContentConventionBuilder.AddDirectory("Scripts"));
            nancyConventions.StaticContentsConventions.Add(StaticContentConventionBuilder.AddDirectory("Fonts"));
            
        }

#if DEBUG
        protected override NancyInternalConfiguration InternalConfiguration {
            get
            {
                StaticConfiguration.DisableErrorTraces = false;
                StaticConfiguration.Caching.EnableRuntimeViewUpdates = true;
                StaticConfiguration.Caching.EnableRuntimeViewDiscovery = true;
                return base.InternalConfiguration;
            } 
        }
#endif

    }
}