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

namespace Status.Repository.Tests
{
    [TestClass]
    public class StatusRepoTests
    {
        private IStatusRepository _statusRepo = new StatusRepository(GetStatusSetting());

        private static StatusServerConfiguration GetStatusSetting()
        {
            return new StatusServerConfiguration(
                @"CalculationProfile.xml",
                new DbSetting
                {
                    DataSource = ".",
                    Database = ""
                }
                );
        }

        [TestMethod]
        public void GetDataEntryTestExitId()
        {
//            _StatusRepo = new StatusRepository(GetStatusSetting());
//            _StatusRepo.ChangeDatabase();

            var test = _statusRepo.GetDataEntryById(92918);

            Console.WriteLine("{0} = {1} @ {2} ",
                test.ItemPath
                , test.Value
                , test.TimeStamp.Value.ToRelativeDateString());
        }

        [TestMethod]
        public void GetDataEntriesByPathExit()
        {
            _statusRepo = new StatusRepository(GetStatusSetting());
            //            _StatusRepo.ChangeDatabase();
            var path = "Aggregation1.Value";
            var test = _statusRepo.GetDataEntriesByPath(path);
            Assert.AreNotEqual(0, test.Count);
            Console.WriteLine(test.Count);

            foreach (var dataEntry in test)
            {
                Console.WriteLine("{0} = {1} @ {2} ",
                    dataEntry.ItemPath
                    , dataEntry.Value
                    , dataEntry.TimeStamp.Value.ToRelativeDateString(false));
            }
        }

        [TestMethod]
        public void TestCalculationProfileToXML()
        {
//            var profile = new ArrayOfProfileDefinition
//            {
//                ProfileDefinition = new ProfileDefinition
//                {
//                    Name = "SPCPE.JRT002",
//                    UpdateRate = 1000
//                }
//            };
//
//
//            profile.WriteXmlFile(
//                @"\TestProfile.xml");
        }

        [TestMethod]
        public void TestToDataEntryItemInfo()
        {
            var dataEntryItemInfo =  _statusRepo.StatusServerConfiguration.ProfileDefinitions.ToDataEntryItemInfo();

            Console.WriteLine(dataEntryItemInfo.Count);

            foreach (var entryItemInfo in dataEntryItemInfo.Take(10))
            {
                Console.WriteLine(entryItemInfo.ToJson(JsonFormatting.Indented));
            }
        }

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