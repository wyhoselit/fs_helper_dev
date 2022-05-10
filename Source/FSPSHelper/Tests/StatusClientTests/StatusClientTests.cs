using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Opc.Ua;
using Status.DataModel.ObjectModel;
using Status.DataModel.ObjectModel.Assets;
using Status.DataModel.ObjectModel.Common;
using Status.DataModel.ObjectModel.Types;

namespace StatusClientTests
{
    [TestClass]
    public partial class StatusClientTests
    {
        private readonly string _exportFolder = "E:\\Temp";
        private readonly StatusObjectModel _objectModel;
        private readonly StatusServerClient _statusClient;

        public StatusClientTests()
        {
            try
            {
                _statusClient = new StatusServerClient(
                    "dbadmin",
                    "dashboardadmin",
                    "opc.tcp://localhost:62542",
                    keepAliveInterval: 60000,
                    defaultSessionTimeout: 30000);
                _statusClient.AcceptUntrustedCertificate = true;


                var sResult = _statusClient.Connect();
                Assert.AreEqual(true, sResult.IsGood(), sResult.Message);


                sResult = _statusClient.GetObjectModel(out _objectModel);
                Assert.AreEqual(true, sResult.IsGood(), sResult.Message);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                _statusClient.EndSession();
                _statusClient.Dispose();
                //throw;
            }
        }


        [TestMethod]
        public void CheckStatusConnectTests()
        {
            Assert.AreNotEqual(null, _objectModel, "ObjectModel is null");
        }

    }
}