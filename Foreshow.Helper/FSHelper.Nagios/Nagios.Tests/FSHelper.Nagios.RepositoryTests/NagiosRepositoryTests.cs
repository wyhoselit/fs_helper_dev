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
        public NagiosConfiguration GetNagiosConfig
        {
           get
            {
                return new NagiosConfiguration(
                "localhost", 3306, "nagios", "nagios", "nagios"
                );
            }
            
        }
        [TestMethod()]
        public void GetServiceDataTest()
        {

            var nagiosRepo = new NagiosRepository(GetNagiosConfig);
            var data = nagiosRepo.GetAllServiceData();
            Console.WriteLine("# of data: " + data.Count);

            data = nagiosRepo.GetAllServiceData();
            Console.WriteLine("# of data: " + data.Count);

        }

        [TestMethod()]
        public void GetNagiosServicesDataFromDbTests()
        {
            var nagiosRepo = new NagiosRepository(GetNagiosConfig);
            nagiosRepo.GetNagiosServicesDataFromDb();

        }
    }
}
