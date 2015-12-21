namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("RelationshipGenericView")]
    public partial class RelationshipGenericView
    {
        [Key]
        [Column(Order = 0)]
        public Guid Id { get; set; }

        [Key]
        [Column(Order = 1)]
        public string SourceObjectFullName { get; set; }

        public string SourceObjectName { get; set; }

        public string SourceObjectPath { get; set; }

        [Key]
        [Column(Order = 2)]
        public string SourceObjectDisplayName { get; set; }

        [Key]
        [Column(Order = 3)]
        public Guid SourceObjectId { get; set; }

        [Key]
        [Column(Order = 4)]
        public Guid RelationshipId { get; set; }

        [Key]
        [Column(Order = 5)]
        public string TargetObjectFullName { get; set; }

        public string TargetObjectName { get; set; }

        public string TargetObjectPath { get; set; }

        [Key]
        [Column(Order = 6)]
        public string TargetObjectDisplayName { get; set; }

        [Key]
        [Column(Order = 7)]
        public Guid TargetObjectId { get; set; }

        [Key]
        [Column(Order = 8)]
        public bool IsDeleted { get; set; }

        [Key]
        [Column(Order = 9)]
        public DateTime LastModified { get; set; }
    }
}
