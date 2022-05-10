using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using FSPSHelper.Helper;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using Status.DataModel.ObjectModel.Assets;
using Status.DataModel.ObjectModel.Common;
using Status.DataModel.ObjectModel.Types;

namespace StatusClientTests
{
    public class StatusPathList
    {
        public string FullPath { get; set; }
        public string MappingPath { get; set; }
        public string NodeId { get; set; }
        public string NodeDbId { get; set; }
        public bool IsHistorizing { get; set; }
    }

    partial class StatusClientTests
    {
        public List<StatusPathList> GetAssetProperty(Asset asset)
        {
            //Console.WriteLine($"{asset.FullBrowsePath} ");
            var pathList = new List<StatusPathList>();

            foreach (var p in asset.Properties)
            {
                //save path;
                Console.WriteLine($"{p.FullBrowsePath}[{p.NodeId}] {p.IsHistorizing} ");
                //var mappingPath = asset.FullBrowsePath.RegReplace("(.*@.*?)/.*", "$1") + $"/{p.BrowseName}";

                pathList.Add(new StatusPathList
                {
                    FullPath = $"{asset.FullBrowsePath}/{p.BrowseName}",
                    MappingPath = p.FullBrowsePath,
                    NodeId = p.NodeId.ToString(),
                    NodeDbId = p.NodeId.ToString().RegReplace(".*=(.*)", "$1"),
                    IsHistorizing = p.IsHistorizing
                });
            }

            var dataItem = asset.Components.Where(w => w.GetType() == typeof(Alias))?.ToList();
            if (dataItem.Any())
                foreach (var a in dataItem.Select(s => s as Alias))
                {
                    Console.WriteLine($"{a.FullBrowsePath} {a.GetType().Name}");

                    try
                    {
                        foreach (var assetComponentProperty in a.Properties)
                            //save path;

                            //var mappingPath = asset.FullBrowsePath.RegReplace("(.*@.*?)/.*", "$1") + $"/{assetComponentProperty.BrowseName}";
                            //Console.WriteLine($"Alias {asset.FullBrowsePath}/{assetComponentProperty.BrowseName}[{assetComponentProperty.NodeId}] {assetComponentProperty.IsHistorizing} ");
                            pathList.Add(new StatusPathList
                            {
                                FullPath = $"{asset.FullBrowsePath}/{assetComponentProperty.BrowseName}",
                                MappingPath = assetComponentProperty.FullBrowsePath,
                                NodeId = assetComponentProperty.NodeId.ToString(),

                                NodeDbId = assetComponentProperty.NodeId.ToString().RegReplace(".*=(.*)", "$1"),
                                IsHistorizing = assetComponentProperty.IsHistorizing
                            });

                        var innerItem = a.Components.Where(w => w.GetType() == typeof(Asset)).Select(s => s as Asset)
                            .ToList();

                        if (innerItem.Any())
                            foreach (var aliasAsset in innerItem)
                                pathList.AddRange(GetAssetProperty(aliasAsset));
                        //GetAssetProperty(assetComponent as Asset);
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e);
                        throw;
                    }
                }

            return pathList;
        }

        public List<StatusPathList> GetViewComponent(List<ObjectBase> objLists)
        {
            var pathList = new List<StatusPathList>();
            try
            {
                //foreach (var objectBase in objLists)
                //{
                //    Console.WriteLine($"{objectBase.FullBrowsePath} = {objectBase.GetType().FullName}");
                //}

                var allAsset = objLists.Where(w => w.GetType() == typeof(Asset)).Select(s => s as Asset);
                foreach (var asset in allAsset) pathList.AddRange(GetAssetProperty(asset));

                var allViews = objLists.Where(w => w.GetType() == typeof(View)).Select(s => s as View);
                foreach (var objectBase in allViews)
                    //var view = objectBase as View;
                    try
                    {
                        if (objectBase?.Components != null && objectBase.Components.Any())
                        {
                            //Console.WriteLine($"{objectBase.FullBrowsePath}: {objectBase.Components.Count}");

                            pathList.AddRange(GetViewComponent(objectBase.Components.ToList()));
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
                throw;
            }

            return pathList;
        }

        [TestMethod]
        public void GetAllViewsTests()
        {
            try
            {
                var pathList = GetViewComponent(_objectModel.Views.Components.ToList());

                var json = JsonConvert.SerializeObject(pathList);

                File.WriteAllText($"{_exportFolder}\\allPathlist.json", json);

                //foreach (var statusPathList in pathList.Take(10))
                //{
                //    //Console.WriteLine(statusPathList);
                //}
                //    foreach (var viewsComponent in _objectModel
                //        .Views
                //        .Components
                //        .Where(w => w is View)
                //        .Select(s => s as View))
                //    foreach (var asset in viewsComponent.Components
                //        .Where(w => !(w is null) && w.TypeDefinition != "User File")
                //        .Select(s => s as Asset))
                //        Console.WriteLine(asset.FullBrowsePath);

                //foreach (var  asset2 in asset.Components 
                //    .Where(w => w is Asset)
                //    .Select(s => s as Asset))
                //{
                //    Console.WriteLine(asset.FullBrowsePath);

                //    foreach (var dataItem in asset.Components
                //        .Where(w => w is DataItem)
                //        .Select(s => s as DataItem))
                //    {
                //        Console.WriteLine($"{asset.FullBrowsePath} {asset.BrowseName} Historizing {dataItem.IsHistorizing} {asset.Value}");
                //    }

                //}
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }
    }
}