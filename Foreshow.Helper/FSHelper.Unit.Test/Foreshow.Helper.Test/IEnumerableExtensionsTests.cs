using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Foreshow.Helper.Tests
{
    using Newtonsoft.Json;

    [TestClass()]
    public class IEnumerableExtensionsTests
    {
        
        [TestMethod]
        public void TopNOneTo2DArrayWithFieldsTest()
        {
            var thisVal = @"
            {
                ""row"": ""1"",
                ""hostAlias"": ""RD-HV01"",
                ""host"": ""RD-HV01.FSRD.Foreshow"",
                ""displayname"": ""F:"",
                ""objectName"": ""LogicalDisk;Disk Reads/sec;F:"",
                ""fullname"": ""Microsoft.Windows.Server.6.2.LogicalDisk:RD-HV01.FSRD.Foreshow;F:"",
                ""alertStateColor"": ""#1E90FF"",
                ""healthStateColor"": ""#32CD32"",
                ""value"": ""10"",
                ""valueDisplay"": ""10.0"",
                ""valueColor"": ""#1E90FF"",
                ""valueTextColor"": ""#FFFFFF"",
                ""modificationTime"": ""9/4/2017 5:21:21 PM"",
                ""modificationTimeDisplay"": ""17:21 (2m+)"",
                ""updateTime"": ""9/4/2017 5:22:20 PM"",
                ""updateTimeDisplay"": ""17:22 (1m+)"",
                ""isMonitored"": ""True"",
                ""isMonitoredOpacity"": ""1"",
                ""isAvailable"": ""True"",
                ""isAvailableColor"": ""#32CD32"",
                ""inMaintenance"": ""False"",
                ""inMaintenanceColor"": ""#32CD32"",
                ""url"": ""http://10.2.10.12/OperationsManager/?DisplayMode=Pivot&ViewType=PerformanceView&PmoID=d93711bd-2505-7e74-e4d2-2fe1759005ae"",
                ""topgroup"": "";All Windows Computers;D_Infra_hyperv;D_Infra_VMM;D_NOC;D_NOC_Application;D_NOC_Server State Group-Windows Server Computer;D_TC20_OneDrive_Performance;Foreshow;FsDb_Infra_A_Server;FsDb_Infra_A_Service;FSDb_ServiceBoard;FSDBContact_Vincent(0912);fshc: scomms (5723) watcher computers group;FS-Hsinchu;Hyper-V MPE 2012 R2 Server Running Hyper-V 2012 R2 Windows Computer Group;Hyper-V MPE 2012 R2 Standalone servers with HyperV 2012 R2 Windows Computer Group;Operations Manager Agent Managed Computer Group;Windows Server 2012 Computer Group;Windows Server 2012 R2 Computer Group;Windows Server 2012 R2 Full Computer Group;Windows Server Computer Group;Windows Server Instances Group;"",
                ""monitorname"": ""Collection Rule for Disk Reads Per Second Windows Server 2012"",
                ""sourceConnector"": ""ScomRepo.10.2.10.26.OperationsManager.dashboard"",
                ""owner"": ""this is owner"",
                ""location"": ""@location"",
            }
        ";
            thisVal = $"[{thisVal}]";
            Console.WriteLine($"thisValue: {thisVal}");
            var parm = "fields=hostAlias,host,hostAlias+displayname,owner+location+host";
            var fields = new List<string>();
            fields.AddRange(parm.Replace("fields", "")
                                .Trim()
                                .Replace("=", "")
                                .Trim()
                                .Split(","));

            var toListObject = thisVal.FromJson<List<object>>()
                                .To2DArray(fields.ToArray());

            Console.WriteLine(toListObject.ToJson());

        }


        [TestMethod]
        public void TopNOneTo2DArrayTest()
        {
            var thisVal = @"
            {
                ""row"": ""1"",
                ""hostAlias"": ""RD-HV01"",
                ""host"": ""RD-HV01.FSRD.Foreshow"",
                ""displayname"": ""F:"",
                ""objectName"": ""LogicalDisk;Disk Reads/sec;F:"",
                ""fullname"": ""Microsoft.Windows.Server.6.2.LogicalDisk:RD-HV01.FSRD.Foreshow;F:"",
                ""alertStateColor"": ""#1E90FF"",
                ""healthStateColor"": ""#32CD32"",
                ""value"": ""10"",
                ""valueDisplay"": ""10.0"",
                ""valueColor"": ""#1E90FF"",
                ""valueTextColor"": ""#FFFFFF"",
                ""modificationTime"": ""9/4/2017 5:21:21 PM"",
                ""modificationTimeDisplay"": ""17:21 (2m+)"",
                ""updateTime"": ""9/4/2017 5:22:20 PM"",
                ""updateTimeDisplay"": ""17:22 (1m+)"",
                ""isMonitored"": ""True"",
                ""isMonitoredOpacity"": ""1"",
                ""isAvailable"": ""True"",
                ""isAvailableColor"": ""#32CD32"",
                ""inMaintenance"": ""False"",
                ""inMaintenanceColor"": ""#32CD32"",
                ""url"": ""http://10.2.10.12/OperationsManager/?DisplayMode=Pivot&ViewType=PerformanceView&PmoID=d93711bd-2505-7e74-e4d2-2fe1759005ae"",
                ""topgroup"": "";All Windows Computers;D_Infra_hyperv;D_Infra_VMM;D_NOC;D_NOC_Application;D_NOC_Server State Group-Windows Server Computer;D_TC20_OneDrive_Performance;Foreshow;FsDb_Infra_A_Server;FsDb_Infra_A_Service;FSDb_ServiceBoard;FSDBContact_Vincent(0912);fshc: scomms (5723) watcher computers group;FS-Hsinchu;Hyper-V MPE 2012 R2 Server Running Hyper-V 2012 R2 Windows Computer Group;Hyper-V MPE 2012 R2 Standalone servers with HyperV 2012 R2 Windows Computer Group;Operations Manager Agent Managed Computer Group;Windows Server 2012 Computer Group;Windows Server 2012 R2 Computer Group;Windows Server 2012 R2 Full Computer Group;Windows Server Computer Group;Windows Server Instances Group;"",
                ""monitorname"": ""Collection Rule for Disk Reads Per Second Windows Server 2012"",
                ""sourceConnector"": ""ScomRepo.10.2.10.26.OperationsManager.dashboard"",
                ""owner"": ""this is owner"",
                ""location"": ""@location"",
            }
        ";
            thisVal = $"[{thisVal}]";
            Console.WriteLine($"thisValue: {thisVal}");
            var toListObject = thisVal.FromJson<List<object>>()
                                .To2DArray();

            Console.WriteLine(toListObject.ToJson());

        }

        [TestMethod()]
        public void OneDArrayTo2DArrayTest()
        {
            var thisVal = @" {
            ""criticalCount"": 0,
            ""criticalColor"": """",
            ""warningCount"": 0,
            ""warningColor"": ""#32CD32"",
            ""informationCount"": 0,
            ""informationColor"": ""#32CD32"",
            ""onLineCount"": 7,
            ""onLineColor"": ""#32CD32"",
            ""offLineCount"": 0,
            ""offLineColor"": """",
            ""unKnownCount"": 0,
            ""unKnownColor"": """",
            ""totalCount"": 7,
            ""criticalPercent"": 0,
            ""criticalPercentColor"": """",
            ""notCriticalPercent"": 100,
            ""notCriticalPercentColor"": ""#32CD32"",
            ""warningPercent"": 0,
            ""warningPercentColor"": ""#32CD32"",
            ""informationPercent"": 0,
            ""informationPercentColor"": ""#32CD32"",
            ""onLinePercent"": 100,
            ""onLinePercentColor"": ""#32CD32"",
            ""offLinePercent"": 0,
            ""offLinePercentColor"": """",
            ""notOffLinePercent"": 100,
            ""unKnownPercent"": 0,
            ""unKnownPercentColor"": """"
        } ";


            //thisVal = @"{ ""criticalCount"": 0}";
            Console.WriteLine($"thisVal: {thisVal}");
            thisVal =  $"[{thisVal}]";
            Console.WriteLine($"[thisVal]: {thisVal}");
            var toListObject =  thisVal.FromJson<List<object>>()
                                .To2DArray();

            Console.WriteLine(toListObject.ToJson());
        }

        [TestMethod()]
        public void To2DArrayTest()
        {
            var lst = new List<List<string>>() { new List<string>() { "Alpha", "Beta", "Gamma" },
                                     new List<string>() { "One", "Two", "Three" },
                                     new List<string>() { "A" }
                                 };
            var newArray = lst.To2DArray();

            Console.WriteLine(newArray.ToJson());
        }

        [TestMethod()]
        public void To2DArrayAllPropertiesTest()
        {

            var lines = new List<Line>();
            lines.Add(new Line() { Id = 1, Name = "One", Age = 25 });
            lines.Add(new Line() { Id = 2, Name = "Two", Age = 35 });
            lines.Add(new Line() { Id = 3, Name = "Three", Age = 45 });

            Console.WriteLine(lines.ToJson());
            //var range = lines.To2DArray("id","age");
            var range = lines.To2DArray();
            Console.WriteLine(range.ToJson());

            //test the result
            //for (var i = 0; i < lines.Count; i++)
            //{
            //    for (var j = 0; j < 3; j++)//3 lambdas passed to function
            //    {
            //        Console.Write(range[i, j] + ",");
            //    }
            //    Console.WriteLine();
            //}
        }
        [TestMethod()]
        public void To2DArrayAllPropertiesNullTest()
        {

            var lines = new List<Line>();
            lines.Add(new Line() { Id = 1, Name = "One", Age = 25 });
            lines.Add(new Line() { Id = 2, Age = 35 });
            lines.Add(new Line() { Id = 3, Name = "Three" });

            Console.WriteLine(lines.ToJson());
            var range = lines.To2DArray();

            Console.WriteLine(range.ToJson());

            //test the result
            for (var i = 0; i < lines.Count; i++)
            {
                for (var j = 0; j < 3; j++)//3 lambdas passed to function
                {
                    Console.Write(range[i, j] + ",");
                }
                Console.WriteLine();
            }
        }
        [TestMethod()]
        public void To2DArrayFiledsSelectNullTest()
        {

            var lines = new List<Line>();
            lines.Add(new Line() { Id = 1, Name = "One", Age = 25 });
            lines.Add(new Line() { Id = 2, Age = 35 });
            lines.Add(new Line() { Id = 3, Name = "Three" });

            Console.WriteLine(lines.ToJson());
            var range = lines.To2DArray("Name", "Age");

            Console.WriteLine(range.ToJson());


            range = lines.To2DArray("Age", "Name");

            Console.WriteLine(range.ToJson());

        }

        [TestMethod()]
        public void To2DArrayFiledsSelectNaPropertyTest()
        {

            var lines = new List<Line>();
            lines.Add(new Line() { Id = 1, Name = "One", Age = 25 });
            lines.Add(new Line() { Id = 2, Age = 35 });
            lines.Add(new Line() { Id = 3, Name = "Three" });

            //Console.WriteLine(lines.ToJson());
            var range = lines.To2DArray("Name", "Ag");

            Console.WriteLine(range.ToJson());


        }


        [TestMethod()]
        public void DataShapedObjectAllPropertyTest()
        {

            var lines = new List<Line>();
            lines.Add(new Line() { Id = 1, Name = "One", Age = 25 });
            lines.Add(new Line() { Id = 2, Age = 35 });
            lines.Add(new Line() { Id = 3, Name = "Three" });

            //Console.WriteLine(lines.ToJson());
            var range = lines.DataShapedObject();

            var json = range.ToJson();
            Console.WriteLine(json);

        }
        [TestMethod()]
        public void DataShapedObjectSelectTest()
        {

            var lines = new List<Line>();
            lines.Add(new Line() { Id = 1, Name = "One", Age = 25 });
            lines.Add(new Line() { Id = 2, Age = 35 });
            lines.Add(new Line() { Id = 3, Name = "Three" });

            //Console.WriteLine(lines.ToJson());
            var range = lines.DataShapedObject("Name", "Age");

            Console.WriteLine(range.ToJson());

            range = lines.DataShapedObject("age", "name");

            Console.WriteLine(range.ToJson());

            range = lines.DataShapedObject("ag", "name");

            Console.WriteLine(range.ToJson());
        }

        [TestMethod()]
        public void To2DArrayStringFiledsAllPropertyTest()
        {

            var lines = new List<Line>();
            lines.Add(new Line() { Id = 1, Name = "One", Age = 25 });
            lines.Add(new Line() { Id = 2, Age = 35 });
            lines.Add(new Line() { Id = 3, Name = "Three" });

            //Console.WriteLine(lines.ToJson());
            var range = lines.To2DArrayString();

            var json = range.ToJson();
            Console.WriteLine(json);

            var twoDArray = JsonConvert.DeserializeObject<string[,]>(json);
            Console.WriteLine(twoDArray[1, 1]);

        }

        [TestMethod()]
        public void To2DArrayStringFiledsSelectNaPropertyTest()
        {

            var lines = new List<Line>();
            lines.Add(new Line() { Id = 1, Name = "One", Age = 25 });
            lines.Add(new Line() { Id = 2, Age = 35 });
            lines.Add(new Line() { Id = 3, Name = "Three" });

            //Console.WriteLine(lines.ToJson());
            var range = lines.To2DArrayString("Name", "Ag");

            Console.WriteLine(range.ToJson());


        }



        class Line
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public int Age { get; set; }
        }

        [TestMethod()]
        public void TransposeTest()
        {
            var lines = new List<Line>();
            lines.Add(new Line() { Id = 1, Name = "One", Age = 25 });
            lines.Add(new Line() { Id = 2, Age = 35 });
            lines.Add(new Line() { Id = 3, Name = "Three" });

            //var test =  lines.AsQueryable().Transpose();
            //Console.WriteLine(test.ToJson());
        }

        [TestMethod()]
        public void ApplySortTest()
        {
            var lines = new List<Line>();
            lines.Add(new Line() { Id = 1, Name = "One", Age = 25 });
            lines.Add(new Line() { Id = 2, Age = 35 });
            lines.Add(new Line() { Id = 3, Name = "Three" });
            Console.WriteLine(lines.ToJson());
           var linesort =  lines.ApplySort("age");
            Console.WriteLine(linesort.ToJson());
        }
    }
}
