namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class DeployedReference
    {
        [Key]
        [Column(Order = 0)]
        public Guid PackTransactionId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid ManagementPackIdSource { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid ManagementPackIdReffedBy { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastNodified { get; set; }

        public virtual DeployedManifest DeployedManifest { get; set; }
    }
}
