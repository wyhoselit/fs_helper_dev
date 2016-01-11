namespace FsHelper.Repository.WebApp
{
    #region

    using Nancy;
    using Nancy.Bootstrapper;
    using Nancy.Conventions;
    using Nancy.Diagnostics;
    using Nancy.TinyIoc;

    #endregion

    public class Bootstrapper : DefaultNancyBootstrapper
    {
        // The bootstrapper enables you to reconfigure the composition of the framework,
        // by overriding the various methods and properties.
        // For more information https://github.com/NancyFx/Nancy/wiki/Bootstrapper
       
        //http://www.philliphaydon.com/category/nancyfx/
        //http://simoncropp.com/embeddingviewsasresourcesinnancyfx
        //http://colinmackay.scot/2013/05/02/configuring-the-nancy-to-use-views-in-a-separate-assembly/

        
        protected override IRootPathProvider RootPathProvider
        {
            get
            {
                return new ServiceRootPathProvider();
            }
        }

        protected override DiagnosticsConfiguration DiagnosticsConfiguration
        {
            //  /_Nancy
            get
            {
                return new DiagnosticsConfiguration { Password = "97417849" };
            }
        }
        //Todo: cache all Data here. timer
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

        protected override void ConfigureConventions(NancyConventions nancyConventions)
        {
            base.ConfigureConventions(nancyConventions);
            //nancyConventions.StaticContentsConventions.Add(StaticContentConventionBuilder.AddDirectory("dist"));
            nancyConventions.StaticContentsConventions.Add(StaticContentConventionBuilder.AddDirectory("Fonts"));
            nancyConventions.StaticContentsConventions.Add(StaticContentConventionBuilder.AddDirectory("Scripts"));
            //nancyConventions.StaticContentsConventions.Add(StaticContentConventionBuilder.AddDirectory("js"));
            //nancyConventions.StaticContentsConventions.Add(StaticContentConventionBuilder.AddDirectory("plugins"));
            nancyConventions.StaticContentsConventions.Add(StaticContentConventionBuilder.AddDirectory("Font-Awesome", @"Content/Font-Awesome"));
            nancyConventions.StaticContentsConventions.Add(StaticContentConventionBuilder.AddDirectory("ionicons", @"Content/ionicons"));

            nancyConventions.StaticContentsConventions.Add(StaticContentConventionBuilder.AddDirectory("sbadmin2", @"Content/sbadmin2"));
            nancyConventions.StaticContentsConventions.Add(StaticContentConventionBuilder.AddDirectory("AdminLTE2", @"Content/AdminLTE2"));
        }

#if DEBUG
        protected override NancyInternalConfiguration InternalConfiguration
        {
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