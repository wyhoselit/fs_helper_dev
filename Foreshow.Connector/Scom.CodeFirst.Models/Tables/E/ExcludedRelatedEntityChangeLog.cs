namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ExcludedRelatedEntityChangeLog")]
    public partial class ExcludedRelatedEntityChangeLog
    {
        public int ExcludedRelatedEntityChangeLogId { get; set; }

        public Guid RelationshipTypeId { get; set; }

        public Guid TargetTypeId { get; set; }
    }
}
