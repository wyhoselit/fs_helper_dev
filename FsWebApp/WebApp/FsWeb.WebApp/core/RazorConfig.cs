using System.Collections.Generic;
using Nancy.ViewEngines.Razor;

namespace FsWeb.WebApp.Core
{
    public class RazorConfig : IRazorConfiguration
    {
        //https://github.com/NancyFx/Nancy/wiki/Razor-View-Engine
        public bool AutoIncludeModelNamespace
        {
            get { return true; }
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
            //https://github.com/NancyFx/Nancy/wiki/Razor-View-Engine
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
    }
}