using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
// Import log4net classes.
using Foreshow.Helper;
//using log4net;
//using log4net.Config;


namespace Log4net.Test
{
    class Program
    {
        //// Define a static logger variable so that it references the
        //// Logger instance named "MyApp".
        //private static readonly ILog _log = LogManager.GetLogger(typeof(Program));

        static void Main(string[] args)
        {
            Logger.WriteLog("Entering Application");

            //http://logging.apache.org/log4net/release/manual/configuration.html
        //https://social.msdn.microsoft.com/Forums/vstudio/en-US/7db558e7-ccc0-46f4-b74e-35bd633e014c/use-log4net-in-a-dll-project
            // Set up a simple configuration that logs on the console.
            //BasicConfigurator.Configure();
            
            //_log.Info("Entering application.");
            //_log.Info("Exiting application.");

            Logger.WriteLog("Exiting Application.");
        }
    }
}
