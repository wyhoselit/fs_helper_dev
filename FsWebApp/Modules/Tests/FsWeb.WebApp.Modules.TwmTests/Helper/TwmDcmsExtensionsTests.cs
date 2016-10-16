using Microsoft.VisualStudio.TestTools.UnitTesting;
using FsWeb.WebApp.Modules.Twm.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FsDashboard.Model.ViewModel;
using FsHelper.Twm.Repository;
using FsWeb.WebApp.Modules.TwmTests.Helper;

namespace FsWeb.WebApp.Modules.Twm.Helper.Tests
{
    [TestClass()]
    public class TwmDcmsExtensionsTests
    {
        private TwmRepository _twmRepo = new TwmRepository();
        [TestInitialize]
        public void TestInit()
        {
            
        }

        [TestMethod()]
        public void GetHealthStateKeyHostTest()
        {
            foreach (var stateView in FsHealthStateSamples.FsHealthStateViews)
            {
                var state = $"{stateView.HostAlias}:{stateView.DisplayName}:{stateView.MonitorName}";
                var key = stateView.GetHealthStateKey();

                Console.WriteLine($"{state}: {key}");
            }
        }

        [TestMethod()]
        public void GetOwnerTest()
        {
            foreach (var stateView in FsHealthStateSamples.FsHealthStateViews)
            {
                var state = $"{stateView.HostAlias}:{stateView.DisplayName}:{stateView.MonitorName}";
                var key = stateView.GetHealthStateKey();
                Console.WriteLine($"{state}: {key}");

                Console.WriteLine(stateView.GetOwner(_twmRepo));
            }
        }
    }
}