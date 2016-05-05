namespace FsWeb.WebApp.HostServices
{
    using System;
    using System.Collections.Generic;
    using System.Reflection;

    using Nancy.ViewEngines.Razor;

    public class RazorConfig : IRazorConfiguration
    {
        //https://github.com/NancyFx/Nancy/wiki/Razor-View-Engine
        public bool AutoIncludeModelNamespace
        {
            get
            {
                return true;
            }
        }

        public IEnumerable<string> GetAssemblyNames()
        {

            yield return "FsWeb.Models";
            yield return "Foreshow.Helper.Model";
            yield return "Foreshow.Helper";
        }

        public IEnumerable<string> GetDefaultNamespaces()
        {
            //http://stackoverflow.com/questions/15199555/razor-compilation-error-using-nancyfx
            yield return "Nancy.Validation";
            yield return "System.Globalization";
            yield return "System.Collections.Generic";
            yield return "System.Linq";
            yield return "FsWeb.Models";
            yield return "Foreshow.Helper";
            //yield return "System.Web.Helpers";
            //yield return "System.Web.Mvc";
            //yield return "System.Web.Mvc.Ajax";
            //yield return "System.Web.Mvc.Html";
            //yield return "System.Web.Routing";
            //yield return "System.Web.WebPages";

        }
        /// <summary>
        /// Configures the container using AutoRegister followed by registration
        /// of default INancyModuleCatalog and IRouteResolver.
        /// </summary>
        /// <param name="container">Container instance</param>
        //protected override void ConfigureApplicationContainer(TinyIoCContainer container)
        //{
        //    AutoRegister(container, this.AutoRegisterIgnoredAssemblies);
        //    container.Register(_router);
        //}

        /// <summary>
        /// Gets the assemblies to ignore when autoregistering the application container
        /// Return true from the delegate to ignore that particular assembly, returning true
        /// does not mean the assembly *will* be included, a false from another delegate will
        /// take precedence.
        /// </summary>
        //protected virtual IEnumerable<Func<Assembly, bool>> AutoRegisterIgnoredAssemblies
        //{
        //    //https://github.com/mmbot/mmbot/blob/master/MMBot.Router.Nancy/Bootstrapper.cs
        //    get { return DefaultAutoRegisterIgnoredAssemblies; }
        //}

        //public static IEnumerable<Func<Assembly, bool>> DefaultAutoRegisterIgnoredAssemblies = new Func<Assembly, bool>[]
        //    {
                
        //        asm => asm.FullName.StartsWith("FsWeb.", StringComparison.InvariantCulture),
        //        asm => asm.FullName.StartsWith("Foreshow.", StringComparison.InvariantCulture),
        //        asm => asm.FullName.StartsWith("Microsoft.", StringComparison.InvariantCulture),
        //        asm => asm.FullName.StartsWith("System.", StringComparison.InvariantCulture),
        //        asm => asm.FullName.StartsWith("System,", StringComparison.InvariantCulture),
        //        asm => asm.FullName.StartsWith("CR_ExtUnitTest", StringComparison.InvariantCulture),
        //        asm => asm.FullName.StartsWith("mscorlib,", StringComparison.InvariantCulture),
        //        asm => asm.FullName.StartsWith("CR_VSTest", StringComparison.InvariantCulture),
        //        asm => asm.FullName.StartsWith("DevExpress.CodeRush", StringComparison.InvariantCulture),
        //        asm => asm.FullName.StartsWith("IronPython", StringComparison.InvariantCulture),
        //        asm => asm.FullName.StartsWith("IronRuby", StringComparison.InvariantCulture),
        //        asm => asm.FullName.StartsWith("xunit", StringComparison.InvariantCulture),
        //        asm => asm.FullName.StartsWith("Nancy.Testing", StringComparison.InvariantCulture),
        //        asm => asm.FullName.StartsWith("MonoDevelop.NUnit", StringComparison.InvariantCulture),
        //        asm => asm.FullName.StartsWith("SMDiagnostics", StringComparison.InvariantCulture),
        //        asm => asm.FullName.StartsWith("CppCodeProvider", StringComparison.InvariantCulture),
        //        asm => asm.FullName.StartsWith("WebDev.WebHost40", StringComparison.InvariantCulture),
        //    };
        /// <summary>
        /// Executes auto registation with the given container.
        /// </summary>
        /// <param name="container">Container instance</param>
        //private static void AutoRegister(TinyIoCContainer container, IEnumerable<Func<Assembly, bool>> ignoredAssemblies)
        //{
        //    var assembly = typeof(NancyEngine).Assembly;

        //    container.AutoRegister(AppDomain.CurrentDomain.GetAssemblies().Where(a => !ignoredAssemblies.Any(ia => ia(a))), DuplicateImplementationActions.RegisterMultiple, t => t.Assembly != assembly);
        //}
    }
}
