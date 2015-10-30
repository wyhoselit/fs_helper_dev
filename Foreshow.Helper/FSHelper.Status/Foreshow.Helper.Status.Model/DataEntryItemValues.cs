// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DataEntryItemValues.cs" company="">
//   
// </copyright>
// <summary>
//   The data entry item values.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Status.Model
{
    #region

    using System.Collections.Generic;

    #endregion

    /// <summary>
    /// The data entry item values.
    /// </summary>
    public class DataEntryItemValues : List<DataEntryItemValue>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DataEntryItemValues"/> class.
        /// </summary>
        public DataEntryItemValues()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DataEntryItemValues"/> class.
        /// </summary>
        /// <param name="itemValues">
        /// The item values.
        /// </param>
        public DataEntryItemValues(params DataEntryItemValue[] itemValues)
        {
            AddRange(itemValues);
        }
    }
}