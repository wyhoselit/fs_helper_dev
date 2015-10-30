// --------------------------------------------------------------------------------------------------------------------
// <copyright file="QualityType.cs" company="">
//   
// </copyright>
// <summary>
//   The quality type.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Status.Model
{
    #region

    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    #endregion

    /// <summary>
    /// The quality type.
    /// </summary>
    [Table("QualityType")]
    public class QualityType
    {
        /// <summary>
        /// Gets or sets the id.
        /// </summary>
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the quality.
        /// </summary>
        [Required]
        public string Quality { get; set; }

        /// <summary>
        /// Gets or sets the data entries.
        /// </summary>
        public virtual ICollection<DataEntry> DataEntries { get; set; }
    }
}