namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DeployedResourceStaging")]
    public partial class DeployedResourceStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid ResourceId { get; set; }

        [Key]
        [Column(Order = 1)]
        public string ResourceName { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid PackTransactionId { get; set; }

        [StringLength(256)]
        public string FileName { get; set; }

        [StringLength(256)]
        public string ResourceCategory { get; set; }

        public byte[] ResourceValue { get; set; }

        public DateTime? FileCreationDate { get; set; }

        public DateTime? FileModifiedDate { get; set; }
    }
}
