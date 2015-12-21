namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("BehaviorTypesStaging")]
    public partial class BehaviorTypesStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid BehaviorTypeId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 2)]
        public byte BehaviorTypeAccessibility { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(256)]
        public string BehaviorTypeName { get; set; }

        public Guid? BehaviorTypeBase { get; set; }

        [Key]
        [Column(Order = 4)]
        public string BehaviorTypeXml { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}
