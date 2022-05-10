using Microsoft.VisualStudio.TestTools.UnitTesting;
using FSStatusHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FSStatusHelper.Tests
{
    [TestClass()]
    public class StatusHelperTests
    {
        private string _endpointUri;
        private string _username;
        private string _password;
        public StatusHelperTests()
        {
            _endpointUri = "opc.tcp://localhost:62542";
            _username = "dbadmin";
            _password = "dashboardadmin";

        }
        [TestMethod()]
        public void GetAllViewsTest()
        {
            using (var helper = new StatusHelper(
                endpointUri: _endpointUri,
                username: _username,
                password: _password))
            {
                var allMapping = helper.GetAllViews();
                Assert.AreEqual(true, allMapping.Any());



            }
        }

        [TestMethod()]
        public void StatusHelperTest()
        {
            using(var helper = new StatusHelper(
                endpointUri: _endpointUri,
                username: _username,
                password:_password))
            {
                Assert.AreEqual(true, helper.IsConnect);
            }
        }

        [TestMethod()]
        public void StatusHelperTest1()
        {

        }

        [TestMethod()]
        public void StatusHelperTest2()
        {

        }

        [TestMethod()]
        public void DisposeTest()
        {

        }

        [TestMethod()]
        public void DisconnectTest()
        {

        }

        [TestMethod()]
        public void SetCacheFolderTest()
        {

        }
    }
}