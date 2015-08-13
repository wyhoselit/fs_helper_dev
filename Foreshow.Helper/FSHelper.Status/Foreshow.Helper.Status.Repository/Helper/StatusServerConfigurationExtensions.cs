#region

using System.Collections.Generic;
using System.Linq;
using Foreshow.Helper.Status.Model;
using log4net;

#endregion

namespace Foreshow.Helper.Status.Repository.Helper
{
    public static class StatusServerConfigurationExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(StatusServerConfiguration));
        
        public static List<DataEntryItemInfo> ToDataEntryItemInfo(this ArrayOfProfileDefinition arrayOfProfileDefinition)
        {
            var dataEntryInfos = new List<DataEntryItemInfo>();
            dataEntryInfos.AddRange(arrayOfProfileDefinition.ProfileDefinition
                .ToDataEntryItemInfo());

            return dataEntryInfos;
        }


        public static List<DataEntryItemInfo> ToDataEntryItemInfo(this IList<ProfileDefinition> profileDefinitions)
        {
            return (from profileDefinition in profileDefinitions
                from dataItemInfo in profileDefinition.DataItems
                from parameterInfo in dataItemInfo.ParameterInfo
                select new DataEntryItemInfo
                {
                    ItemName = dataItemInfo.ItemName,
                    MethodName = dataItemInfo.MethodName,
                    ProfileName = profileDefinition.Name,
                    DataSource = parameterInfo.DataSource,
                    DataValue = parameterInfo.Value
                }).ToList();
        }


        public static List<DataEntryItemInfo> Filter(this IList<DataEntryItemInfo> dataEntryItemInfos,
            DataEntryItemInfo filter)
        {
            
            return dataEntryItemInfos
                .Where(f =>
                    (filter.ItemName.IsEmpty() ||
                        (f.ItemName ?? string.Empty).ToLower()
                        .Contains(filter.ItemName.ToLower())
                    ) &&
                    (filter.MethodName.IsEmpty() ||
                        (f.MethodName ?? string.Empty).ToLower()
                        .Contains(filter.MethodName.ToLower())
                    ) &&
                    (filter.DataSource.IsEmpty() ||
                        (f.DataSource ?? string.Empty).ToLower()
                        .Contains(filter.DataSource.ToLower())
                    ) &&
                    (filter.ProfileName.IsEmpty() ||
                        (f.ProfileName ?? string.Empty).ToLower()
                        .Contains(filter.ProfileName.ToLower())
                    ) &&
                    (filter.DataValue.IsEmpty() ||
                        (f.DataValue ?? string.Empty).ToLower()
                        .Contains(filter.DataValue.ToLower())
                    ) 
                )
                .ToList();
        }

        public static List<string> GetAllNodeIds(this IList<DataEntryItemInfo> dataInfos)
        {
            return dataInfos
                .Select(n => n.GetNodeId)
                .Where(w => !w.IsEmpty())
                .Distinct()
                .ToList();
        } 
    }
}