// --------------------------------------------------------------------------------------------------------------------
// <copyright file="EventEntry.cs" company="">
//   
// </copyright>
// <summary>
//   The event entry.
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
    /// The event entry.
    /// </summary>
    [Table("EventEntry")]
    public class EventEntry
    {
        /// <summary>
        /// Gets or sets the id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the active time.
        /// </summary>
        public DateTime? ActiveTime { get; set; }

        /// <summary>
        /// Gets or sets the severity.
        /// </summary>
        public int? Severity { get; set; }

        /// <summary>
        /// Gets or sets the ack time.
        /// </summary>
        public DateTime? AckTime { get; set; }

        /// <summary>
        /// Gets or sets the ack required.
        /// </summary>
        public bool? AckRequired { get; set; }

        /// <summary>
        /// Gets or sets the message.
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Gets or sets the comment.
        /// </summary>
        public string Comment { get; set; }

        /// <summary>
        /// Gets or sets the time stamp.
        /// </summary>
        public DateTime? TimeStamp { get; set; }

        /// <summary>
        /// Gets or sets the actor id.
        /// </summary>
        [StringLength(100)]
        public string ActorId { get; set; }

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
        /// Gets or sets the item path.
        /// </summary>
        [StringLength(750)]
        public string ItemPath { get; set; }

        /// <summary>
        /// Gets or sets the event type.
        /// </summary>
        public int? EventType { get; set; }
    }
}