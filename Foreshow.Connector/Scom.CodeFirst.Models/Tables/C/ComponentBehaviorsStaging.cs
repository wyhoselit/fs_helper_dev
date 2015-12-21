namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ComponentBehaviorsStaging")]
    public partial class ComponentBehaviorsStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid ComponentBehaviorId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 2)]
        public byte ComponentBehaviorAccessibility { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(256)]
        public string ComponentBehaviorName { get; set; }

        [Key]
        [Column(Order = 4)]
        public Guid ComponentBehaviorBehaviorTypeId { get; set; }

        [Key]
        [Column(Order = 5)]
        public Guid ComponentBehaviorComponentTypeId { get; set; }

        [Key]
        [Column(Order = 6)]
        public string ComponentBehaviorXml { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}
