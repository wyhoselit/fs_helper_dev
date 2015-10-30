// --------------------------------------------------------------------------------------------------------------------
// <copyright file="StatusRepoTests.cs" company="">
//   
// </copyright>
// <summary>
//   The status repo tests.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Status.Repository.Tests
{
    #region

    using System;
    using System.Linq;
    using System.Reflection;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;
    using Foreshow.Helper.Repository.Model;
    using Foreshow.Helper.Status.Model;
    using Foreshow.Helper.Status.Repository;
    using Foreshow.Helper.Status.Repository.Helper;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    #endregion

    /// <summary>
    /// The status repo tests.
    /// </summary>
    [TestClass]
    public class StatusRepoTests
    {
        /// <summary>
        /// The _status repo.
        /// </summary>
        private IStatusRepository _statusRepo = new StatusRepository(GetStatusSetting());

        /// <summary>
        /// The get status setting.
        /// </summary>
        /// <returns>
        /// The <see cref="StatusServerConfiguration"/>.
        /// </returns>
        private static StatusServerConfiguration GetStatusSetting()
        {
            return new StatusServerConfiguration(
                @"D:\FET\CalculationProfile.xml", 
                new DbSetting { DataSource = ".", Database = "StatusActivityLoggerDev" });
        }

        /// <summary>
        /// The get data entry test exit id.
        /// </summary>
        [TestMethod]
        public void GetDataEntryTestExitId()
        {
            // _StatusRepo = new StatusRepository(GetStatusSetting());
            // _StatusRepo.ChangeDatabase();
            var test = _statusRepo.GetDataEntryById(92918);

            Console.WriteLine(
                "{0} = {1} @ {2} ", 
                test.ItemPath, 
                test.Value, 
                test.TimeStamp.Value.ToRelativeDateString());
        }

        /// <summary>
        /// The get data entries by path exit.
        /// </summary>
        [TestMethod]
        public void GetDataEntriesByPathExit()
        {
            _statusRepo = new StatusRepository(GetStatusSetting());

            // _StatusRepo.ChangeDatabase();
            var path = "Aggregation1.Value";
            var test = _statusRepo.GetDataEntriesByPath(path);
            Assert.AreNotEqual(0, test.Count);
            Console.WriteLine(test.Count);

            foreach (var dataEntry in test)
            {
                Console.WriteLine(
                    "{0} = {1} @ {2} ({3}) ", 
                    dataEntry.ItemPath, 
                    dataEntry.Value, 
                    dataEntry.TimeStamp.Value, 
                    dataEntry.TimeStamp.Value.ToRelativeDateString(false));
            }
        }

        /// <summary>
        /// The get data entries by path time exit.
        /// </summary>
        [TestMethod]
        public void GetDataEntriesByPathTimeExit()
        {
            _statusRepo = new StatusRepository(GetStatusSetting());

            // _StatusRepo.ChangeDatabase();
            var path = "Aggregation1.Value";
            var time = Convert.ToDateTime("08/03/2015 05:53");
            var test = _statusRepo.GetDataEntriesByPathTime(path, time);

            // Assert.AreNotEqual(0, test.Count);
            Console.WriteLine(test.Count);

            foreach (var dataEntry in test)
            {
                Console.WriteLine(
                    "{0} = {1} @ {2} ({3}) ", 
                    dataEntry.ItemPath, 
                    dataEntry.Value, 
                    dataEntry.TimeStamp.Value, 
                    time.Subtract(dataEntry.TimeStamp.Value).TotalMinutes);
            }
        }

        /// <summary>
        /// The data entry delete test.
        /// </summary>
        [TestMethod]
        public void DataEntryDeleteTest()
        {
            _statusRepo = new StatusRepository(GetStatusSetting());

            // _StatusRepo.ChangeDatabase();
            var path = "Aggregation1.Value";
            var time = Convert.ToDateTime("08/03/2015 05:52:05");
            Console.WriteLine("Time: " + time);
            var opState = _statusRepo.DataEntryDeleteByPathTime(path, time);
            Assert.AreEqual(true, opState.Status);
            Console.WriteLine(opState.Message);
        }

        /// <summary>
        /// The test calculation profile to xml.
        /// </summary>
        [TestMethod]
        public void TestCalculationProfileToXML()
        {
            // var profile = new ArrayOfProfileDefinition
            // {
            // ProfileDefinition = new ProfileDefinition
            // {
            // Name = "SPCPE.JRT002",
            // UpdateRate = 1000
            // }
            // };
            // profile.WriteXmlFile(
            // @"\TestProfile.xml");
        }

        /// <summary>
        /// The test to data entry item info.
        /// </summary>
        [TestMethod]
        public void TestToDataEntryItemInfo()
        {
            var dataEntryItemInfo = _statusRepo.StatusServerConfiguration.ProfileDefinitions.ToDataEntryItemInfo();

            Assert.AreNotEqual(0, dataEntryItemInfo.Count);
            Console.WriteLine(dataEntryItemInfo.Count);

            // foreach (var entryItemInfo in dataEntryItemInfo.Take(10))
            // {
            // Console.WriteLine(entryItemInfo.ToJson(JsonFormatting.Indented));
            // }
            Console.WriteLine("ItemPath, Profile, Method,Value,Node,Type");
            foreach (var entryItemInfo in dataEntryItemInfo)
            {
                Console.WriteLine(
                    "{0}, {1}, {2}, {3}, {4},{5}", 
                    entryItemInfo.ItemName, 
                    entryItemInfo.ProfileName, 
                    entryItemInfo.MethodName, 
                    entryItemInfo.DataValue, 
                    entryItemInfo.GetNodeId, 
                    entryItemInfo.GetDataType);
            }
        }

        /// <summary>
        /// The test to data entry item value simulation.
        /// </summary>
        [TestMethod]
        public void TestToDataEntryItemValueSimulation()
        {
            var filter = new DataEntryItemInfo { MethodName = "AddParams" };

            var dataEntryItemValues =
                _statusRepo.StatusServerConfiguration.ProfileDefinitions.SimulateDataEntryItemValues();

            Console.WriteLine(dataEntryItemValues.Count);

            foreach (var entryItemInfo in dataEntryItemValues.Take(10))
            {
                Console.WriteLine(entryItemInfo.ToJson(JsonFormatting.Indented));
            }
        }

        /// <summary>
        /// The test to data entry test.
        /// </summary>
        [TestMethod]
        public void TestToDataEntryTest()
        {
            var filter = new DataEntryItemInfo { MethodName = "AddParams" };
            var dataEntryValues = _statusRepo.StatusServerConfiguration.ProfileDefinitions.SimulateDataEntryItemValues();

            var dataEntryList = dataEntryValues.ToDataEntryList();

            Console.WriteLine(dataEntryList.Count);

            foreach (var entryItemInfo in dataEntryList.Take(10))
            {
                Console.WriteLine(entryItemInfo.ToJson(JsonFormatting.Indented));
            }
        }

        /// <summary>
        /// The test data entry insert test.
        /// </summary>
        [TestMethod]
        public void TestDataEntryInsertTest()
        {
            var filter = new DataEntryItemInfo { MethodName = "AddParams" };

            var dataEntryList =
                _statusRepo.StatusServerConfiguration.ProfileDefinitions.ToDataEntryItemInfo()
                    .Filter(filter)
                    .SimulateDataEntryItemValues()
                    .ToDataEntryList();

            Console.WriteLine(dataEntryList.Count);

            foreach (var entryItemInfo in dataEntryList.Take(10))
            {
                Console.WriteLine(entryItemInfo.ToJson(JsonFormatting.Indented));
            }

            var optStatus = _statusRepo.DataEntryInsert(dataEntryList);
            Assert.AreEqual(true, optStatus.Status);
        }

        /// <summary>
        /// The test to data entry item info filter.
        /// </summary>
        [TestMethod]
        public void TestToDataEntryItemInfoFilter()
        {
            var filter = new DataEntryItemInfo { MethodName = "AddParams" };

            var dataEntryItemInfo =
                _statusRepo.StatusServerConfiguration.ProfileDefinitions.ToDataEntryItemInfo().Filter(filter);

            Console.WriteLine(dataEntryItemInfo.Count);

            foreach (var entryItemInfo in dataEntryItemInfo.Take(10))
            {
                Console.WriteLine(entryItemInfo.ToJson(JsonFormatting.Indented));
            }
        }

        /// <summary>
        /// The test data entry item info filter all node id.
        /// </summary>
        [TestMethod]
        public void TestDataEntryItemInfoFilterAllNodeId()
        {
            var filter = new DataEntryItemInfo { MethodName = "AddParams" };

            var allNodeIds =
                _statusRepo.StatusServerConfiguration.ProfileDefinitions.ToDataEntryItemInfo()
                    .Filter(filter)
                    .GetAllNodeIds();

            Console.WriteLine(allNodeIds.Count);
            Console.WriteLine(allNodeIds.ToJson(JsonFormatting.Indented));

            // foreach (var nodeId in allNodeIds.Take(10))
            // {
            // Console.WriteLine(nodeId);
            // }
        }

        /// <summary>
        /// The test calculation profile to object.
        /// </summary>
        [TestMethod]
        public void TestCalculationProfileToObject()
        {
            Console.WriteLine(Assembly.GetExecutingAssembly().Location);
            Console.WriteLine(Assembly.GetExecutingAssembly().CodeBase);
            Console.WriteLine(Assembly.GetExecutingAssembly().Location.GetFolder());

            var config = GetStatusSetting();

            Console.WriteLine(config.ProfileDefinitions.ProfileDefinition.Count);

            foreach (var profileDefinition in config.ProfileDefinitions.ProfileDefinition)
            {
                Console.WriteLine(profileDefinition.Name);
                Console.WriteLine("DataItems: " + profileDefinition.DataItems.Count);
                foreach (var dataItemInfo in profileDefinition.DataItems)
                {
                    Console.WriteLine("ItemName: " + dataItemInfo.ItemName);
                    foreach (var parameterInfo in dataItemInfo.ParameterInfo)
                    {
                        Console.WriteLine("value:" + parameterInfo.Value);
                    }
                }
            }
        }
    }
}