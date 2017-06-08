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

        //[TestMethod]
        //public void Json2DArrayTest()
        //{
        //    string jsonInput = @"
        //    {
        //        ""Car"": {
        //            ""Type"": [{
        //                ""sedan"": {
        //                    ""make"": ""honda"",
        //                    ""model"": ""civic""
        //                }
        //            },
        //            {
        //                ""coupe"": {
        //                    ""make"": ""ford"",
        //                    ""model"": ""escort""
        //                }
        //            }]
        //        }
        //    }";
        //    var dict = JsonConvert.DeserializeObject<Dictionary<string, string>>(jsonInput);
        //    Console.WriteLine(dict.ToJson());

        //}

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

             thisVal = jsonKeyValue["analysisValue"];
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

        [TestMethod()]
        public void ToJObjectTest()
        {
            var sample = @"[{""hostAlias"":""RD-SCOMMS"",""displayName"":""Z:"",""alertStringName"":""Logical Disk Free Space is low"",""owner"":"""",""resolutionState"":""0"",""resolutionStateDesc"":""New"",""resolvedBy"":"""",""repeatcount"":""0"",""alertState"":""20"",""alertStateColor"":""#fb0000"",""modificationtime"":""11/29/2016 10:24:19 AM"",""modificationtimeAge"":""6H+"",""timeAdded"":""11/29/2016 10:24:18 AM"",""timeAddedAge"":""6H+"",""timeRaised"":""11/29/2016 10:24:19 AM"",""timeRaisedAge"":""6H+"",""url"":""http://10.2.10.12/OperationsManager/?DisplayMode=Pivot&ViewType=AlertView&targetId=62aa0ef2-f492-cd22-5801-aee47c006252"",""healthState"":""20"",""healthStateColor"":""#fb0000"",""inmaintenance"":""False"",""inmaintenanceColor"":""#32CD32"",""isAvailable"":""True"",""isAvailableColor"":""#32CD32""},{""hostAlias"":""RD-SCOMMS"",""displayName"":""Z:"",""alertStringName"":""Logical Disk Free Space is low"",""owner"":"""",""resolutionState"":""0"",""resolutionStateDesc"":""New"",""resolvedBy"":"""",""repeatcount"":""0"",""alertState"":""20"",""alertStateColor"":""#fb0000"",""modificationtime"":""11/29/2016 10:19:18 AM"",""modificationtimeAge"":""6H+"",""timeAdded"":""11/29/2016 10:19:17 AM"",""timeAddedAge"":""6H+"",""timeRaised"":""11/29/2016 10:19:18 AM"",""timeRaisedAge"":""6H+"",""url"":""http://10.2.10.12/OperationsManager/?DisplayMode=Pivot&ViewType=AlertView&targetId=62aa0ef2-f492-cd22-5801-aee47c006252"",""healthState"":""20"",""healthStateColor"":""#fb0000"",""inmaintenance"":""False"",""inmaintenanceColor"":""#32CD32"",""isAvailable"":""True"",""isAvailableColor"":""#32CD32""},{""hostAlias"":""RD-SCOMMS"",""displayName"":""All Management Servers Resource Pool DB Watcher"",""alertStringName"":""Ops 資料庫可用空間不足"",""owner"":"""",""resolutionState"":""0"",""resolutionStateDesc"":""New"",""resolvedBy"":"""",""repeatcount"":""0"",""alertState"":""20"",""alertStateColor"":""#fb0000"",""modificationtime"":""11/29/2016 10:19:16 AM"",""modificationtimeAge"":""6H+"",""timeAdded"":""11/29/2016 10:19:15 AM"",""timeAddedAge"":""6H+"",""timeRaised"":""11/29/2016 10:19:16 AM"",""timeRaisedAge"":""6H+"",""url"":""http://10.2.10.12/OperationsManager/?DisplayMode=Pivot&ViewType=AlertView&targetId=5d94ae7f-2cf7-d607-0bf9-e93bf97c338d"",""healthState"":""20"",""healthStateColor"":""#fb0000"",""inmaintenance"":""False"",""inmaintenanceColor"":""#32CD32"",""isAvailable"":""True"",""isAvailableColor"":""#32CD32""},{""hostAlias"":""RD-SQL01"",""displayName"":""PRIMARY"",""alertStringName"":""MSSQL 2014: Filegroup is running out of space"",""owner"":"""",""resolutionState"":""0"",""resolutionStateDesc"":""New"",""resolvedBy"":"""",""repeatcount"":""0"",""alertState"":""20"",""alertStateColor"":""#fb0000"",""modificationtime"":""11/29/2016 10:14:00 AM"",""modificationtimeAge"":""6H+"",""timeAdded"":""11/29/2016 10:14:00 AM"",""timeAddedAge"":""6H+"",""timeRaised"":""11/29/2016 10:14:00 AM"",""timeRaisedAge"":""6H+"",""url"":""http://10.2.10.12/OperationsManager/?DisplayMode=Pivot&ViewType=AlertView&targetId=a3439767-2303-5814-21a4-e6491e02aa6e"",""healthState"":""20"",""healthStateColor"":""#fb0000"",""inmaintenance"":""False"",""inmaintenanceColor"":""#32CD32"",""isAvailable"":""True"",""isAvailableColor"":""#32CD32""},{""hostAlias"":""RD-SQL01"",""displayName"":""PRIMARY"",""alertStringName"":""MSSQL 2014: Filegroup is running out of space"",""owner"":"""",""resolutionState"":""0"",""resolutionStateDesc"":""New"",""resolvedBy"":"""",""repeatcount"":""0"",""alertState"":""20"",""alertStateColor"":""#fb0000"",""modificationtime"":""11/29/2016 10:14:00 AM"",""modificationtimeAge"":""6H+"",""timeAdded"":""11/29/2016 10:14:00 AM"",""timeAddedAge"":""6H+"",""timeRaised"":""11/29/2016 10:14:00 AM"",""timeRaisedAge"":""6H+"",""url"":""http://10.2.10.12/OperationsManager/?DisplayMode=Pivot&ViewType=AlertView&targetId=cb3a273b-4f1b-9d18-6bbc-0c197f2a20b4"",""healthState"":""20"",""healthStateColor"":""#fb0000"",""inmaintenance"":""False"",""inmaintenanceColor"":""#32CD32"",""isAvailable"":""True"",""isAvailableColor"":""#32CD32""},{""hostAlias"":""VM88N194"",""displayName"":""Microsoft Windows Server 2012 R2 Datacenter"",""alertStringName"":""Windows Memory Over Threshold"",""owner"":"""",""resolutionState"":""0"",""resolutionStateDesc"":""New"",""resolvedBy"":"""",""repeatcount"":""0"",""alertState"":""20"",""alertStateColor"":""#fb0000"",""modificationtime"":""5/25/2016 10:04:30 AM"",""modificationtimeAge"":""188D+"",""timeAdded"":""5/25/2016 10:04:30 AM"",""timeAddedAge"":""188D+"",""timeRaised"":""5/25/2016 10:03:21 AM"",""timeRaisedAge"":""188D+"",""url"":""http://tpserver/OperationsManager/?DisplayMode=Pivot&ViewType=AlertView&targetId=fce7b57b-d723-d775-594e-b0274f5266b9"",""healthState"":""20"",""healthStateColor"":""#fb0000"",""inmaintenance"":""False"",""inmaintenanceColor"":""#32CD32"",""isAvailable"":""True"",""isAvailableColor"":""#32CD32""},{""hostAlias"":""VM88N194"",""displayName"":""MSSQLSERVER"",""alertStringName"":""SQL DB Engine 2012 Page Life Expectancy is too low"",""owner"":"""",""resolutionState"":""0"",""resolutionStateDesc"":""New"",""resolvedBy"":"""",""repeatcount"":""0"",""alertState"":""20"",""alertStateColor"":""#fb0000"",""modificationtime"":""5/24/2016 7:03:31 PM"",""modificationtimeAge"":""188D+"",""timeAdded"":""5/24/2016 7:03:31 PM"",""timeAddedAge"":""188D+"",""timeRaised"":""5/24/2016 7:03:17 PM"",""timeRaisedAge"":""188D+"",""url"":""http://tpserver/OperationsManager/?DisplayMode=Pivot&ViewType=AlertView&targetId=d4725233-77b1-e165-e82c-fd051dae57fd"",""healthState"":""20"",""healthStateColor"":""#fb0000"",""inmaintenance"":""False"",""inmaintenanceColor"":""#32CD32"",""isAvailable"":""True"",""isAvailableColor"":""#32CD32""},{""hostAlias"":""VM88N194"",""displayName"":""Process"",""alertStringName"":""powershell.exe - Process instance count outside valid range"",""owner"":"""",""resolutionState"":""0"",""resolutionStateDesc"":""New"",""resolvedBy"":"""",""repeatcount"":""0"",""alertState"":""20"",""alertStateColor"":""#fb0000"",""modificationtime"":""5/10/2016 6:33:24 PM"",""modificationtimeAge"":""202D+"",""timeAdded"":""5/10/2016 6:33:24 PM"",""timeAddedAge"":""202D+"",""timeRaised"":""5/10/2016 6:33:23 PM"",""timeRaisedAge"":""202D+"",""url"":""http://tpserver/OperationsManager/?DisplayMode=Pivot&ViewType=AlertView&targetId=ce91ee93-6ecc-b298-b075-b74b0aa8d344"",""healthState"":""20"",""healthStateColor"":""#fb0000"",""inmaintenance"":""False"",""inmaintenanceColor"":""#32CD32"",""isAvailable"":""True"",""isAvailableColor"":""#32CD32""},{""hostAlias"":""PH88N151"",""displayName"":""Process"",""alertStringName"":""powershell.exe - Process instance count outside valid range"",""owner"":"""",""resolutionState"":""0"",""resolutionStateDesc"":""New"",""resolvedBy"":"""",""repeatcount"":""0"",""alertState"":""20"",""alertStateColor"":""#fb0000"",""modificationtime"":""5/10/2016 4:40:17 PM"",""modificationtimeAge"":""203D+"",""timeAdded"":""5/10/2016 4:40:17 PM"",""timeAddedAge"":""203D+"",""timeRaised"":""5/10/2016 4:40:17 PM"",""timeRaisedAge"":""203D+"",""url"":""http://tpserver/OperationsManager/?DisplayMode=Pivot&ViewType=AlertView&targetId=c703c923-d400-b59e-e0f8-023335e84cfc"",""healthState"":""20"",""healthStateColor"":""#fb0000"",""inmaintenance"":""False"",""inmaintenanceColor"":""#32CD32"",""isAvailable"":""True"",""isAvailableColor"":""#32CD32""},{""hostAlias"":""VM88N210"",""displayName"":""VM88N210.Force1.Local"",""alertStringName"":""Health Service Heartbeat Failure"",""owner"":"""",""resolutionState"":""0"",""resolutionStateDesc"":""New"",""resolvedBy"":"""",""repeatcount"":""0"",""alertState"":""20"",""alertStateColor"":""#fb0000"",""modificationtime"":""4/26/2016 9:40:32 AM"",""modificationtimeAge"":""217D+"",""timeAdded"":""4/26/2016 9:40:32 AM"",""timeAddedAge"":""217D+"",""timeRaised"":""4/26/2016 9:40:32 AM"",""timeRaisedAge"":""217D+"",""url"":""http://tpserver/OperationsManager/?DisplayMode=Pivot&ViewType=AlertView&targetId=c50dc8f0-d02a-735b-5030-731df8db7c65"",""healthState"":""20"",""healthStateColor"":""#fb0000"",""inmaintenance"":""False"",""inmaintenanceColor"":""#32CD32"",""isAvailable"":""True"",""isAvailableColor"":""#32CD32""}]";
            var jobject = sample.ToJObject();


        }

    }
}
