using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Opc.Ua;
using Status.DataModel.ObjectModel.Assets;
using Status.DataModel.ObjectModel.Common;
using Status.DataModel.ObjectModel.Types;

namespace SEClientTests
{
    public  partial class StatusClientTests
    {

        
        public void GetComponent(List<ObjectBase> objLists)
        {
            foreach (var objectBase in objLists)
            {
                Console.WriteLine($"{objectBase.FullBrowsePath}: {objectBase.TypeDefinition}");
            }

        }
        [TestMethod]
        public void GetAllViewsTests()
        {
            try
            {
                GetComponent(_objectModel.Views.Components.ToList());
                //foreach (var viewsComponent in _objectModel
                //    .Views
                //    .Components
                //    //.Where(w => w is View)
                //    //.Select(s => s as View)
                //)
                //{
                //    //foreach (var asset in viewsComponent.Components
                //    //    .Where(w => !(w is null) && w.TypeDefinition != "User File")
                //    //    .Select(s => s as Asset))
                //    //{

                //    //    Console.WriteLine(asset.FullBrowsePath);


                //    //    //foreach (var  asset2 in asset.Components 
                //    //    //    .Where(w => w is Asset)
                //    //    //    .Select(s => s as Asset))
                //    //    //{
                //    //    //    Console.WriteLine(asset.FullBrowsePath);

                //    //    //    foreach (var dataItem in asset.Components
                //    //    //        .Where(w => w is DataItem)
                //    //    //        .Select(s => s as DataItem))
                //    //    //    {
                //    //    //        Console.WriteLine($"{asset.FullBrowsePath} {asset.BrowseName} Historizing {dataItem.IsHistorizing} {asset.Value}");
                //    //    //    }

                //    //    //}
                //    //}
                //}
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }

        [TestMethod]
        public void GetAssetFullPathTests()
        {
            Assert.AreNotEqual(null, _objectModel,"objectModel not Load");
            //https://teams.microsoft.com/l/message/19:6569abe4ebf54548818bc2d10ed4205e@thread.skype/1623225066873?tenantId=af4130d6-7c2b-45f2-bcc3-640980d95b5f&groupId=09ecafde-a167-4c03-8d82-47a02fdcfe55&parentMessageId=1622697108769&teamName=Foreshow%20RD&channelName=Status%20Dev&createdTime=1623225066873
            //Type 是 Status.DataModel.ObjectModel.Assets.Asset 或
            //Status.DataModel.ObjectModel.Assets.Views 才會有 FullBrowsePath
            //例如:  Objects / User View / FsDemo / Data / StackedChartData / Sample01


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
