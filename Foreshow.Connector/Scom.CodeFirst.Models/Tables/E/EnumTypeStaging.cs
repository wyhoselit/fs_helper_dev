namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("EnumTypeStaging")]
    public partial class EnumTypeStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid EnumTypeId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(256)]
        public string EnumTypeName { get; set; }

        [Key]
        [Column(Order = 3)]
        public byte EnumTypeAccessibility { get; set; }

        public Guid? ParentEnumTypeId { get; set; }

        [Key]
        [Column(Order = 4)]
        public bool Enabled { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public double? Ordinal { get; set; }
    }
}
