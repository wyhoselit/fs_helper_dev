using Microsoft.VisualStudio.TestTools.UnitTesting;
using FsWeb.Repository.FsDashboard.HealthState;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsDashboard.Model;

namespace FsWeb.Repository.FsDashboard.HealthState.Tests
{
    [TestClass()]
    public class FsDbHealthStateExtensionsTests
    {
        [TestMethod()]
        public void FilterLinqDynamicTest()
        {
            var healthStateList = SampleData();

            var filter = new FsDbHealthStateFilter
            {
                Query = "FullName.startsWith(\"Microsoft.Windows.Computer:\")"
            };

            var filtered =  healthStateList.Filter(filter);

            Assert.AreNotEqual(healthStateList.Count,filtered.Count);

            filter.Query = "fullname.startsWith(\"Microsoft.Windows.Computer:\")";
            filtered = healthStateList.Filter(filter);

            Assert.AreNotEqual(healthStateList.Count, filtered.Count);

            filter.Query = "fullname.startsWith(\"microsoft.Windows.Computer:\")";
            filtered = healthStateList.Filter(filter);

            Assert.AreNotEqual(healthStateList.Count, filtered.Count);
            Assert.AreNotEqual(0, filtered.Count);


            foreach (var healthState in filtered.Take(10))
            {
                Console.WriteLine(healthState.ToJson());
            }
        }


        private FsDbHealthStateList SampleData()
        {
            var healthStateList = new FsDbHealthStateList();
            if (File.Exists("Samples/FsDbHealthStateList.Sample.json"))
            {
                healthStateList = "Samples/FsDbHealthStateList.Sample.json".ReadJsonFile<FsDbHealthStateList>();
            }
            else
            {
                healthStateList.AddRange(
                new[]
                {
                new FsDbHealthState()

                }

                );
            }
            
            return healthStateList;
        }
    }
}