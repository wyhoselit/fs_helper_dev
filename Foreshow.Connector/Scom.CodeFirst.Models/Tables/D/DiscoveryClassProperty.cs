namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DiscoveryClassProperty")]
    public partial class DiscoveryClassProperty
    {
        public long DiscoveryClassPropertyId { get; set; }

        public Guid DiscoveryClassId { get; set; }

        public Guid DiscoveryId { get; set; }

        public int DiscoveryPropertyOrder { get; set; }

        public Guid ManagementPackId { get; set; }

        public Guid ManagedTypePropertyId { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }
    }
}
