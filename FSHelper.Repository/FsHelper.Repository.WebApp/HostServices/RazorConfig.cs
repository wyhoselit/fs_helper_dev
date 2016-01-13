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
            
            yield return "Foreshow.Helper";
            yield return "FsHelper.Repository.Models";
        }

        public IEnumerable<string> GetDefaultNamespaces()
        {
            //http://stackoverflow.com/questions/15199555/razor-compilation-error-using-nancyfx

            yield return "FsHelper.Repository.Models";
            yield return "FsHelper.Repository.WebApp.ViewModels";
        }
    }
}
