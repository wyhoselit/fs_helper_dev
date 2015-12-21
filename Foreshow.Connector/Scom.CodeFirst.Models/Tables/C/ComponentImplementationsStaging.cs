namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ComponentImplementationsStaging")]
    public partial class ComponentImplementationsStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid ComponentImplementationId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 2)]
        public byte ComponentImplementationAccessibility { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(256)]
        public string ComponentImplementationName { get; set; }

        [Key]
        [Column(Order = 4)]
        public Guid ComponentImplementationTypeId { get; set; }

        public string ComponentImplementationTarget { get; set; }

        [Key]
        [Column(Order = 5)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ComponentImplementationPlatform { get; set; }

        [Key]
        [Column(Order = 6)]
        public string ComponentImplementationXml { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}
