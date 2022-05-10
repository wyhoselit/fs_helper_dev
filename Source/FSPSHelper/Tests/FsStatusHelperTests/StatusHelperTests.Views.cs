using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FSPSHelper.Helper;
using FSStatusHelper;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FsStatusHelperTests
{
    public partial class StatusHelperTests
    {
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

                System.IO.File.WriteAllText(@"AllItems.json", allItems.ToJson() );

                foreach (var statusObject in allItems.Where(w => w.IsHistorinzing))
                {
                    Console.WriteLine(statusObject.ToJson());
                }
            }
        }

    }
}
