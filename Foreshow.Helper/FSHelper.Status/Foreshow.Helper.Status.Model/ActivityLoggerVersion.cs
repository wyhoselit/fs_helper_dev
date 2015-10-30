// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ActivityLoggerVersion.cs" company="">
//   
// </copyright>
// <summary>
//   The activity logger version.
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
    /// The activity logger version.
    /// </summary>
    [Table("ActivityLoggerVersion")]
    public class ActivityLoggerVersion
    {
        /// <summary>
        /// Gets or sets the version.
        /// </summary>
        [Key]
        [Column(Order = 0)]
        public decimal Version { get; set; }

        /// <summary>
        /// Gets or sets the date.
        /// </summary>
        [Key]
        [Column(Order = 1)]
        public DateTime Date { get; set; }
    }
}