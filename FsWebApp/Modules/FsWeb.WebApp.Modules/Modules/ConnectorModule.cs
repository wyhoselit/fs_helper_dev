using FsWeb.Models;
using FsWeb.Repository;
using FsWeb.Repository.Helpers;

namespace FsWeb.WebApp.Modules
{
    #region

    using System.Reflection;

    using log4net;

    using Nancy;

    #endregion

    [MenuItem(Action = "Users")]
    public class ConnectorModule : NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        
        public ConnectorModule()
            : base("/admin/connector")
        {
           
            Get["/"] = _ => { return View["index"]; };
        }
    }
}