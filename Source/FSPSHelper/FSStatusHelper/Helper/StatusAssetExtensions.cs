using System;
using System.Collections.Generic;
using System.Linq;
using FSPSHelper.Helper;
using FSStatusHelper.Model;
using Status.DataModel.ObjectModel.Assets;
using Status.DataModel.ObjectModel.Types;
using Status.DataModel.ObjectModel.Types.VariableTypes;

namespace FSStatusHelper.Helper
{
    public static class StatusAssetExtensions
    {
        public static List<StatusObject> ToStatusObjectList(this IEnumerable<Asset> assets)
        {
            var statuObjectList = new List<StatusObject>();
            assets.ToList()
                .ForEach(e => statuObjectList.AddRange(
                    e.ToStatusObjectList()
                ));
            return statuObjectList;
        }

        public static List<StatusObject> ToStatusObjectList(this Asset asset)
        {
            var statuObjectList = new List<StatusObject>();

            try
            {
                if (asset == null)
                {
                    Console.WriteLine("ToStatusObjectList: Asset is null");

                    return statuObjectList;
                }

                statuObjectList.AddRange(asset.Properties.Select(s => s.ToStatusObject(asset)));

                //check have Alias Component
                var aliasItems = asset.Components
                    .Where(w => w.GetType() == typeof(Alias))
                    .Select(s => s as Alias)?
                    .ToList();

                if (aliasItems.Any())
                    foreach (var aliasItem in aliasItems)
                    {
                        statuObjectList.AddRange(aliasItem.Properties
                            .Select(s => s.ToStatusObject(asset)));
                        //get Inner Asset
                        statuObjectList.AddRange(
                            aliasItem.Components
                                .Where(w => w.GetType() == typeof(Asset))
                                .Select(s => s as Asset)
                                .ToStatusObjectList()
                        );
                    }
            }
            catch (Exception e)
            {
                Console.WriteLine("ToStatusObjectList: Convert to StatusObject Error");
                Console.WriteLine(e);
            }

            return statuObjectList;
        }

        private static StatusObject ToStatusObject(this DataItem dataItem, Asset asset)
        {
            if (dataItem == null || asset == null)
            {
                Console.WriteLine("ToStatusObject call with null");
                Console.WriteLine("dataItem:");
                Console.WriteLine(dataItem);
                Console.WriteLine("Asset");
                Console.WriteLine(asset);
                return new StatusObject();
            }

            return new StatusObject
            {
                FullPath = $"{asset.FullBrowsePath}/{dataItem.BrowseName}",
                MappingPath = dataItem.FullBrowsePath,
                NodeId = dataItem.NodeId.ToString(),
                NodeDbId = dataItem.NodeId.ToString().RegReplace(".*=(.*)", "$1"),
                IsHistorinzing = dataItem.IsHistorizing
            };
        }
    }
}