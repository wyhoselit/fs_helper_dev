// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DataEntry.cs" company="">
//   
// </copyright>
// <summary>
//   The data entry.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Status.Model
{
    #region

    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    #endregion

    /// <summary>
    /// The data entry.
    /// </summary>
    [Table("DataEntry")]
    public class DataEntry
    {
        /// <summary>
        /// Gets or sets the id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        [StringLength(200)]
        public string Value { get; set; }

        /// <summary>
        /// Gets or sets the item path.
        /// </summary>
        [StringLength(750)]
        public string ItemPath { get; set; }

        /// <summary>
        /// Gets or sets the time stamp.
        /// </summary>
        public DateTime? TimeStamp { get; set; }

        /// <summary>
        /// Gets or sets the quality.
        /// </summary>
        public int? Quality { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        [StringLength(100)]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the area.
        /// </summary>
        [StringLength(100)]
        public string Area { get; set; }

        /// <summary>
        /// Gets or sets the profile name.
        /// </summary>
        [StringLength(100)]
        public string ProfileName { get; set; }

        /// <summary>
        /// Gets or sets the data source name.
        /// </summary>
        [StringLength(100)]
        public string DataSourceName { get; set; }

        /// <summary>
        /// Gets or sets the quality type.
        /// </summary>
        public virtual QualityType QualityType { get; set; }
    }
}