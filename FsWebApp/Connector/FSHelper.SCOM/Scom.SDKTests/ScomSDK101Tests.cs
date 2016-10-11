using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.EnterpriseManagement;
using Foreshow.Helper;
using Microsoft.EnterpriseManagement.Common;
using System.ServiceProcess;
using System.Threading.Tasks;
using Microsoft.EnterpriseManagement.Administration;

namespace Scom.SDKTests
{
    [TestClass]
    public class ScomSDK101Tests
    {
        //https://msdn.microsoft.com/en-us/library/hh329024.aspx
        string _serverName = "10.2.10.12";
        string _name = "slowhand_huang";
        string _userDomain = "FSRD";
        string _password = "9ol.&UJM";
        [TestMethod]
        public async Task ScomGetScomWebConsoleTests()
        {
            var mgGroupAdmin = GetManagementGroup().GetAdministration();
            // 取得 WebConsole 的 url
            var webConsole = mgGroupAdmin.Settings.GetDefaultValue(Settings.NotificationServer.WebAddresses.WebConsole);

            Console.WriteLine($"webConsole: {webConsole}");
            //修改 WebConsole 的 url 並加入開啟 HealthExplorer 的 url

            string sHealthExplorer = webConsole.Replace("default.aspx", "") + "ResultViews/ViewTypeHealthExplorer.aspx?targetId=" ;
            Console.WriteLine($"HealthExplorer: {sHealthExplorer}");

            // AlertView的 url
            string sAlertView = webConsole + "?DisplayMode=Pivot&ViewType=AlertView&PmoID=" ;
            Console.WriteLine($"sAlertView: {sAlertView}");

            // DiagramView的 url
            string sDiagramView = webConsole + "?DisplayMode=Pivot&ViewType=DiagramView&PmoID=" ;
            Console.WriteLine($"sDiagramView: {sDiagramView}");
        }

        [TestMethod]
        public void ScomDataAccessByUserTests()
        {
            //https://msdn.microsoft.com/en-us/library/hh328992.aspx

            var mg = GetManagementGroup();

            Assert.AreEqual(true, mg.IsConnected);

        }


        private ManagementGroup GetManagementGroup()
        {
            var scomPassword = _password.ToSecure();
            try
            {
                ManagementGroupConnectionSettings mgSettings =
                    new ManagementGroupConnectionSettings(_serverName);
                mgSettings.UserName = _name;
                mgSettings.Domain = _userDomain;
                mgSettings.Password = scomPassword;

                Console.WriteLine("Connecting to the SDK Service as user: " + _name);

                ManagementGroup mg = new ManagementGroup(mgSettings);
                if (mg.IsConnected)
                {
                    Console.WriteLine("Connection succeeded.");
                    return mg;
                }
                    
                else
                    throw new InvalidOperationException("Not connected to an SDK Service.");
            }
            catch (ServerDisconnectedException sde)
            {
                Console.WriteLine("\nConnection failed. " + sde.Message);
                if (sde.InnerException != null)
                    Console.WriteLine(sde.InnerException.Message);
                // Call custom method to prompt the user for credentials if needed.
                return null;
            }
            catch (ServiceNotRunningException snr)
            {
                Console.WriteLine(snr.Message);

                // Make one attempt to start the service.
                System.ServiceProcess.ServiceController sc = new
                    ServiceController("localhost", _serverName);

                Console.WriteLine("Attempting to start the SDK Service on " + _serverName + ".");
                sc.Start();

                // Wait 20 seconds for it to enter the Running state.
                sc.WaitForStatus(ServiceControllerStatus.Running, new TimeSpan(0, 0, 20));

                if (sc.Status == ServiceControllerStatus.Running)
                {
                    ManagementGroupConnectionSettings mgSettings =
                    new ManagementGroupConnectionSettings(_serverName);
                    mgSettings.UserName = _name;
                    mgSettings.Domain = _userDomain;
                    mgSettings.Password = scomPassword;

                    ManagementGroup mg = ManagementGroup.Connect(mgSettings);
                    if (mg.IsConnected)
                    {
                        Console.WriteLine("Connection succeeded.");
                        return mg;
                    }
                        
                    else
                        throw new InvalidOperationException("Not connected to an SDK Service.");
                }
                else
                {
                    throw new InvalidOperationException("Unable to restart and connect to the SDK Service.");
                }

            }
            return null;
        }
    }
}
