using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Foreshow.Helper.Tests
{
    using Foreshow.Helper.Model;

    using Newtonsoft.Json.Linq;

    [TestClass()]
    public class JsonExtensionsTests
    {
        [TestMethod()]
        public void ParseJsonPropertiesTest()
        {
            string namePrefix = "";

            string jsonInput = @"
            {
                ""Car"": {
                    ""Type"": [{
                        ""sedan"": {
                            ""make"": ""honda"",
                            ""model"": ""civic""
                        }
                    },
                    {
                        ""coupe"": {
                            ""make"": ""ford"",
                            ""model"": ""escort""
                        }
                    }]
                }
            }";
            JObject jo = new JObject();

            // Parse json *OBJECT*
            jo = JObject.Parse(jsonInput);
            Dictionary<string, string> jsonKeyValues = new Dictionary<string, string>();

            string paramName = namePrefix;
            //jsonKeyValues.Add(paramName, jsonInput);
            jsonKeyValues.AddRange(
            jo.ParseJsonProperties(paramName)
                
                );
            foreach (var jsonKeyValue in jsonKeyValues)
            {
                Console.WriteLine(jsonKeyValue.Key);
            }

            //foreach (var jsonKeyValue in jsonKeyValues)
            //{
            //    Console.WriteLine("{0}: {1}",
            //        jsonKeyValue.Key,jsonKeyValue.Value);
            //}
        }

        [TestMethod()]
        public void ParseJsonPropertiesTest1()
        {
            var jsonKeyValue = (new OperationStatus()).ParseJsonProperties();
            foreach (var keyValue in jsonKeyValue)
            {
                Console.WriteLine(keyValue.Key);
            }
        }
    }
}
