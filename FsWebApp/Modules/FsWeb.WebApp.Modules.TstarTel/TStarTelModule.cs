using Nancy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using FsWeb.Repository;
using log4net;

namespace FsWeb.WebApp.Modules.TstarTel
{
    public class TStarTelModule : NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private static bool _menuAdded;
        static TStarTelModule()
        {
            _menuAdded = false;
        }

        public TStarTelModule(IWebAppRepository webAppRepo)
        {
            
        }
    }
}
