using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Opc.Ua;
using Status.DataModel.ObjectModel.Common;

namespace SEClientTests
{
    public partial class StatusClientTests
    {

        [TestMethod]
        public void GetAssetHistoryDataTests()
        {
            try
            {
                Console.WriteLine($"locale : {_statusClient.Locale}");

                var nodeIds = new List<NodeId>();

                var browserPath = "Objects/User View/FsDemo/Data/StackedChartData/Sample01/Value1";
                NodeId nodeid;

                var nodeResult = _objectModel.GetNodeIdFromBrowsePath(browserPath, out nodeid);

                Console.WriteLine(nodeid);

                var nodeFullPath = _objectModel.ObjectFromNodeId(nodeid, out ObjectBase objBase);
                Console.WriteLine($"browsePath: {browserPath}");
                Console.WriteLine($"nodeId: {nodeid}");
                Console.WriteLine($"reverse Full BrowsePath: {objBase.FullBrowsePath}");

                Console.WriteLine($"reverse Full DisplayName Path: {objBase.FullDisplayNamePath}");

                nodeIds.Add(nodeid);

                Assert.AreEqual(true, nodeResult.IsGood(), nodeResult.Message);
                var endTime = DateTime.Now;
                var startTime = DateTime.Now.AddHours(-1);
                var histReadDetailRange = new HistoricalReadRawDetails(
                        startTime: startTime,
                        endTime: endTime,
                        timeStampsToReturn: TimestampsToReturn.Both,
                        includeBounds: false);
                try
                {
                    List<DataValueCollection> historyData = null;

                    var hisReadResult = _objectModel.HistoryRead(nodeIds,
                        histReadDetailRange,
                        out historyData,
                        aggregateTypes: null
                    );
                    Assert.AreEqual(true, hisReadResult.IsGood(), hisReadResult.Message);

                    foreach (var data in historyData)
                    {
                        foreach (var dataValue in data)
                        {
                            if (dataValue.Value == null || dataValue.Value.ToString() == "null")
                            {
                                continue;
                            }
                            Console.WriteLine($"{dataValue.ServerTimestamp.AddHours(+8).ToString("yy-MM-dd HH:mm:ss")}: {dataValue.Value}");
                        }
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                    throw;
                }

            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
            _statusClient.EndSession();
            _statusClient.Dispose();
        }
    }
}
