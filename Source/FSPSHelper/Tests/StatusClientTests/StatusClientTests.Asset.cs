using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Opc.Ua;
using Status.DataModel.ObjectModel.Common;

namespace StatusClientTests
{
    public partial class StatusClientTests
    {

        [TestMethod]
        public void GetAssetFullPathTests()
        {
            var browserPath = "Objects/User View/FsDemo/Data/StackedChartData/Sample01/Value1";
            NodeId nodeid;

            var nodeResult = _objectModel.GetNodeIdFromBrowsePath(browserPath, out nodeid);


            var nodeFullPath = _objectModel.ObjectFromNodeId(nodeid, out ObjectBase objBase);
            Console.WriteLine($"browsePath: {browserPath}");
            Console.WriteLine($"nodeId: {objBase.NodeId}");
            //Console.WriteLine($"isHistory: {objBase.}");
            Console.WriteLine($"reverse Full BrowsePath: {objBase.FullBrowsePath}");

            Console.WriteLine($"reverse Full DisplayName Path: {objBase.FullDisplayNamePath}");

            var browserPath2 = "Objects/User View/FsDemo/Data/MixedChartData/Sample01/Value1";
            NodeId nodeid2;

            var nodeResul2t = _objectModel.GetNodeIdFromBrowsePath(browserPath2, out nodeid2);


            var nodeFullPat2h = _objectModel.ObjectFromNodeId(nodeid, out ObjectBase objBase2);
            Console.WriteLine($"browsePath: {browserPath2}");
            Console.WriteLine($"nodeId: {objBase2.NodeId}");

            Console.WriteLine($"reverse Full BrowsePath: {objBase2.FullBrowsePath}");

            Console.WriteLine($"reverse Full DisplayName Path: {objBase2.FullDisplayNamePath}");
        }
    }
}
