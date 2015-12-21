namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("EventView")]
    public partial class EventView
    {
        [Key]
        [Column(Order = 0)]
        public Guid Id { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid OriginalId { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid MonitoringObjectId { get; set; }

        [Key]
        [Column(Order = 3)]
        public Guid ClassId { get; set; }

        public string MonitoringObjectName { get; set; }

        [Key]
        [Column(Order = 4)]
        public string MonitoringObjectDisplayName { get; set; }

        public string MonitoringObjectPath { get; set; }

        [Key]
        [Column(Order = 5)]
        public string MonitoringObjectFullName { get; set; }

        [Key]
        [Column(Order = 6)]
        public Guid RuleId { get; set; }

        [Key]
        [Column(Order = 7)]
        public Guid PublisherId { get; set; }

        [Key]
        [Column(Order = 8)]
        [StringLength(255)]
        public string PublisherName { get; set; }

        [Key]
        [Column(Order = 9)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Number { get; set; }

        public Guid? EventNumberStringId { get; set; }

        public int? CategoryId { get; set; }

        public Guid? CategoryStringId { get; set; }

        [Key]
        [Column(Order = 10)]
        [StringLength(255)]
        public string User { get; set; }

        [StringLength(255)]
        public string Channel { get; set; }

        public int? LevelId { get; set; }

        public Guid? LevelStringId { get; set; }

        [Key]
        [Column(Order = 11)]
        [StringLength(400)]
        public string LoggingComputer { get; set; }

        public string EventData { get; set; }

        public string EventParameters { get; set; }

        [Key]
        [Column(Order = 12)]
        public DateTime TimeGenerated { get; set; }

        [Key]
        [Column(Order = 13)]
        public DateTime TimeAdded { get; set; }
    }
}
