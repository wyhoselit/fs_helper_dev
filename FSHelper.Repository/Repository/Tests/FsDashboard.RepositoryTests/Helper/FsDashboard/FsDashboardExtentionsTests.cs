using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FsDashboard.Repository.Helper;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace FsDashboard.Repository.Helper.Tests
{
    using Foreshow.Helper;

    using FsDashboard.Model;

    [TestClass()]
    public class FsDashboardExtentionsTests
    {

        [TestMethod()]
        public void GetControllerTest()
        {
            var query = "/State/TopNView/Top[1].Value?title=XWS&servicename=Url&group=xws";
            TestGetController(query);
          }

        private void TestGetController(string query)
        {
            var controller = query.GetController();
            Console.WriteLine(controller);
            var property = query.GetFsDbProperty();
            Console.WriteLine(property);
            Console.WriteLine(property.Match(@"Top\[\d\]"));
            var dbQuery = new  FsDashboardQuery(query);
            Console.WriteLine(dbQuery.FsDashboardFilter<FsDbHealthStateFilter>());

        }


    }
}
