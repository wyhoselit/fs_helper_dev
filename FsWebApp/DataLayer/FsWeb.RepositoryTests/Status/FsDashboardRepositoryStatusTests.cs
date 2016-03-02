using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FsWeb.Repository;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace FsWeb.Repository.Tests
{
    using System.IO;

    using Foreshow.Helper;

    using FsDashboard.Model.status;

    using FsWeb.Repository.Status;

    [TestClass()]
    public class FsDashboardRepositoryStatusTests
    {
        [TestMethod()]
        public void GetExportTypeTest()
        {
            string xml = File.ReadAllText(@"E:\Projects\FSDashboard\FsDashboardTemplates\StatusImport\ImportTypes\Types\TopView.xml");
            var exportType = xml.ParseXML<ExportType>();
            foreach (var browseName in exportType.GetAllBrowserName())
            {
                Console.WriteLine(browseName);
            }


        }
    }
}
