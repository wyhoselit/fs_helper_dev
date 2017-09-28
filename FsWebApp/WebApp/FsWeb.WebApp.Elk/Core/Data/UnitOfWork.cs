using System;
using System.Reflection;
using log4net;
using Nancy.Bootstrapper;

namespace FsWeb.WebApp.Elk.Core.Data
{
    public static class UnitOfWork
    {

        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        
        public static void Enable(IPipelines pipelines)
        {
            if(pipelines == null)
            {
                Logger.Error("UnitOfWork Pipeline is null??");
                throw new ArgumentNullException("pipelines");
            }

            
        }
    }
}
