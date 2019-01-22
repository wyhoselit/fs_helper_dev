using System;
using FsDashboard.Model.ViewModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FsWeb.Status.Engine.Tests
{
    [TestClass]
    public class WebAppHelperJsonTests
    {
        private WebAppHelper _webHelper;

        [TestInitialize]
        public void TestInit()
        {
            _webHelper = new WebAppHelper("http://d1.foreshow.com.tw");
            _webHelper.CacheTime = TimeSpan.FromMinutes(1);
        }

        [TestMethod]
        public void GetDataNcsystatFormatTest()
        {
            var id = "/json/ncsystat.json";
            var optStatus = _webHelper.GetJsonData(id);

            Assert.AreEqual(true, optStatus.Status, optStatus.Message);
            var data = (StatusDataItem) optStatus.Data;
        }

        [TestMethod]
        public void GetDataNcsystatFieldFormatTest()
        {
            var id = "/json/ncsystat.json?fields=name,Uuid,RdOps";
            var optStatus = _webHelper.GetJsonData(id);

            Assert.AreEqual(true, optStatus.Status, optStatus.Message);
            var data = (StatusDataItem) optStatus.Data;
        }

        [TestMethod]
        public void GetDataProcessFormatTest()
        {
            var id = "/json/Process.json";
            var optStatus = _webHelper.GetJsonData(id);

            Assert.AreEqual(true, optStatus.Status, optStatus.Message);
            var data = (StatusDataItem) optStatus.Data;
        }

        [TestMethod]
        public void GetDataParkInfoFormatTest()
        {
            var id = "/json/Park_Info.json@@vip.list";
            var optStatus = _webHelper.GetJsonData(id);

            Assert.AreEqual(true, optStatus.Status, optStatus.Message);
            var data = (StatusDataItem) optStatus.Data;
        }

        [TestMethod]
        public void GetDataJsonPathFormatTest()
        {
            var id = "/json/jsonPath.json";
            var optStatus = _webHelper.GetJsonData(id);

            Assert.AreEqual(true, optStatus.Status, optStatus.Message);
            var data = (StatusDataItem) optStatus.Data;
        }

        [TestMethod]
        public void GetDataJsonPathPropertyFormatTest()
        {
            var id = "/json/jsonPath.json@@Manufacturers";
            var optStatus = _webHelper.GetJsonData(id);

            Assert.AreEqual(true, optStatus.Status, optStatus.Message);
            var data = (StatusDataItem) optStatus.Data;
        }
    }
}