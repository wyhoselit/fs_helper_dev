namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ObjectDeletionStaging")]
    public partial class ObjectDeletionStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid Id { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(100)]
        public string ObjectType { get; set; }

        public Guid? ParentId { get; set; }

        [Key]
        [Column(Order = 3)]
        public bool RecursiveDelete { get; set; }
    }
}
