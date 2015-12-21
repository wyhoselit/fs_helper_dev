namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class MTV_Connector
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(256)]
        public string Description { get; set; }

        public bool? DiscoveryDataIsManaged { get; set; }

        public bool? DiscoveryDataIsShared { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string Id { get; set; }

        public bool? Incoming { get; set; }

        [StringLength(256)]
        public string Name { get; set; }

        public bool? Outgoing { get; set; }
    }
}
