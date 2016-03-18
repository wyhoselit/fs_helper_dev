namespace FsHelper.SiteScope.RepositoryTests
{
    #region

    using System;

    using Foreshow.Helper;

    using FsHelper.SiteScope.Model;
    using FsHelper.SiteScope.RepositoryTests.SiteScopeDataApi;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    #endregion

    [TestClass]
    public class SiteScopeDirectTests
    {
        private string username = "Administrator";

        private string password = "Zaq12wsx";

        [TestMethod]
        public void GetTypeTest()
        {
            //http://www.serdarzeybek.com/2015/10/06/sitescope-api-example/

            var api = new SiteScopeExternalDataAPI();
            api.Url = "http://175.180.135.182:8080/SiteScope/services/APIDataAcquisitionImpl?wsdl";

            var type = api.getMonitorTypesWithMetricNames(true, username, password).GzipDecompressToString();;

            var monitory = type.ParseXML<performanceMonitors>();
            foreach (var performanceMonitorsMonitor in monitory.monitor)
            {
                //Console.WriteLine(performanceMonitorsMonitor.ToJson());
                Console.WriteLine(performanceMonitorsMonitor.ToJson());
            }
        }

        [TestMethod]
        public void GetDataTest()
        {
            //http://www.serdarzeybek.com/2015/10/06/sitescope-api-example/

            var api = new SiteScopeExternalDataAPI();
            api.Url = "http://175.180.135.182:8080/SiteScope/services/APIDataAcquisitionImpl?wsdl";
            //administrator
            //            [START_TIME,END_TIME,MONITOR_TYPE1#,#MONITOR_TYPE2,TARGET_SERVER1#,#TARGET_SERVER2,DATA_GRANULARITY]
            var startTime = DateTime.Now.AddHours(-9).DateTimeToUnixTimestamp() * 1000;
            var endTime = DateTime.Now.DateTimeToUnixTimestamp() * 1000;

            string[] query =
                {
                    startTime.ToString("#"), //starttime
                    endTime.ToString("#"), //end time
                    "", //monitor type
                    "", //monitor type 2
                    "", //target server 1
                    "", //target server 2
                    "" //data_granularity
                };
            Console.WriteLine(query.JoinFormat(",", ""));
            try
            {
                var data = api.getData(query, username, password).GzipDecompressToString();
                //Console.WriteLine(data);\
                var allData = data.ParseXML<performanceMonitors>();
                Console.WriteLine(
                    "{0},{1},{2}({3}),{4},{5},{6},{7}",
                    "Group name",
                    "Monitor Name",
                    "Monitor Target",
                    "IP",
                    "Monitor Type",
                    "Counter Name",
                    "Value",
                    "Time");
                foreach (var performanceMonitorsGroup in allData.group)
                {
                    //Console.WriteLine(performanceMonitorsGroup.name);

                    foreach (var performanceMonitorsGroupMonitor in performanceMonitorsGroup.monitor)
                    {
                        foreach (var performanceMonitorsMonitorCounter in performanceMonitorsGroupMonitor.counter)
                        {
                            Console.WriteLine(
                                "{0},{1},{2}({3}),{4},{5},{6},{7}",
                                performanceMonitorsGroup.name,
                                performanceMonitorsGroupMonitor.name,
                                performanceMonitorsGroupMonitor.target,
                                performanceMonitorsGroupMonitor.targetIP,
                                performanceMonitorsGroupMonitor.type,
                                performanceMonitorsMonitorCounter.name,
                                performanceMonitorsMonitorCounter.value,
                                (new DateTime(1970, 1, 1, 0, 0, 0, 0).ToUniversalTime()
                                    .AddMilliseconds(performanceMonitorsGroupMonitor.time)).ToString(
                                        "yyyy-M-dd HH:mm:ss"));
                        }
                    }
                }
            }
            catch (Exception exp)
            {
                Console.WriteLine(exp.Message);
                Console.WriteLine(exp.InnerException);
            }
        }
    }
}