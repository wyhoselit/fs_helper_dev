using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Status.DataModel.ObjectModel;

namespace SEClientTests
{
    [TestClass]
    public partial class StatusClientTests
    {
        //https://stackoverflow.com/questions/58096117/how-to-load-presentationframework-into-my-xunit-test
        //<Project Sdk = "Microsoft.NET.Sdk.WindowsDesktop" >
        //    < PropertyGroup >
        //< TargetFramework > netcoreapp3.1</TargetFramework>
        //<UseWPF>true</UseWPF>

        private StatusServerClient _statusClient;
        private StatusObjectModel _objectModel;
        private string _exportFolder = "E:\\Temp";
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


                sResult = _statusClient.GetObjectModel(out _objectModel, true, false);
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
            Assert.AreNotEqual(null,_objectModel,"ObjectModel is null");
        }
    }
}
