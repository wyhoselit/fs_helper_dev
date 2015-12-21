namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("EventInsertView")]
    public partial class EventInsertView
    {
        [Key]
        [Column(Order = 0)]
        public Guid EventId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid EventOriginalId { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int BaseManagedEntityInternalId { get; set; }

        [Key]
        [Column(Order = 3)]
        public Guid RuleId { get; set; }

        [Key]
        [Column(Order = 4)]
        public Guid PublisherId { get; set; }

        [Key]
        [Column(Order = 5)]
        [StringLength(255)]
        public string PublisherName { get; set; }

        [Key]
        [Column(Order = 6)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int FullNumber { get; set; }

        [Key]
        [Column(Order = 7)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Number { get; set; }

        public int? Category { get; set; }

        [Key]
        [Column(Order = 8)]
        [StringLength(255)]
        public string User { get; set; }

        [StringLength(255)]
        public string Channel { get; set; }

        public int? Level { get; set; }

        [Key]
        [Column(Order = 9)]
        [StringLength(400)]
        public string LoggingComputer { get; set; }

        public string EventData { get; set; }

        public string EventParameters { get; set; }

        [Key]
        [Column(Order = 10)]
        public DateTime TimeGenerated { get; set; }

        [Key]
        [Column(Order = 11)]
        public DateTime TimeAdded { get; set; }
    }
}
