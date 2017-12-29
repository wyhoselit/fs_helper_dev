using System;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using Foreshow.Helper.Repository.Entity;
using FsWeb.Repository;
using FsWeb.WebApp.Helpers;
using log4net;
using log4net.Config;
using Nancy;
using Nancy.Bootstrapper;
using Nancy.Conventions;
using Nancy.Diagnostics;
using Nancy.Json;
using Nancy.TinyIoc;

namespace fsWeb.WebApp.Core
{

    #region

    #endregion

    public class Bootstrapper : DefaultNancyBootstrapper
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private AmbientDbContextLocator _ambientDbContextLocator = new AmbientDbContextLocator();
        private DbContextScopeFactory _dbContextScopyFactory = new DbContextScopeFactory();
        // The bootstrapper enables you to reconfigure the composition of the framework,
        // by overriding the various methods and properties.
        // For more information https://github.com/NancyFx/Nancy/wiki/Bootstrapper

        //http://www.philliphaydon.com/category/nancyfx/
        //http://simoncropp.com/embeddingviewsasresourcesinnancyfx
        //http://colinmackay.scot/2013/05/02/configuring-the-nancy-to-use-views-in-a-separate-assembly/

        private IFsDashboardRepository _fsdbRepo;

        protected override IRootPathProvider RootPathProvider
        {
            get { return new ServiceRootPathProvider(); }
        }

        protected override DiagnosticsConfiguration DiagnosticsConfiguration
        {
            //  /_Nancy
            get { return new DiagnosticsConfiguration {Password = "97417849"}; }
        }

//#if DEBUG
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
//#endif

        protected override void ApplicationStartup(TinyIoCContainer container, IPipelines pipelines)
        {
            //https://kev7n.com/2016/05/03/make-the-nancy-framework-support-hot-plugging/
            var newModules = Modules.ToList();
            newModules.ForEach(x =>
                Logger.Debug($"Modules List: {x.ModuleType.FullName}")
                );
            var pluginsModules = NancyModuleHelper
                .GetModulesFromPlugins()
                .Where(w => newModules.All(m => m.ModuleType.FullName != w.ModuleType.FullName))
                .ToList();
            //.Except(newModules); 
            pluginsModules.ForEach(x =>
                Logger.Debug($"Plugins List: {x.ModuleType.FullName}")
                );

            newModules.AddRange(pluginsModules);

            RegisterModules(container, newModules);

            RegisterRequestContainerModules(container, pluginsModules);


            //https://github.com/OmniSharp/omnisharp-server/blob/master/OmniSharp/Bootstrapper.cs
            JsonSettings.MaxJsonLength = int.MaxValue;

            //fantastic example of logging incoming and outgoing web requests.
            pipelines.BeforeRequest += StopWatchStart;
            pipelines.AfterRequest += StopWatchStop;
            pipelines.BeforeRequest += LogRequest;
            pipelines.AfterRequest += LogResponse;
            pipelines.OnError.AddItemToEndOfPipeline(
                (ctx, ex) =>
                {
                    Logger.Error("Nancy Error", ex);
                    return null;
                });

            XmlConfigurator.Configure();
            pipelines.AfterRequest += ctx =>
            {
                //http://stackoverflow.com/questions/17232169/data-not-updating-on-ie-9-10-in-application-developed-using-angularjs
                if (!ctx.Response.Headers.ContainsKey("Cache-Control"))
                    ctx.Response.Headers.Add("Cache-Control", "no-store");
            };
            _fsdbRepo.StartUpdateCache();


            //StaticConfiguration.EnableRequestTracing = true;
            base.ApplicationStartup(container, pipelines);

            //https://github.com/creamdog/Nancy.Elmah
            //Elmahlogging.Enable(pipelines, "elmah");
            //Elmahlogging.Enable(pipelines, "elmah", new[] { "administrator" });
            //Elmahlogging.Enable(pipelines, "elmah", new string[0], new HttpStatusCode[] { HttpStatusCode.NotFound, HttpStatusCode.InsufficientStorage, });
        }

        public Response LogRequest(NancyContext ctx)
        {
            //Logger.Debug("************ Request ************");
            //Logger.DebugFormat("Request: {0} - {1}{2}",
            //    ctx.Request.Method, 
            //    ctx.Request.Path,
            //    (ctx.Request.Url != null && !ctx.Request.Url.Query.IsEmpty())? Uri.UnescapeDataString(ctx.Request.Url.Query) : "");

            //if (ctx.Request.Form != null)
            //    Logger.Debug("Form: " + ctx.Request.Form.ToJsonNullIgnore());
            //Logger.Debug("************ Headers ************");
            //Logger.Debug(ctx.Request.Headers.ToJsonNullIgnore());
            //Logger.Debug("************  Body ************");
            //using (var reader = new StreamReader(ctx.Request.Body))
            //{
            //    var content = reader.ReadToEnd();
            //    Logger.Debug(HttpUtility.UrlDecode(content));
            //}
            //ctx.Request.Body.Position = 0;
            return null;
        }

        private void LogResponse(NancyContext ctx)
        {
            //Logger.Debug("************  Response ************ ");


            ctx.Response.WithHeader("Access-Control-Allow-Origin", "*")
                .WithHeader("Access-Control-Allow-Methods", "POST,GET")
                .WithHeader("Access-Control-Allow-Headers", "Accept, Origin, Content-type");
            //var stream = new MemoryStream();

            //ctx.Response.Contents.Invoke(stream);

            //stream.Position = 0;
            //using (var reader = new StreamReader(stream))
            //{
            //    var content = reader.ReadToEnd();
            //    Logger.Debug(content.TruncString(200));
            //}
        }

        private void StopWatchStop(NancyContext ctx)
        {
            //if (ctx.Items.ContainsKey("stopwatch"))
            //{
            //    var stopWatch = (Stopwatch) ctx.Items["stopwatch"];
            //    stopWatch.Stop();
            //    Logger.DebugFormat("Request: {0}{1} [{2} ms]",
            //        ctx.Request.Path,
            //        (ctx.Request.Url != null && !ctx.Request.Url.Query.IsEmpty())
            //            ? Uri.UnescapeDataString(ctx.Request.Url.Query)
            //            : "",
            //        stopWatch.ElapsedMilliseconds
            //        );
            //}
            if (ctx.Items.ContainsKey("queryTimer"))
            {
                var queryTimer = (DateRange)ctx.Items["queryTimer"];
                queryTimer.End = DateTime.Now;
                var query = (ctx.Request.Url != null && !ctx.Request.Url.Query.IsEmpty())
                        ? Uri.UnescapeDataString(ctx.Request.Url.Query)
                        : "";

                Logger.Debug($"Request: {ctx.Request.Path}{query} <{queryTimer}>");
            }
        }

        private Response StopWatchStart(NancyContext ctx)
        {
            //var stopWatch = new Stopwatch();
            //ctx.Items["stopwatch"] = stopWatch;
            //stopWatch.Start();
            ctx.Items["queryTimer"] = DateRange.StartFrom(DateTime.Now);
            return null;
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

        protected override void ConfigureApplicationContainer(TinyIoCContainer container)
        {
            base.ConfigureApplicationContainer(container);


            var webAppRepo = new WebAppRepository(NancyConfigHelper.GetWebAppDbPath);
            _fsdbRepo = new FsDashboardRepository(webAppRepo);
            //_fsdbRepo.CleanCache();
            container.Register<IWebAppRepository>((c, p) => webAppRepo);
            container.Register((c, p) => _fsdbRepo);

            //var twmRepo = new TwmRepository();
            //container.Register<ITwmRepository>((c, p) => twmRepo);
            //http://www.philhack.com/wire-up-log4net-to-nancy/
            container.Register(typeof (ILog), (c, p) => LogManager.GetLogger(typeof (Bootstrapper)));
            //http://blog.nancyfx.org/if-youre-not-logging-youre-doing-it-all-wrong/

            NancyModuleHelper.GetPluginRegistrations()
                .ToList()
                .ForEach(x => { container.Register(x); }
                );
        }

        protected override void ConfigureConventions(NancyConventions nancyConventions)
        {
            base.ConfigureConventions(nancyConventions);

            //nancyConventions.StaticContentsConventions.Add(StaticContentConventionBuilder.AddDirectory("dist"));
            //nancyConventions.StaticContentsConventions.Add(StaticContentConventionBuilder.AddDirectory("Fonts"));
            //nancyConventions.StaticContentsConventions.Add(StaticContentConventionBuilder.AddDirectory("js"));
            //nancyConventions.StaticContentsConventions.Add(StaticContentConventionBuilder.AddDirectory("plugins"));

            nancyConventions.StaticContentsConventions.Add(
                StaticContentConventionBuilder.AddDirectory("/", @"wwwroot"));
            //nancyConventions.StaticContentsConventions.Add(
            //StaticContentConventionBuilder.AddDirectory("Font-Awesome", @"wwwroot/lib/Font-Awesome"));
            //nancyConventions.StaticContentsConventions.Add(
            //    StaticContentConventionBuilder.AddDirectory("ionicons", @"wwwroot/lib/ionicons"));
            //nancyConventions.StaticContentsConventions.Add(
            //    StaticContentConventionBuilder.AddDirectory("AdminLTE2", @"wwwroot/lib/AdminLTE"));

            //nancyConventions.StaticContentsConventions.Add(
            //    StaticContentConventionBuilder.AddDirectory("lib"));
            //nancyConventions.StaticContentsConventions.Add(
            //    StaticContentConventionBuilder.AddDirectory("Scripts"));
            //nancyConventions.StaticContentsConventions.Add(
            //    StaticContentConventionBuilder.AddDirectory("jsviews",@"jsViews"));
        }
    }
}