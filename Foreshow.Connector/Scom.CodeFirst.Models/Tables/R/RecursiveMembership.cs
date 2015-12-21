namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("RecursiveMembership")]
    public partial class RecursiveMembership
    {
        [Key]
        [Column(Order = 0)]
        public Guid ContainerEntityId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid ContainedEntityId { get; set; }

        public int Depth { get; set; }

        public int PathCount { get; set; }

        public DateTime LastModified { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity1 { get; set; }
    }
}
