using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsHelper.Repository.WebApp
{
    using System.Reflection;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    using log4net;

    using Nancy.Hosting.Self;
    //http://blog.amosti.net/self-hosted-http-service-in-c-with-nancy-and-topshelf/
    //Install-Package Nancy.Hosting.Self 
    //Install-Package Topshelf 
    //Install-Package Topshelf.Linux
    //Install-Package Topshelf.Log4Net;

    public class NancySelfHostService
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private NancyHost _nancyHost;

        private string _hostUrl;

        public NancySelfHostService(string url)
        {
            Logger.Debug("NancySelf: "+ url);
            _hostUrl = url;
        }
        public OperationStatus Start()
        {
        //http://blog.amosti.net/self-hosted-http-service-in-c-with-nancy-and-topshelf/
            var optStatus = new OperationStatus{Status = true};
            
            try
            {
                _nancyHost = new NancyHost(new Uri(_hostUrl));
                _nancyHost.Start();
                
                Console.WriteLine("Nancy now listening - " + _hostUrl + ". Press ctrl-c to stop");
                Logger.Debug("Nancy now listening - " + _hostUrl);
            }
            catch (Exception exp)
            {
                var errorMsg = "Nancy Start Error - ".Add(
                    _hostUrl,
                    exp.Message);

                Logger.Error(errorMsg, exp);
                return OperationStatus.CreateFromException(errorMsg,exp);
            }
            return optStatus;
        }

        public OperationStatus Stop()
        {
            var optStatus = new OperationStatus { Status = true };

            try
            {
                
                _nancyHost.Stop();
                Console.WriteLine("Stopped. Good bye!");
                Logger.Debug("Nancy Stopped - " + _hostUrl);
            }
            catch (Exception exp)
            {
                var errorMsg = "Nancy Stop Error - ".Add(_hostUrl, exp.Message);
                Logger.Error(errorMsg, exp);
                return OperationStatus.CreateFromException(errorMsg, exp);
            }
            return optStatus;
        }
    }
}
