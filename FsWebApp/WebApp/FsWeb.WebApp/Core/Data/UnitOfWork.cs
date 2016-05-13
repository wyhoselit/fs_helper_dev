using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using log4net;
using Nancy.Bootstrapper;

namespace fsWeb.WebApp.Core.Data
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
