using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FsDashboard.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace FsDashboard.Model.Tests
{
    using Foreshow.Helper;

    using FsDashboard.Repository.Helper;

    [TestClass()]
    public class FsDashboardQueryTests
    {
        [TestMethod()]
        public void FsDashboardQueryTest()
        {
            var query =
                "/HealthState/TopNStateGroupView/HealthStateView.CriticalCount?replace=(vma025)=$1(後台):(vma024)=$1(後台):(vma021)=$1(前台):(vma022)=$1(前台):(vma03.)=$1(前台)&title=Estore 主系統&servicename=j url&group=estore&alias=VMA03 VMA02";
            var dashboardQuery = new FsDashboardQuery(query);

            Console.WriteLine(dashboardQuery.ToJson());

            var filter = dashboardQuery.FsDashboardFilter<FsDbHealthStateFilter>();
            Console.WriteLine(filter);
        }

    }
}
