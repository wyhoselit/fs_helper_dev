namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("PendingSdkDataSource")]
    public partial class PendingSdkDataSource
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [Key]
        [Column(Order = 1)]
        public string ObjectData { get; set; }

        [Key]
        [Column(Order = 2)]
        public byte ObjectType { get; set; }

        [Key]
        [Column(Order = 3, TypeName = "timestamp")]
        [MaxLength(8)]
        [Timestamp]
        public byte[] TimestampAdded { get; set; }

        [Key]
        [Column(Order = 4)]
        public DateTime LastModified { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
