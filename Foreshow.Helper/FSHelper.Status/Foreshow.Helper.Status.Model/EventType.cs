// --------------------------------------------------------------------------------------------------------------------
// <copyright file="EventType.cs" company="">
//   
// </copyright>
// <summary>
//   The event type.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Status.Model
{
    #region

    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    #endregion

    /// <summary>
    /// The event type.
    /// </summary>
    [Table("EventType")]
    public class EventType
    {
        /// <summary>
        /// Gets or sets the id.
        /// </summary>
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the event.
        /// </summary>
        [Required]
        public string Event { get; set; }
    }
}