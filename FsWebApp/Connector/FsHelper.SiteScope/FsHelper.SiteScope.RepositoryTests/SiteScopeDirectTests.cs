using FsHelper.SiteScope.Model.Api;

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

            var monitory = type.ParseXML<PerformanceMonitors>();
            foreach (var performanceMonitorsMonitor in monitory.Monitors)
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
            api.Url = "http://10.2.0.15:8080/SiteScope/services/APIDataAcquisitionImpl?wsdl";
            //administrator
            //            [START_TIME,END_TIME,MONITOR_TYPE1#,#MONITOR_TYPE2,TARGET_SERVER1#,#TARGET_SERVER2,DATA_GRANULARITY]
            var startTime = DateTime.UtcNow.AddMinutes(-10).DateTimeToUnixTimestamp() * 1000;
            
            var endTime = DateTime.Now.AddDays(1).DateTimeToUnixTimestamp() * 1000;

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

            Console.WriteLine("StartTime,{0},{1},EndTime,{2},{3},CurrentTime,{4}",
                startTime,
                (startTime/1000).UnixTimestampToDateTime()
                                                .ToLocalDateTime().ToString("yyyy-M-dd HH:mm:ss"),
                endTime,
                (endTime / 1000).UnixTimestampToDateTime()
                                            .ToLocalDateTime().ToString("yyyy-M-dd HH:mm:ss"),
                (DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalMilliseconds
                );
            //Console.WriteLine(query.JoinFormat(",", ""));
            try
            {
                Console.WriteLine("DateTimeToUnixTimestamp" + DateTime.Now.DateTimeToUnixTimestamp());

                var data = api.getData(query, username, password).GzipDecompressToString();
                //Console.WriteLine(data);\
                var allData = data.ParseXML<PerformanceMonitors>();
                Console.WriteLine(
                    "{0},{1},{2}({3}),{4},{5},{6},{7},{8},{9},{10},{11}",
                    "Group name",
                    "Monitor Name",
                    "Monitor Target",
                    "IP",
                    "Monitor Type",
                    "Counter Name",
                    "Value",
                    "TimeValue",
                    "Time",
                    "Time+8",
                    "Current Time",
                    "Age");
                if(allData.Groups != null)
                {
                  
                    foreach (var performanceMonitorsGroup in allData.Groups)
                    {
                        //Console.WriteLine(performanceMonitorsGroup.name);

                        foreach (var performanceMonitorsGroupMonitor in performanceMonitorsGroup.Monitors)
                        {
                            foreach (var performanceMonitorsMonitorCounter in performanceMonitorsGroupMonitor.Counters)
                            {
                                Console.WriteLine(
                                    "{0},{1},{2}({3}),{4},{5},{6},{7},{8},{9},{10},{11}",
                                    performanceMonitorsGroup.Name,
                                    performanceMonitorsGroupMonitor.Name,
                                    performanceMonitorsGroupMonitor.Target,
                                    performanceMonitorsGroupMonitor.TargetIp,
                                    performanceMonitorsGroupMonitor.Type,
                                    performanceMonitorsMonitorCounter.Name,
                                    performanceMonitorsMonitorCounter.Value,
                                    performanceMonitorsGroupMonitor.Time,
                                    performanceMonitorsGroupMonitor.Time.UnixTimestampToDateTime()
                                                .ToString("yyyy-M-dd HH:mm:ss"),
                                    performanceMonitorsGroupMonitor.Time.UnixTimestampToDateTime()
                                    .AddHours(8)
                                                .ToString("yyyy-M-dd HH:mm:ss"),
                                    DateTime.Now.ToString("yyyy-M-dd HH:mm:ss"),
                                    (DateTime.UtcNow - performanceMonitorsGroupMonitor.Time.UnixTimestampToDateTime()).TotalMinutes
                                            );
                            }
                        }
                    }
                }
                else
                {
                    Console.WriteLine("No Data Return.");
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