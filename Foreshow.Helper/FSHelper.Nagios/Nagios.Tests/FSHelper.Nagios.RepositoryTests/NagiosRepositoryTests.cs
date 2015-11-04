using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FSHelper.Nagios.Model;
using FSHelper.Nagios.Repository;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace FSHelper.Nagios.Repository.Tests
{
    [TestClass()]
    public class NagiosRepositoryTests
    {
        [TestMethod()]
        public void GetServiceDataTest()
        {
            var nagiosConfig = new NagiosConfiguration(
                "localhost", "nagios", "nagios", "nagios"
                );
            var nagiosRepo = new NagiosRepository(nagiosConfig);

            var data = nagiosRepo.GetServiceData();

        }
    }
}
