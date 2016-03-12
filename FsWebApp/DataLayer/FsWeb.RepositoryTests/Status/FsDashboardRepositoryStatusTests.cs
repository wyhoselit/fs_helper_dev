namespace FsWeb.Repository.Tests
{
    #region

    using System;
    using System.IO;

    using Foreshow.Helper;

    using FsWeb.Repository.Status;

    using global::FsDashboard.Model.status;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    #endregion

    [TestClass]
    public class FsDashboardRepositoryStatusTests
    {
        [TestMethod]
        public void GetExportTypeTest()
        {
            string xml =
                File.ReadAllText(
                    @"E:\Projects\FSDashboard\FsDashboardTemplates\StatusImport\ImportTypes\Types\TopView.xml");
            var exportType = xml.ParseXML<ExportType>();
            foreach (var browseName in exportType.GetAllBrowserName())
            {
                Console.WriteLine(browseName);
            }
        }
    }
}