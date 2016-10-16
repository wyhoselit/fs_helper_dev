using Microsoft.VisualStudio.TestTools.UnitTesting;
using FsHelper.Twm.Repository;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsHelper.Twm.Repository.Model;

namespace FsHelper.Twm.Repository.Tests
{
    [TestClass()]
    public class TwmRepositoryTests
    {
        TwmRepository _repo = new TwmRepository();

        [TestInitialize]
        public void InitRepo()
        {
            if (File.Exists(_repo.TwmContactConfiguration.RepositoryDbPath))
            {
                File.Delete(_repo.TwmContactConfiguration.RepositoryDbPath);
            }
            Console.WriteLine("Repo Config:{0}", _repo.TwmContactConfiguration.ToJson());
        }



        [TestMethod()]
        public void SaveTwmApiSettingTest()
        {
            var newSetting = new TwmDcmsSetting()
            {
                DcmsUrl = "http://localhost/twmrepo.json"
            };
            var added = _repo.SaveDcmsSetting(newSetting);
            Assert.AreEqual(true, added.Status, added.ToJson());
            Console.WriteLine(_repo.GetAllDcmsSettings().ToJson());
        }

        [TestMethod()]
        public void SaveRepoConfigTest()
        {
            var repoConfig = _repo.GetRepoConfig();
            Console.WriteLine($"repoConfig: {repoConfig.ToJson()}");
            repoConfig["cacheMinute"] = "17";

            var saveRepo = _repo.SaveRepoConfig(repoConfig);

            Assert.AreEqual(true, saveRepo.Status, saveRepo.ToJson());

            Console.WriteLine("saveRepo: " + saveRepo.ToJson());
        }

        [TestMethod()]
        public void GetAllContactsTest()
        {
            var allContacts = _repo.GetAllContacts();

            Assert.AreNotEqual(0, allContacts.Count);

            foreach (var contact in allContacts)
            {
                Console.WriteLine(contact);
            }

            foreach (var allDcmsSetting in _repo.GetAllDcmsSettings())
            {
                Console.WriteLine(allDcmsSetting.ToJson());
            }
        }

        [TestMethod()]
        public void GetDcmsContactsTest()
        {
            var allSetting = _repo.GetAllDcmsSettings();

            foreach (var setting in allSetting)
            {
                var contact = _repo.GetDcmsContacts(setting);
                Console.WriteLine(contact.ToJson());
            }
        }

        [TestMethod()]
        public void GetContactViewTest()
        {
//            R910D4<R910D4>: Eric1Liu(09 ????????)
//VDGeorgeHsu(09 ????????))
//R910DCMS<R910DCMS>: Eric1Liu(09 ????????)
//VDGeorgeHsu(09 ????????))
//R910DCMS < R910DCMS:DCMS_WEB1 >: James4Lin(09 ????????)
//StacyLin(09 ????????))
//R910D4 < R910D4:TDCMS_WEB1 >: James4Lin(09 ????????)
//StacyLin(09 ????????))
//R910DCMS < R910DCMS:PPI >: PaulaYu(09 ????????)
//ClarkWang(09 ????????))
            Console.WriteLine();
        }
    }
}