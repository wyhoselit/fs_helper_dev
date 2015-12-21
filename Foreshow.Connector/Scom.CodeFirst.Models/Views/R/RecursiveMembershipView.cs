namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("RecursiveMembershipView")]
    public partial class RecursiveMembershipView
    {
        [Key]
        [Column(Order = 0)]
        public Guid ContainerEntityId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid ContainedEntityId { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Depth { get; set; }

        [Key]
        [Column(Order = 3)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int PathCount { get; set; }

        [Key]
        [Column(Order = 4)]
        public DateTime LastModified { get; set; }
    }
}
