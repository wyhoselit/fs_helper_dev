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

    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    [TestClass()]
    public class JsonExtensionsTests
    {

        [TestMethod]
        public void JsonMultiDArrayTest()
        {
            string[,] famousCouples = new string[,]
                                                      {
                                                        { "Adam", "Eve" },
                                                        { "Bonnie", "Clyde" },
                                                        { "Donald", "Daisy" },
                                                        { "Han", "Leia" }
                                                      };
            Console.WriteLine(famousCouples.ToJson());

            string json = JsonConvert.SerializeObject(famousCouples, Formatting.Indented);
            Console.WriteLine(json);
            // [
            //   ["Adam", "Eve"],
            //   ["Bonnie", "Clyde"],
            //   ["Donald", "Daisy"],
            //   ["Han", "Leia"]
            // ]

            string[,] deserialized = JsonConvert.DeserializeObject<string[,]>(json);

            Console.WriteLine(deserialized[3, 0] + ", " + deserialized[3, 1]);

        }

        [TestMethod]
        public void Json2DArrayTest()
        {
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
            var dict = JsonConvert.DeserializeObject<Dictionary<string, string>>(jsonInput);
            Console.WriteLine(dict.ToJson());

        }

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
            var jsonKeyValue = (new OperationStatus()).ParseObjectProperties();
            foreach (var keyValue in jsonKeyValue)
            {
                Console.WriteLine(keyValue.Key);
            }
        }
    }
}
