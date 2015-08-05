#region

using System.Collections.Generic;
using System.Linq;
using Foreshow.Helper.Status.Model;

#endregion

namespace Foreshow.Helper.Status.Repository.Helper
{
    public static class StatusServerConfigurationExtensions
    {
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
                    DataSource = parameterInfo.DataSource,
                    DataValue = parameterInfo.Value
                }).ToList();
        }
    }
}