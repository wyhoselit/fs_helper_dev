namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("EnumType")]
    public partial class EnumType
    {
        public Guid EnumTypeId { get; set; }

        public Guid ManagementPackId { get; set; }

        [Required]
        [StringLength(256)]
        public string EnumTypeName { get; set; }

        public byte EnumTypeAccessibility { get; set; }

        public Guid? ParentEnumTypeId { get; set; }

        public bool Enabled { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public double? Ordinal { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }
    }
}
