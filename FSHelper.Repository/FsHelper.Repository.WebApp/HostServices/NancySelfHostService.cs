using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsHelper.Repository.WebApp
{
    using System.Reflection;

    using Foreshow.Helper;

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
            _hostUrl = url;
        }
        public void Start()
        {
            try
            {
                _nancyHost = new NancyHost(new Uri(_hostUrl));
                _nancyHost.Start();
                Console.WriteLine("Nancy now listening - " + _hostUrl + ". Press ctrl-c to stop");
                Logger.Debug("Nancy now listening - " + _hostUrl);
            }
            catch (Exception exp)
            {
                Logger.Error("Nancy Start Error - " .Add(
                    _hostUrl,
                    exp.Message
                    ) ,exp);
            }
            
        }

        public void Stop()
        {
            try
            {
                _nancyHost.Stop();
                Console.WriteLine("Stopped. Good bye!");
                Logger.Debug("Nancy Stopped - " + _hostUrl);
            }
            catch (Exception exp)
            {
                Logger.Error("Nancy Stop Error - ".Add(
                    _hostUrl,
                    exp.Message
                    ), exp);
            }
            
        }
    }
}
