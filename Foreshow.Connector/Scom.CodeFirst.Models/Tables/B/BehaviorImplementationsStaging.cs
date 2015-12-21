namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("BehaviorImplementationsStaging")]
    public partial class BehaviorImplementationsStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid BehaviorImplementationId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 2)]
        public byte BehaviorImplementationAccessibility { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(256)]
        public string BehaviorImplementationName { get; set; }

        [Key]
        [Column(Order = 4)]
        public Guid BehaviorImplementationTypeId { get; set; }

        [Key]
        [Column(Order = 5)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int BehaviorImplementationPlatform { get; set; }

        [Key]
        [Column(Order = 6)]
        public string BehaviorImplementationXml { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}
