using Microsoft.VisualStudio.TestTools.UnitTesting;
using Foreshow.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Foreshow.Helper.Model;

namespace Foreshow.Helper.Tests
{
    [TestClass()]
    public class InMemoryCacheTests
    {
        static readonly ICache _cacheData = new InMemoryCache(MethodBase.GetCurrentMethod().Name);

        [TestMethod()]
        public async Task GetAsyncTest()
        {
            //var test = await
            //      _cacheData.GetAsync(
            //          async () =>
            //          {
            //              return await "http://localhost:55555/sdata/performance/topNPerfAnalysisView?servicename=empty".GetAsyncOperationStatus(new CancellationToken());

            //          },
            //          "Test",
            //          TimeSpan.FromMinutes(1),
            //          new CancellationToken()
            //          );
            //Console.WriteLine($"Return : {test}");
        }

        [TestMethod()]
        public void GetCacheKeyTest()
        {
            Func<Task<OperationStatus>> taskOperaiton = () => { return null; };
            Console.WriteLine(taskOperaiton.GetType().FullName);

            Console.WriteLine(taskOperaiton.GetType().Name);

            Console.WriteLine(taskOperaiton.GetType().Namespace);

            Console.WriteLine(taskOperaiton.GetType().AssemblyQualifiedName);
            Console.WriteLine("return type: " + taskOperaiton.Method.ReturnType);

        }

        [TestMethod()]
        public void GetOrUpdateRuntimeDataTest()
        {
            var optStatus = _cacheData.GetOrUpdateRuntimeData(() =>
            {
                return new OperationStatus()
                {
                    Message = $"GetOrUpdate: {DateTime.Now}"
                };
            }, "operation");

            Console.WriteLine($"Add GetOrUpdate: {optStatus.ToJson(JsonFormatting.Indented)}");

            var optGet = _cacheData.GetRuntimeData<OperationStatus>("operation");
            Console.WriteLine($"Get: {optGet.ToJson(JsonFormatting.Indented)}");

            optStatus = _cacheData.GetOrSetRuntimeData(() =>
            {
                return new OperationStatus()
                {
                    Message = $"GetOrSetRuntimeData: {DateTime.Now}"
                };
            }, "operation");
            Console.WriteLine($"Add GetOrSetRuntimeData: {optStatus.ToJson(JsonFormatting.Indented)}");

            optGet = _cacheData.GetRuntimeData<OperationStatus>("operation");
            Console.WriteLine($"Add new: {optGet.ToJson(JsonFormatting.Indented)}");

            optStatus = _cacheData.GetOrUpdateRuntimeData(() =>
            {
                return new OperationStatus()
                {
                    Message = $"GetOrUpdate2: {DateTime.Now}"
                };
            }, "operation");
            Console.WriteLine($"Add GetOrUpdate2: {optStatus.ToJson(JsonFormatting.Indented)}");

            optGet = _cacheData.GetRuntimeData<OperationStatus>("operation");
            Console.WriteLine($"Add new: {optGet.ToJson(JsonFormatting.Indented)}");
        }
    }
}