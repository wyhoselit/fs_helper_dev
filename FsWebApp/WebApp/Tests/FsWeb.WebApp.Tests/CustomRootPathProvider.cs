using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsWeb.WebApp.Tests
{
    using System.IO;

    using Moq;

    using Nancy;
    using Nancy.Responses;
    using Nancy.Testing;
    using Nancy.ViewEngines;

    public class CustomRootPathProvider : IRootPathProvider
    {
        //http://peterkeating.co.uk/tips-from-my-first-experience-with-nancy/
        public string GetRootPath()
        {
            return Path.GetDirectoryName(typeof(Nancy.Bootstrapper).Assembly.Location);
        }
        public class ModuleTestBase<TModule> where TModule : NancyModule
{
    protected ConfigurableBootstrapper Bootstrapper;
    protected Browser Browser;
    protected BrowserResponse Response;

    public ModuleTestBase()
    {
        Bootstrapper = new ConfigurableBootstrapper(with =>
        {
            with.Module<TModule>();
            with.Dependencies(
                Mock<>().Object,
                Mock<>().Object
            );
            with.NancyEngine<NancyEngine>();
            with.ViewFactory(AutoMoqer.GetMock<IViewFactory>().Object);
            with.RootPathProvider<CustomRootPathProvider>();
        });
    }

    protected void Get(string path, Action<BrowserContext> browserContext = null)
    {
        Browser = new Browser(Bootstrapper);
        Response = Browser.Get(path, browserContext);
    }

    protected void Post(string path, Action<BrowserContext> browserContext = null)
    {
        Browser = new Browser(Bootstrapper);
        Response = Browser.Post(path, browserContext);
    }

    public void SetView(string path, HtmlResponse htmlResponse)
    {
        AutoMoqer.GetMock<IViewFactory>().Setup(v => v.RenderView(path, It.IsAny<object>(), It.IsAny<ViewLocationContext>()))
                   .Returns(htmlResponse);
    }
    }
}
