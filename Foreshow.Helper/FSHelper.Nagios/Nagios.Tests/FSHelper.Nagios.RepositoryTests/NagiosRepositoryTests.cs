using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FSHelper.Nagios.Model;
using FSHelper.Nagios.Repository;
using FSHelper.Nagios.Repository.Helper;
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
            var data = nagiosRepo.GetAllServiceData;
            Console.WriteLine("# of data: " + data.Count);
            Assert.AreNotEqual(0, data.Count);

            foreach (var nagiosServiceStateView in data.Take(10))
            {
                Console.WriteLine(nagiosServiceStateView);
            }

            data = nagiosRepo.GetAllServiceData;
            Console.WriteLine("# of data: " + data.Count);

        }


        [TestMethod()]
        public void NagiosServiceStateFilterTest()
        {
            var nagiosRepo = new NagiosRepository(GetNagiosConfig);
            var serviceAll = nagiosRepo.GetAllServiceData;
            
            //foreach (var nagiosServiceStateView in serviceAll.Take(10))
            //{
            //    Console.WriteLine(nagiosServiceStateView);
            //}
            Assert.AreNotEqual(0, serviceAll.Count);
            var hostFilter = serviceAll.First().HostAlias;

            var filter = new NagiosServiceStateFilter
            {
                HostAlias = hostFilter
            };
            var filterHost = serviceAll.Filter(filter);

            Assert.AreNotEqual(serviceAll.Count, filterHost.Count);

            foreach (var nagiosServiceStateView in filterHost.Take(10))
            {
                Console.WriteLine(nagiosServiceStateView);
            }

        }

        [TestMethod()]
        [TestCategory("TStarTel")]
        public void XwsUrlTest()
        {
            var nagiosRepo = new NagiosRepository(GetNagiosConfig);
            var serviceAll = nagiosRepo.GetAllServiceData;

            //foreach (var nagiosServiceStateView in serviceAll.Take(10))
            //{
            //    Console.WriteLine(nagiosServiceStateView);
            //}
            Assert.AreNotEqual(0, serviceAll.Count);
            

            var filter = new NagiosServiceStateFilter
            {
                HostGroup = "XWS",
                ServiceDisplayName = "URL"
            };
            var filterHost = serviceAll.Filter(filter);

            

            Assert.AreNotEqual(serviceAll.Count, filterHost.Count);
            
            Console.WriteLine(" Number in the Group: #" + filterHost.Count);
            Console.WriteLine("=======================");
            foreach (var nagiosServiceStateView in filterHost.Take(10))
            {
                Console.WriteLine(nagiosServiceStateView);
            }
            Console.WriteLine("=======================");
            Console.WriteLine("Filter : " + filter);
        }

        [TestMethod()]
        [TestCategory("TStarTel")]
        public void PostFoxUrlTest()
        {
            var nagiosRepo = new NagiosRepository(GetNagiosConfig);
            var serviceAll = nagiosRepo.GetAllServiceData;

            //foreach (var nagiosServiceStateView in serviceAll.Take(10))
            //{
            //    Console.WriteLine(nagiosServiceStateView);
            //}
            Assert.AreNotEqual(0, serviceAll.Count);


            var filter = new NagiosServiceStateFilter
            {
                HostGroup = "POS",
                ServiceDisplayName = "URL"
            };
            var filterHost = serviceAll.Filter(filter);



            Assert.AreNotEqual(serviceAll.Count, filterHost.Count);

            Console.WriteLine(" Number in the Group: #" + filterHost.Count);
            Console.WriteLine("=======================");
            foreach (var nagiosServiceStateView in filterHost.Take(10))
            {
                Console.WriteLine(nagiosServiceStateView);
            }
            Console.WriteLine("=======================");
            Console.WriteLine("Filter : " + filter);
        }


        [TestMethod()]
        [TestCategory("TStarTel")]
        public void TsUrlTest()
        {
            var nagiosRepo = new NagiosRepository(GetNagiosConfig);
            var serviceAll = nagiosRepo.GetAllServiceData;

            //foreach (var nagiosServiceStateView in serviceAll.Take(10))
            //{
            //    Console.WriteLine(nagiosServiceStateView);
            //}
            Assert.AreNotEqual(0, serviceAll.Count);


            var filter = new NagiosServiceStateFilter
            {
                HostGroup = "TS",
                ServiceDisplayName = "URL"
            };
            var filterHost = serviceAll.Filter(filter);



            Assert.AreNotEqual(serviceAll.Count, filterHost.Count);

            Console.WriteLine(" Number in the Group: #" + filterHost.Count);
            Console.WriteLine("=======================");
            foreach (var nagiosServiceStateView in filterHost.Take(10))
            {
                Console.WriteLine(nagiosServiceStateView);
            }
            Console.WriteLine("=======================");
            Console.WriteLine("Filter : " + filter);
        }

        [TestMethod()]
        [TestCategory("TStarTel")]
        public void eStoreFrontUrlTest()
        {
            var nagiosRepo = new NagiosRepository(GetNagiosConfig);
            var serviceAll = nagiosRepo.GetAllServiceData;

            //foreach (var nagiosServiceStateView in serviceAll.Take(10))
            //{
            //    Console.WriteLine(nagiosServiceStateView);
            //}
            Assert.AreNotEqual(0, serviceAll.Count);


            var filter = new NagiosServiceStateFilter
            {
                HostGroup = "estore",
                HostAlias = "VMA021 VMA022 VMA023 VMA033 VMA034 VMA035",
                ServiceDisplayName = "URL"
            };
            var filterHost = serviceAll.Filter(filter);



            Assert.AreNotEqual(serviceAll.Count, filterHost.Count);

            Console.WriteLine(" Number in the Group: #" + filterHost.Count);
            Console.WriteLine("=======================");
            foreach (var nagiosServiceStateView in filterHost.Take(10))
            {
                Console.WriteLine(nagiosServiceStateView);
            }
            Console.WriteLine("=======================");
            Console.WriteLine("Filter : " + filter);
        }

        [TestMethod()]
        [TestCategory("TStarTel")]
        public void eStoreBackendUrlTest()
        {
            var nagiosRepo = new NagiosRepository(GetNagiosConfig);
            var serviceAll = nagiosRepo.GetAllServiceData;

            //foreach (var nagiosServiceStateView in serviceAll.Take(10))
            //{
            //    Console.WriteLine(nagiosServiceStateView);
            //}
            Assert.AreNotEqual(0, serviceAll.Count);


            var filter = new NagiosServiceStateFilter
            {
                HostGroup = "estore",
                HostAlias = "VMA025 VMA024",
                ServiceDisplayName = "URL"
            };
            var filterHost = serviceAll.Filter(filter);



            Assert.AreNotEqual(serviceAll.Count, filterHost.Count);

            Console.WriteLine(" Number in the Group: #" + filterHost.Count);
            Console.WriteLine("=======================");
            foreach (var nagiosServiceStateView in filterHost.Take(10))
            {
                Console.WriteLine(nagiosServiceStateView);
            }
            Console.WriteLine("=======================");
            Console.WriteLine("Filter : " + filter);
        }

        [TestMethod()]
        [TestCategory("TStarTel")]
        public void eStoreVmbCpuTest()
        {
            var nagiosRepo = new NagiosRepository(GetNagiosConfig);
            var serviceAll = nagiosRepo.GetAllServiceData;

            //foreach (var nagiosServiceStateView in serviceAll.Take(10))
            //{
            //    Console.WriteLine(nagiosServiceStateView);
            //}
            Assert.AreNotEqual(0, serviceAll.Count);


            var filter = new NagiosServiceStateFilter
            {
                HostGroup = "estore",
                HostAlias = "VMB",
                ServiceDisplayName = "CPU"
            };
            var filterHost = serviceAll.Filter(filter);



            Assert.AreNotEqual(serviceAll.Count, filterHost.Count);

            Console.WriteLine(" Number in the Group: #" + filterHost.Count);
            Console.WriteLine("=======================");
            foreach (var nagiosServiceStateView in filterHost.Take(10))
            {
                Console.WriteLine(nagiosServiceStateView);
            }
            Console.WriteLine("=======================");
            Console.WriteLine("Filter : " + filter);
        }
        [TestMethod()]
        [TestCategory("TStarTel")]
        public void eStoreVmbMemTest()
        {
            var nagiosRepo = new NagiosRepository(GetNagiosConfig);
            var serviceAll = nagiosRepo.GetAllServiceData;

            //foreach (var nagiosServiceStateView in serviceAll.Take(10))
            //{
            //    Console.WriteLine(nagiosServiceStateView);
            //}
            Assert.AreNotEqual(0, serviceAll.Count);


            var filter = new NagiosServiceStateFilter
            {
                HostGroup = "estore",
                HostAlias = "VMB",
                ServiceDisplayName = "Mem"
            };
            var filterHost = serviceAll.Filter(filter);



            Assert.AreNotEqual(serviceAll.Count, filterHost.Count);

            Console.WriteLine(" Number in the Group: #" + filterHost.Count);
            Console.WriteLine("=======================");
            foreach (var nagiosServiceStateView in filterHost.Take(10))
            {
                Console.WriteLine(nagiosServiceStateView);
            }
            Console.WriteLine("=======================");
            Console.WriteLine("Filter : " + filter);
        }
        [TestMethod()]
        [TestCategory("TStarTel")]
        public void eStoreVmbDiskTest()
        {
            var nagiosRepo = new NagiosRepository(GetNagiosConfig);
            var serviceAll = nagiosRepo.GetAllServiceData;

            //foreach (var nagiosServiceStateView in serviceAll.Take(10))
            //{
            //    Console.WriteLine(nagiosServiceStateView);
            //}
            Assert.AreNotEqual(0, serviceAll.Count);


            var filter = new NagiosServiceStateFilter
            {
                HostGroup = "estore",
                HostAlias = "VMB",
                ServiceDisplayName = "Disk"
            };
            var filterHost = serviceAll.Filter(filter);



            Assert.AreNotEqual(serviceAll.Count, filterHost.Count);

            Console.WriteLine(" Number in the Group: #" + filterHost.Count);
            Console.WriteLine("=======================");
            foreach (var nagiosServiceStateView in filterHost.Take(10))
            {
                Console.WriteLine(nagiosServiceStateView);
            }
            Console.WriteLine("=======================");
            Console.WriteLine("Filter : " + filter);
        }

    }
}
