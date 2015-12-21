namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("RelatedEntityChangeLog")]
    public partial class RelatedEntityChangeLog
    {
        public long RelatedEntityChangeLogId { get; set; }

        public long? EntityChangeLogId { get; set; }

        public Guid EntityId { get; set; }

        public Guid EntityTypeId { get; set; }

        public Guid? RelatedEntityId { get; set; }

        public long? EntityTransactionLogId { get; set; }

        public DateTime LastModified { get; set; }

        public bool RECLRowForInstance { get; set; }

        public bool RECLRowForRelationship { get; set; }

        public bool RowMovedToECLForInstance { get; set; }

        public bool RowMovedToECLForRelationship { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }

        public virtual EntityTransactionLog EntityTransactionLog { get; set; }
    }
}
