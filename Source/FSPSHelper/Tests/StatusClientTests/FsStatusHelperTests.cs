using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FSPSHelper.Helper;
using FSStatusHelper;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace StatusClientTests
{
    [TestClass]
    public class FsStatusHelperTests
    {
        private string _username;
        private string _password;
        private string _endpointUri;

        public FsStatusHelperTests()
        {
            _username = "dbadmin";
            _password = "dashboardadmin";
            _endpointUri = "opc.tcp://localhost:62542";
        }
        [TestMethod]
        public void GetAllViewsTests()
        {
            using(var helper = new StatusHelper(
                endpointUri: _endpointUri,
                username: _username,
                password: _password))
            {
                var allItems = helper.GetAllViews();
                Assert.AreEqual(true, allItems.Any());
                foreach (var statusObject in allItems.Where(w => w.IsHistorinzing))
                {
                    Console.WriteLine(statusObject.ToJson());
                }
            }
        }

        [TestMethod]
        public void CheckStatusConnectTests()
        {
            using(var helper = new StatusHelper(
                endpointUri: _endpointUri,
                username: _username,
                password: _password))
            {
                
                Assert.AreEqual(true, helper.IsConnect, $"Cannot connect to {_endpointUri} with {_username}");
            }
        }
    }
}
