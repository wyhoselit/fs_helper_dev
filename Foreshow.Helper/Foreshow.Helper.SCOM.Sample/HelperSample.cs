using System;

namespace Foreshow.Helper.SCOM.Sample
{
    internal class HelperSample
    {
        private static void Main(string[] args)
        {
            LoggingExtensions.Logging.Log.InitializeWith<LoggingExtensions.log4net.Log4NetLog>();

            DateTime startTime = DateTime.Now;
            "Start".Log().Info(() => "Starting..");

            "End".Log().Info(() => "@ {0}");
        }
    }
}