using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.FET;
using Foreshow.Helper.FET.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Foreshow.Helper.FET.Tests
{

    [TestClass()]
    public class FetSocketTrapRepositoryTests
    {
        private static readonly LogFileConfiguration CONFIG = new LogFileConfiguration
        {
            LogFolder = @"SampleLog\FetSocketTrap",
            LogFileFilter = new List<string> { ".log" },
            Delimiter = ";",
            HasHeaderRecord = false,

        };

        /// <summary>
        ///     The _traffic repo we call in this class.
        /// </summary>
        private readonly FetSocketTrapRepository _fetSocketTrapRepo = new FetSocketTrapRepository(CONFIG);

        [TestCategory("SocketTrap.Repo.Test")]
        [TestMethod()]
        public void GetAllSocketTrapsTest()
        {
            FetSocketTraps socketTraps = _fetSocketTrapRepo.GetAllSocketTraps();

            Assert.AreNotEqual(0, socketTraps.Count);

        }
    }
}
