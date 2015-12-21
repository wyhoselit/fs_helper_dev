namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("EntityChangeLogView")]
    public partial class EntityChangeLogView
    {
        [Key]
        [Column(Order = 0)]
        public long EntityChangeLogId { get; set; }

        [Key]
        [Column(Order = 1)]
        public byte ChangeType { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid EntityId { get; set; }

        [Key]
        [Column(Order = 3)]
        public Guid EntityTypeId { get; set; }

        public Guid? RelatedEntityId { get; set; }

        public Guid? RelationshipId { get; set; }

        public long? EntityTransactionLogId { get; set; }

        [Key]
        [Column(Order = 4)]
        public DateTime LastModified { get; set; }
    }
}
