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
    {[TestMethod]
        public void GetAllHistoryTests()
        {
            using(var helper = new StatusHelper(
                endpointUri: _endpointUri,
                username: _username,
                password: _password))
            {
                var allItems = helper.GetAllViews();
                Assert.AreEqual(true, allItems.Any());
                var historyObjects = allItems.Where(w => w.IsHistorinzing);
                var allHistoryValue = helper.GetHistoryData(historyObjects);
                Assert.AreEqual(true, allHistoryValue.Any());

                //var statusArray = allHistoryValue.
            }
        }
    }
}
