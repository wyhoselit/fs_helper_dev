#region

using System;
using Foreshow.Helper;
using Foreshow.Helper.Repository.Model;
using Foreshow.Helper.Status.Repository;
using Microsoft.VisualStudio.TestTools.UnitTesting;

#endregion

namespace Status.Repository.Tests
{
    [TestClass]
    public class StatusRepoTests
    {
        private IStatusRepository _StatusRepo;

        private static DbSetting GetDbSetting()
        {
            var dbSetting = new DbSetting();
            dbSetting.DataSource = ".";
            dbSetting.Database = "StatusActivityLoggerDev";
            dbSetting.IntegratedSecuity = true;
            return dbSetting;
        }

        [TestMethod]
        public void GetDataEntryTestExitId()
        {
            _StatusRepo = new StatusRepository(GetDbSetting());
//            _StatusRepo.ChangeDatabase();

            var test = _StatusRepo.GetDataEntryById(92918);

            Console.WriteLine("{0} = {1} @ {2} ",
                test.ItemPath
                , test.Value
                , test.TimeStamp.Value.ToRelativeDateString());
        }

        [TestMethod]
        public void GetDataEntriesByPathExit()
        {
            _StatusRepo = new StatusRepository(GetDbSetting());
            //            _StatusRepo.ChangeDatabase();
            var path = "Aggregation1.Value";
            var test = _StatusRepo.GetDataEntriesByPath(path);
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
    }
}