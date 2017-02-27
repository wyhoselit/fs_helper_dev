using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper.Execution;
using FsDashboard.Model.ViewModel;
using FsWeb.WebApp.Helpers.Extensions;
using log4net;
using Nancy;

namespace FsWeb.WebApp.Modules.Modules.sdata
{
    public class SDataDebugModule : NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public SDataDebugModule() : base("/sdata/debug")
        {
            //http://blog.jonathanchannon.com/2013/08/24/async-route-handling-with-nancy/
            //async(parameter, cancallationtoken)
            Get["delay", true] =
            Get["delay/{dsec:int}", true] = async (x, ct) =>
            {   
                var dsec = x.dsec;

                if(dsec == null)
                {
                    dsec = 10;
                }
                var message = $"Debug Delay: {dsec} sec ({DateTime.Now.ToString("HH:mm:ss")} - ";
                //Thread.Sleep((int)TimeSpan.FromSeconds(dsec).TotalMilliseconds);
                await Task.Delay(TimeSpan.FromSeconds(dsec));
                message += DateTime.Now.ToString("HH:mm:ss") + ")";
                var dataItem = new StatusDataItem();
                dataItem.Value =
                new { value = message };
            
                
                return Negotiate
                    .WithView("index")
                    .WithModel(dataItem)
                    .OrPartial(dataItem);
            };
        }
    }
}
