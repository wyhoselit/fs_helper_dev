namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("RelationshipTypeProperty")]
    public partial class RelationshipTypeProperty
    {
        [Key]
        public Guid RelationshipPropertyId { get; set; }

        public Guid RelationshipTypeId { get; set; }

        [Required]
        [StringLength(256)]
        public string RelationshipPropertyName { get; set; }

        public bool? IsCaseSensitive { get; set; }

        public byte PropertyType { get; set; }

        public int? PropertyLength { get; set; }

        public byte? PropertyScale { get; set; }

        [StringLength(128)]
        public string ColumnName { get; set; }

        public Guid ManagementPackId { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        [StringLength(255)]
        public string ModifiedBy { get; set; }

        public bool? Required { get; set; }

        public bool? Optimized { get; set; }

        public int? MinValue { get; set; }

        public int? MaxValue { get; set; }

        [StringLength(255)]
        public string RegEx { get; set; }

        public Guid? EnumTypeId { get; set; }

        [StringLength(2000)]
        public string DefaultValue { get; set; }

        public virtual RelationshipType RelationshipType { get; set; }
    }
}
