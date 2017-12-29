using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using Foreshow.Helper.Model;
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
            var r = new OperationStatus();
            //r = await "http://localhost:55555/sdata/performance/topNPerfAnalysisView?servicename=empty".GetAsyncOperationStatus();
            //Console.WriteLine(r.ToJsonNullIgnore());

            //r = await "https://www.google.com.tw/search?q=test&oq=test".GetAsyncOperationStatus();
            //Console.WriteLine(r.ToJsonNullIgnore());
            r = await "https://d1.foreshow.com.tw/moea/20171116_Mainpage_Network.json".GetAsyncOperationStatus();
            Console.WriteLine(r.ToJson(JsonFormatting.Indented));

            r = await "https://jsonplaceholder.typicode.com/albums".GetAsyncOperationStatus();
            Console.WriteLine(r.ToJson());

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
