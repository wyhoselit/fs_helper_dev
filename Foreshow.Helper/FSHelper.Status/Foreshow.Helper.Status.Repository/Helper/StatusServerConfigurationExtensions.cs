// --------------------------------------------------------------------------------------------------------------------
// <copyright file="StatusServerConfigurationExtensions.cs" company="">
//   
// </copyright>
// <summary>
//   The status server configuration extensions.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Status.Repository.Helper
{
    #region

    using System.Collections.Generic;
    using System.Linq;

    using Foreshow.Helper.Status.Model;

    using log4net;

    #endregion

    /// <summary>
    /// The status server configuration extensions.
    /// </summary>
    public static class StatusServerConfigurationExtensions
    {
        /// <summary>
        /// The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(typeof(StatusServerConfiguration));

        /// <summary>
        /// The to data entry item info.
        /// </summary>
        /// <param name="arrayOfProfileDefinition">
        /// The array of profile definition.
        /// </param>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        public static List<DataEntryItemInfo> ToDataEntryItemInfo(
            this ArrayOfProfileDefinition arrayOfProfileDefinition)
        {
            var dataEntryInfos = new List<DataEntryItemInfo>();
            dataEntryInfos.AddRange(arrayOfProfileDefinition.ProfileDefinition.ToDataEntryItemInfo());

            return dataEntryInfos;
        }

        /// <summary>
        /// The to data entry item info.
        /// </summary>
        /// <param name="profileDefinitions">
        /// The profile definitions.
        /// </param>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        public static List<DataEntryItemInfo> ToDataEntryItemInfo(this IList<ProfileDefinition> profileDefinitions)
        {
            return (from profileDefinition in profileDefinitions
                    from dataItemInfo in profileDefinition.DataItems
                    from parameterInfo in dataItemInfo.ParameterInfo
                    select
                        new DataEntryItemInfo
                            {
                                ItemName = dataItemInfo.ItemName, 
                                MethodName = dataItemInfo.MethodName, 
                                ProfileName = profileDefinition.Name, 
                                DataSource = parameterInfo.DataSource, 
                                DataValue = parameterInfo.Value
                            }).ToList();
        }

        /// <summary>
        /// The filter.
        /// </summary>
        /// <param name="dataEntryItemInfos">
        /// The data entry item infos.
        /// </param>
        /// <param name="filter">
        /// The filter.
        /// </param>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        public static List<DataEntryItemInfo> Filter(
            this IList<DataEntryItemInfo> dataEntryItemInfos, 
            DataEntryItemInfo filter)
        {
            return
                dataEntryItemInfos.Where(
                    f =>
                    (filter.ItemName.IsEmpty()
                     || (f.ItemName ?? string.Empty).ToLower().Contains(filter.ItemName.ToLower()))
                    && (filter.MethodName.IsEmpty()
                        || (f.MethodName ?? string.Empty).ToLower().Contains(filter.MethodName.ToLower()))
                    && (filter.DataSource.IsEmpty()
                        || (f.DataSource ?? string.Empty).ToLower().Contains(filter.DataSource.ToLower()))
                    && (filter.ProfileName.IsEmpty()
                        || (f.ProfileName ?? string.Empty).ToLower().Contains(filter.ProfileName.ToLower()))
                    && (filter.DataValue.IsEmpty()
                        || (f.DataValue ?? string.Empty).ToLower().Contains(filter.DataValue.ToLower()))).ToList();
        }

        /// <summary>
        /// The get all node ids.
        /// </summary>
        /// <param name="dataInfos">
        /// The data infos.
        /// </param>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        public static List<string> GetAllNodeIds(this IList<DataEntryItemInfo> dataInfos)
        {
            return dataInfos.Select(n => n.GetNodeId).Where(w => !w.IsEmpty()).Distinct().ToList();
        }
    }
}