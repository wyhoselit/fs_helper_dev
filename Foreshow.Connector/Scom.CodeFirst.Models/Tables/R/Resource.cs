namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Resource")]
    public partial class Resource
    {
        [Key]
        [Column(Order = 0)]
        public Guid ResourceId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string ResourceName { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 3)]
        public byte Accessibility { get; set; }

        [Key]
        [Column(Order = 4)]
        public byte ResourceType { get; set; }

        [StringLength(2000)]
        public string QualifiedName { get; set; }

        [StringLength(256)]
        public string MimeType { get; set; }

        public string ResourceDependencies { get; set; }

        [Key]
        [Column(Order = 5)]
        public bool HasNullStream { get; set; }

        [StringLength(256)]
        public string FileName { get; set; }

        public DateTime? FileCreationDate { get; set; }

        public DateTime? FileModifiedDate { get; set; }

        public byte[] ResourceValue { get; set; }

        [Key]
        [Column(Order = 6)]
        public DateTime TimeAdded { get; set; }

        [Key]
        [Column(Order = 7)]
        public DateTime LastModified { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }
    }
}
