using System;
using System.Collections.Generic;
using FSPSHelper.Helper;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FSPSHelper.Tests
{
    [TestClass]
    public class RestHelperGetTests
    {
        private readonly RestHelper _restHelper;

        public RestHelperGetTests()
        {
            _restHelper = new RestHelper("https://localhost:8443/api/v1");
            SetAuth();
        }

        [TestMethod]
        public void GetTypeTests()
        {

            var parameters = new Dictionary<string, object>();
            parameters.Add("showLinks", "true");
            parameters.Add("maxObjectCount", "1000");
            parameters.Add("maxDepth", "2");
            var type = _restHelper.Get("/type/RRCore/instances",parameters);


            //Console.WriteLine(type.data.ToString());
        }

        [TestMethod]
        public void GetUserTests()
        {
            var response = _restHelper.Get("/user/current");
            Console.WriteLine(response.TraceLog);
            if (response.Status)
            {
                Console.WriteLine(response.DynamicData.data.name.ToString());
            }
            else
            {
                Console.WriteLine(((object)response.Data).ToJson());
            }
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
                Console.WriteLine(response.Data.ToJson());
            }
            Assert.AreEqual(true, response.Status);
        }
    }
}