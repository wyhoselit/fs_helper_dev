using FSStatusHelper;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;
using FSPSHelper.Helper;

namespace FsStatusHelperTests
{
    [TestClass]
    public partial class StatusHelperTests
    {
        private string _username;
        private string _password;
        private string _endpointUri;

        public StatusHelperTests()
        {
            _username = "dbadmin";
            _password = "dashboardadmin";
            _endpointUri = "opc.tcp://localhost:62542";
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
