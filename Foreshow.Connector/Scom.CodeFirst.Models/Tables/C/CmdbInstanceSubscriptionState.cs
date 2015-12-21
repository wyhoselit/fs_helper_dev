namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CmdbInstanceSubscriptionState")]
    public partial class CmdbInstanceSubscriptionState
    {
        [Key]
        [Column(Order = 0)]
        public Guid RuleId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid TypeId { get; set; }

        public Guid? RelationshipTypeId { get; set; }

        public Guid? RelatedTypeId { get; set; }

        public long? State { get; set; }

        public long? EventCount { get; set; }

        public string ErrorMessage { get; set; }

        [Key]
        [Column(Order = 2)]
        public DateTime LastModified { get; set; }

        public long? LastNonZeroEventCount { get; set; }

        public DateTime? LastNonZeroEventCountLastModified { get; set; }

        public string LastErrorMessage { get; set; }

        public DateTime? LastErrorMessageLastModified { get; set; }

        [Key]
        [Column(Order = 3)]
        public bool IsPeriodicQueryEvent { get; set; }

        public virtual ManagedType ManagedType { get; set; }

        public virtual RelationshipType RelationshipType { get; set; }

        public virtual Rule Rule { get; set; }
    }
}
