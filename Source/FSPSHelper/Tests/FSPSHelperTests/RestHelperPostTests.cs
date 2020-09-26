using System;
using System.Collections.Generic;
using FSPSHelper.Helper;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;

namespace FSPSHelper.Tests
{
    [TestClass]
    public class RestHelperPostTests
    {
        private readonly RestHelper _restHelper;

        public RestHelperPostTests()
        {
            _restHelper = new RestHelper("https://localhost:8443/api/v1");
            SetAuth();
        }


        [TestMethod]
        public void RestHelperTestPost()
        { 
            var query = @"{
            ""queryText"": ""!TopologyObject"",
            ""caseSensitive"": false,
            ""params"": [
            {
                ""name"": ""name"",
                ""value"": ""dashboard_ % ""
            },
            {
                ""name"": ""type"",
                ""value"": ""host""
            }
            ],
            ""queryTopologyObjects"": false,
            ""requiresCoherentResults"": true,
            ""scopingTopologyObjectId"": null,
            ""transactionTimestampMillis"": null,
            ""timeRangeStartTime"": null,
            ""timeRangeEndTime"": null,
            ""timeRangeGranularity"": null,
            ""timeRangeMaxPoints"": null
        }";
            var path = "/topology/query?showLinks=true&maxObjectCount=500&maxDepth=1";
            var response = _restHelper.Post(path, null, null, query);
            Console.WriteLine(response.TraceLog);
            Assert.AreEqual(true, response.Status);
            
        }

        [TestMethod]
        public void PostGetMetricTest()
        {
            var test = "message";
            var json = JsonConvert.SerializeObject(test);
            Console.WriteLine($"{test} = [{json}]");
            test = "[{'t': 1},{'t':2}]";
            json = JsonConvert.SerializeObject(test);
            Console.WriteLine(json);

        }


        private void SetAuth()
        {
            //https://social.technet.microsoft.com/Forums/windows/en-US/fdffb1a4-3634-4463-b2cd-579c5a9420e5/how-to-define-a-dictionary-object-in-powershell?forum=winserverpowershell
            //$dict = @{ }
            //$dict.Add('FirstName', 'Grant')
            //This defines $dict as a hash table/ dictionary object.
            var parameters = new Dictionary<string, object>();
            parameters.Add("authToken", "00f66b8d698ae4:d8a97f4b28673712ed5b4449");

            var response = _restHelper.Post("/security/login", null, parameters);
            Console.WriteLine(response.TraceLog);
            if (response.Status)
            {
                var accessToken = response.DynamicData.data["access-token"].ToString();
                Console.WriteLine($"token: {accessToken}");
                _restHelper.SetKeyValToken("Access-Token", accessToken);
            }
            else
            {
                Console.WriteLine((response.Data).ToJson());
            }

        }
    }
}