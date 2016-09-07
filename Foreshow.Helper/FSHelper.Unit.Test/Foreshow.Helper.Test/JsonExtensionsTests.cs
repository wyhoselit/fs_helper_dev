using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using Foreshow.Helper.Test;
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


        [TestMethod()]
        public void ParseArrayJsonPropertiesTest1()
        {
            var jsonKeyValue = SampleData().value.ParseObjectProperties();

            foreach (var keyValue in jsonKeyValue)
            {
                Console.WriteLine($" key: {keyValue.Key} = value: {keyValue.Value}");
            }
        }
        [TestMethod()]
        public void ParseArray1JsonPropertiesTest1()
        {
            var jsonKeyValue = SampleData().value.ParseObjectProperties();

            var thisVal = jsonKeyValue["topNArray_0"];

            Console.WriteLine(thisVal);

            if (thisVal.StartsWith("{"))
            {
                var obj = thisVal.ToJObject();
                var a = obj.Properties().Select(v => v.Value);
                Console.WriteLine(a.ToJson());

            }
        }

        [TestMethod()]
        public void To1DArrayTest()
        {
            var jsonKeyValue = SampleData().value.ParseObjectProperties();

            var thisVal = jsonKeyValue["topNArray_0"];
            Console.WriteLine(thisVal.To1DArray().ToJson());
        }

        public JsonStatusArray SampleData()
        {
            var sample = @"{
  ""displayName"": null,
  ""itemType"": null,
  ""mappingId"": 0,
  ""quality"": 0,
  ""timeStamp"": ""2016-09-07T10:00:19.5351054+08:00"",
  ""value"": {
    ""alertSummary"": {
      ""criticalCount"": 0,
      ""warningCount"": 0,
      ""informationCount"": 0,
      ""onLineCount"": 3,
      ""offLineCount"": 2,
      ""unKnownCount"": 0,
      ""totalCount"": 5,
      ""criticalPercent"": 0,
      ""warningPercent"": 0,
      ""informationPercent"": 0,
      ""onLinePercent"": 60,
      ""offLinePercent"": 40,
      ""unKnownPercent"": 0
    },
    ""title"": """",
    ""alertState"": 10,
    ""alertStateColor"": ""#DC143C"",
    ""maintenanceCount"": 0,
    ""totalCount"": 5,
    ""analysisValue"": {
      ""completeCase"": 5,
      ""sampleCount"": 5,
      ""min"": 10,
      ""max"": 50,
      ""avg"": 34,
      ""range"": 40,
      ""sum"": 170,
      ""mean"": 34,
      ""standardDeviation"": 19.6,
      ""median"": 50,
      ""firstQuartile"": 10,
      ""thirdQuartile"": 50,
      ""interQuartileRange"": 40,
      ""timeRange"": {
        ""start"": ""2016-05-17T18:24:02.2430000+08:00"",
        ""end"": ""2016-05-25T11:59:27.0000000+08:00""
      }
    },
    ""analysisValueColor"": {
      ""completeCase"": """",
      ""sampleCount"": """",
      ""avg"": """",
      ""firstQuartile"": """",
      ""interQuartileRange"": """",
      ""max"": """",
      ""mean"": """",
      ""median"": """",
      ""min"": """",
      ""range"": """",
      ""standardDeviation"": """",
      ""sum"": """",
      ""thirdQuartile"": """"
    },
    ""healthStateView"": [],
    ""performanceView"": [],
    ""topNArray"": [
      {
        ""hostAlias"": ""VM88N194"",
        ""host"": ""VM88N194.Force1.Local"",
        ""alertState"": ""10"",
        ""alertStateColor"": ""#DC143C"",
        ""isAvailable"": ""True"",
        ""isAvailableColor"": ""#32CD32"",
        ""inMaintenance"": ""False"",
        ""inMaintenanceColor"": ""#32CD32"",
        ""modificationTime"": ""5/25/2016 10:25:13 AM"",
        ""modificationTimeDisplay"": ""104D+"",
        ""updateTime"": ""9/7/2016 10:00:19 AM"",
        ""updateTimeDisplay"": ""9m+"",
        ""sourceConnector"": ""ScomRepo.10.2.10.20.OperationsManagerTp.dashboard"",
        ""displayname"": ""Process""
      },
      {
        ""hostAlias"": ""PH88N151"",
        ""host"": ""PH88N151.Force1.Local"",
        ""alertState"": ""10"",
        ""alertStateColor"": ""#DC143C"",
        ""isAvailable"": ""True"",
        ""isAvailableColor"": ""#32CD32"",
        ""inMaintenance"": ""False"",
        ""inMaintenanceColor"": ""#32CD32"",
        ""modificationTime"": ""5/17/2016 6:24:02 PM"",
        ""modificationTimeDisplay"": ""112D+"",
        ""updateTime"": ""9/7/2016 10:00:19 AM"",
        ""updateTimeDisplay"": ""9m+"",
        ""sourceConnector"": ""ScomRepo.10.2.10.20.OperationsManagerTp.dashboard"",
        ""displayname"": ""Process""
      },
      {
        ""hostAlias"": ""VM88N088"",
        ""host"": ""VM88N088"",
        ""alertState"": ""50"",
        ""alertStateColor"": ""#32CD32"",
        ""isAvailable"": ""True"",
        ""isAvailableColor"": ""#32CD32"",
        ""inMaintenance"": ""False"",
        ""inMaintenanceColor"": ""#32CD32"",
        ""modificationTime"": ""5/25/2016 11:59:27 AM"",
        ""modificationTimeDisplay"": ""104D+"",
        ""updateTime"": ""9/7/2016 10:00:18 AM"",
        ""updateTimeDisplay"": ""9m+"",
        ""sourceConnector"": ""NetIQRepo.10.2.10.20.QdbTp.dashboard"",
        ""displayname"": ""netiqms""
      },
      {
        ""hostAlias"": ""VM88N089"",
        ""host"": ""VM88N089"",
        ""alertState"": ""50"",
        ""alertStateColor"": ""#32CD32"",
        ""isAvailable"": ""True"",
        ""isAvailableColor"": ""#32CD32"",
        ""inMaintenance"": ""False"",
        ""inMaintenanceColor"": ""#32CD32"",
        ""modificationTime"": ""5/25/2016 11:59:24 AM"",
        ""modificationTimeDisplay"": ""104D+"",
        ""updateTime"": ""9/7/2016 10:00:18 AM"",
        ""updateTimeDisplay"": ""9m+"",
        ""sourceConnector"": ""NetIQRepo.10.2.10.20.QdbTp.dashboard"",
        ""displayname"": ""netiqms""
      },
      {
        ""hostAlias"": ""VM88N194"",
        ""host"": ""VM88N194.Force1.Local"",
        ""alertState"": ""50"",
        ""alertStateColor"": ""#32CD32"",
        ""isAvailable"": ""True"",
        ""isAvailableColor"": ""#32CD32"",
        ""inMaintenance"": ""False"",
        ""inMaintenanceColor"": ""#32CD32"",
        ""modificationTime"": ""5/25/2016 10:25:13 AM"",
        ""modificationTimeDisplay"": ""104D+"",
        ""updateTime"": ""9/7/2016 10:00:19 AM"",
        ""updateTimeDisplay"": ""9m+"",
        ""sourceConnector"": ""ScomRepo.10.2.10.20.OperationsManagerTp.dashboard"",
        ""displayname"": ""smss.exe""
      }
    ],
    ""alertAnalysisView"": [],
    ""lastModificationTime"": ""2016-05-25T11:59:27.0000000+08:00"",
    ""lastUpdateTime"": ""2016-09-07T10:00:19.5351054+08:00"",
    ""apiRequestConfig"": {
      ""title"": null,
      ""sort"": ""alertState,-modificationTime"",
      ""page"": 1,
      ""pageSize"": 50,
      ""numFormat"": ""0.0"",
      ""formula"": ""val"",
      ""lowValue"": null,
      ""middleValue"": null,
      ""highValue"": null,
      ""sampleCount"": null,
      ""replace"": [
        "".*Process:.""
      ],
      ""replaceSplit"": ""||"",
      ""fields"": [
        ""hostAlias"",
        ""host"",
        ""alertState"",
        ""alertStateColor"",
        ""isAvailable"",
        ""isAvailableColor"",
        ""inMaintenance"",
        ""inMaintenanceColor"",
        ""modificationTime"",
        ""modificationTimeDisplay"",
        ""updateTime"",
        ""updateTimeDisplay"",
        ""sourceConnector"",
        ""displayname""
      ],
      ""infoRange"": {
        ""min"": null,
        ""max"": 34,
        ""htmlColor"": ""#1E90FF""
      },
      ""warnRange"": {
        ""min"": 34,
        ""max"": 50,
        ""htmlColor"": ""#FF8C00""
      },
      ""criticalRange"": {
        ""min"": 50,
        ""max"": 50,
        ""htmlColor"": ""#C71585""
      },
      ""colorRanges"": [
        {
          ""min"": 50,
          ""max"": 50,
          ""htmlColor"": ""#C71585""
        },
        {
          ""min"": 34,
          ""max"": 50,
          ""htmlColor"": ""#FF8C00""
        },
        {
          ""min"": null,
          ""max"": 34,
          ""htmlColor"": ""#1E90FF""
        }
      ],
      ""infoColor"": ""#1E90FF"",
      ""warnColor"": ""#FF8C00"",
      ""criticalColor"": ""#C71585"",
      ""onLineColor"": ""#32CD32"",
      ""offLineColor"": ""#DC143C"",
      ""unkownColor"": ""#808080"",
      ""maColor"": ""#5F9EA0"",
      ""naColor"": ""#2F4F4F""
    }
  }
}";

            return sample.FromJson<JsonStatusArray>();
        }

    }
}
