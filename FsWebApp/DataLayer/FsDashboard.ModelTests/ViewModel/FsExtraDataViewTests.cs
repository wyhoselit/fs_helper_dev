using Microsoft.VisualStudio.TestTools.UnitTesting;
using FsDashboard.Model.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;

namespace FsDashboard.Model.ViewModel.Tests
{
    [TestClass()]
    public class FsExtraDataViewTests
    {
        [TestMethod()]
        public void FsExtraDataViewTest()
        {
            var views = new List<FsHealthStateView>();
            views.AddRange(
                new[]
                {
                    new FsHealthStateView {FullName = @"WIN-6KNPEI7O8LG;WindowsOS:WIN-6KNPEI7O8LG;tp_tracert <Trace to [10.21.1.82] status>"},
                    new FsHealthStateView {FullName = @"WIN-6KNPEI7O8LG;https://10.21.1.51/ndsweb/ndfthome.aspx;WindowsOS:WIN-6KNPEI7O8LG;tpw_URLcheck_AP1 <urlcheck: https://10.21.1.51/ndsweb/ndfthome.aspx>"},
                    new FsHealthStateView {FullName = @"VM89N011;UnixOS:VM89N011;PICRD_UNIX_ProcessDown[ps-ef] <Process: /usr/sbin/CROND -n>"},
                    new FsHealthStateView {FullName = @"VM89N011;UnixOS:VM89N011;PICRD_UNIX_ProcessDown[ps-ef] <Process: C:\usr\sbin/CROND -n>"},
                    new FsHealthStateView {FullName = @"The animal (what kind?) was visible [by whom?] from the window. @ c:\data"},
                    new FsHealthStateView {FullName = @"The animal {what kind?} (was| visible) [by whom?] from the window. @ c:\data"},
                    //new FsHealthStateView {FullName = @""},
                }
                );

            foreach (var view in views)
            {
                var extraView = new FsExtraDataView(view);
                Console.WriteLine(view.FullName);
                Console.WriteLine(extraView.FullName);
                if(!view.FullName.StringFilter(extraView.FullName))
                {
                    Console.WriteLine($"{extraView.FullName} Not Found");
                }
                //Assert.AreEqual(true, filter, extraView.FullName);
                Console.WriteLine("=".Repeat(80));
            }
            

        }
    }
}