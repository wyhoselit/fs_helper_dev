// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SeverityType.cs" company="">
//   
// </copyright>
// <summary>
//   The severity type.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Status.Model
{
    #region

    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    #endregion

    /// <summary>
    /// The severity type.
    /// </summary>
    [Table("SeverityType")]
    public class SeverityType
    {
        /// <summary>
        /// Gets or sets the id.
        /// </summary>
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the severity.
        /// </summary>
        [Required]
        public string Severity { get; set; }
    }
}