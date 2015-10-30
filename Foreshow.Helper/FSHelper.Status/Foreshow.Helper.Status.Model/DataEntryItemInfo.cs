// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DataEntryItemInfo.cs" company="">
//   
// </copyright>
// <summary>
//   The data entry item info.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Status.Model
{
    #region

    using System;

    #endregion

    /// <summary>
    /// The data entry item info.
    /// </summary>
    public class DataEntryItemInfo
    {
        /// <summary>
        /// Gets or sets the item name.
        /// </summary>
        public string ItemName { get; set; }

        /// <summary>
        /// Gets or sets the method name.
        /// </summary>
        public string MethodName { get; set; }

        /// <summary>
        /// Gets or sets the data source.
        /// </summary>
        public string DataSource { get; set; }

        /// <summary>
        /// Gets or sets the profile name.
        /// </summary>
        public string ProfileName { get; set; }

        /// <summary>
        /// Gets or sets the data value.
        /// </summary>
        public string DataValue { get; set; }

        /// <summary>
        /// Gets the data value array.
        /// </summary>
        public virtual string[] DataValueArray
        {
            get
            {
                return DataValue.Split(@"\");
            }
        }

        /// <summary>
        /// Gets the get data type.
        /// </summary>
        public virtual string GetDataType
        {
            get
            {
                return GetDataValue(DataValueArray.Length - 1);
            }
        }

        /// <summary>
        /// Gets the get node id.
        /// </summary>
        public virtual string GetNodeId
        {
            get
            {
                return GetDataValue(DataValueArray.Length - 3);
            }
        }

        /// <summary>
        /// The get data value.
        /// </summary>
        /// <param name="index">
        /// The index.
        /// </param>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        public virtual string GetDataValue(int index)
        {
            try
            {
                index = index < 0 ? 0 : index;
                return index >= DataValueArray.Length ? DataValueArray[DataValueArray.Length] : DataValueArray[index];
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}