using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Foreshow.Helper.Tests
{
    [TestClass()]
    public class HttpClientExtensionsTests
    {
        [TestMethod()]
        public async Task GetAsyncTest()
        {
            var r = await "http://localhost:55555/api/config/nagios/1".GetAsync();
            Console.WriteLine(r);
            r = await "http://localhost:55555/api/config/nagios?q=test".GetAsync();
            Console.WriteLine(r);
            r = await "http://localhost:55555/api/config".GetAsync();
            Console.WriteLine(r);
            r = await "http://localhost:55555/api".GetAsync();
            Console.WriteLine(r);
        }

        [TestMethod()]
        public async Task GetAsyncOperationStatusTest()
        {
            var r = await "http://localhost:55555/sdata/performance/topNPerfAnalysisView?servicename=empty".GetAsyncOperationStatus();
            Console.WriteLine(r.ToJsonNullIgnore());


             r = await "http://localhost:55555/api/config/nagios/1".GetAsyncOperationStatus();
            Console.WriteLine(r.ToJsonNullIgnore());
            r = await "http://localhost:55555/api/config/nagios?q=test".GetAsyncOperationStatus();
            Console.WriteLine(r.ToJsonNullIgnore());
            r = await "http://localhost:55555/api/config".GetAsyncOperationStatus();
            Console.WriteLine(r.ToJsonNullIgnore());
            r = await "http://localhost:55555/api".GetAsyncOperationStatus();
            Console.WriteLine(r.ToJsonNullIgnore());
        }
    }
}
