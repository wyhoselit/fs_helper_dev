// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DataEntryItemValue.cs" company="">
//   
// </copyright>
// <summary>
//   The data entry item value.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Status.Model
{
    #region

    using System;

    #endregion

    /// <summary>
    /// The data entry item value.
    /// </summary>
    public class DataEntryItemValue : DataEntryItemInfo
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DataEntryItemValue"/> class.
        /// </summary>
        public DataEntryItemValue()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DataEntryItemValue"/> class.
        /// </summary>
        /// <param name="dataEntryItemInfo">
        /// The data entry item info.
        /// </param>
        public DataEntryItemValue(DataEntryItemInfo dataEntryItemInfo)
        {
            ItemName = dataEntryItemInfo.ItemName;
            MethodName = dataEntryItemInfo.MethodName;
            DataSource = dataEntryItemInfo.DataSource;
            ProfileName = dataEntryItemInfo.ProfileName;
            DataValue = dataEntryItemInfo.DataValue;
        }

        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        public string Value { get; set; }

        /// <summary>
        /// Gets or sets the time stamp.
        /// </summary>
        public DateTime? TimeStamp { get; set; }

        /// <summary>
        /// Gets or sets the area.
        /// </summary>
        public string Area { get; set; }
    }
}