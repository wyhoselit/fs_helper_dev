namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ComponentReferencesStaging")]
    public partial class ComponentReferencesStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid ComponentReferenceId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 2)]
        public byte ComponentReferenceAccessibility { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(256)]
        public string ComponentReferenceName { get; set; }

        [Key]
        [Column(Order = 4)]
        public Guid ComponentReferenceTypeId { get; set; }

        [Key]
        [Column(Order = 5)]
        public Guid ComponentReferenceParent { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}
