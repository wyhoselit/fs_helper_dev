#region

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#endregion

namespace Foreshow.Helper.Status.Model
{
    [Table("EventEntry")]
    public class EventEntry
    {
        public int Id { get; set; }

        public DateTime? ActiveTime { get; set; }

        public int? Severity { get; set; }

        public DateTime? AckTime { get; set; }

        public bool? AckRequired { get; set; }

        public string Message { get; set; }

        public string Comment { get; set; }

        public DateTime? TimeStamp { get; set; }

        [StringLength(100)]
        public string ActorId { get; set; }

        public int? Quality { get; set; }

        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(100)]
        public string Area { get; set; }

        [StringLength(100)]
        public string ProfileName { get; set; }

        [StringLength(100)]
        public string DataSourceName { get; set; }

        [StringLength(750)]
        public string ItemPath { get; set; }

        public int? EventType { get; set; }
    }
}