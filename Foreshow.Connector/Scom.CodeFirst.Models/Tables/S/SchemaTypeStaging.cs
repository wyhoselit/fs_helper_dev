namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("SchemaTypeStaging")]
    public partial class SchemaTypeStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid SchemaTypeId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(256)]
        public string SchemaTypeName { get; set; }

        [Key]
        [Column(Order = 3)]
        public byte SchemaTypeAccessibility { get; set; }

        public string SchemaTypeXSD { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}
