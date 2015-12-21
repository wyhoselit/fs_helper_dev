namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DiscoverySourceToTypedManagedEntity")]
    public partial class DiscoverySourceToTypedManagedEntity
    {
        [Key]
        [Column(Order = 0)]
        public Guid DiscoverySourceId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid TypedManagedEntityId { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime TimeGenerated { get; set; }

        public virtual DiscoverySource DiscoverySource { get; set; }

        public virtual TypedManagedEntity TypedManagedEntity { get; set; }
    }
}
