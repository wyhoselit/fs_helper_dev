namespace FsWeb.WebAppTests
{
    using Nancy;
    using Nancy.Testing;

    public class ModuleTestBase<TModule> where TModule: NancyModule
    {
        ////http://alexboyd.me/2014/03/nancyfx-ef-crud/
        /// 
        //http://peterkeating.co.uk/tips-from-my-first-experience-with-nancy/
        protected ConfigurableBootstrapper Bootstrapper;
        protected Browser Browser;
        protected BrowserResponse Response;

        public ModuleTestBase()
        {
            this.Bootstrapper = new ConfigurableBootstrapper(
                w =>
                    {
                        w.Module<TModule>();
                        //w.Dependencies(Mock<IDependancy>().Object, Mock<IAnotherDependancy>().Object);
                        w.NancyEngine<NancyEngine>();
                    }
            );
        }
    }
}
