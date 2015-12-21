namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class MT_Connector
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public bool? Outgoing { get; set; }

        public bool? DiscoveryDataIsShared { get; set; }

        public bool? DiscoveryDataIsManaged { get; set; }

        [StringLength(256)]
        public string Description { get; set; }

        [StringLength(256)]
        public string Name { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public bool? Incoming { get; set; }

        [Required]
        [StringLength(256)]
        public string Id { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
