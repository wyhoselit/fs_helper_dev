namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ComponentTypesStaging")]
    public partial class ComponentTypesStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid ComponentTypeId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 2)]
        public byte ComponentTypeAccessibility { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(256)]
        public string ComponentTypeName { get; set; }

        public Guid? ComponentTypeBase { get; set; }

        public string ComponentTypeTarget { get; set; }

        [StringLength(256)]
        public string ComponentTypeLifetime { get; set; }

        [Key]
        [Column(Order = 4)]
        public string ComponentTypeXml { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}
