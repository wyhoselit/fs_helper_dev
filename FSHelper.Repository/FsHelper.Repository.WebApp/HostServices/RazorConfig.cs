using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsHelper.Repository.WebApp.Models
{
    using FsHelper.Repository.WebApp.Modules;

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
            yield return "FsHelper.Repository.Models";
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
            yield return "FsHelper.Repository.Models";
            yield return "Foreshow.Helper";
        }
    }
}
