namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DeploySequenceView")]
    public partial class DeploySequenceView
    {
        [Key]
        [Column(Order = 0)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string MPName { get; set; }

        [StringLength(20)]
        public string MPVersion { get; set; }

        [StringLength(32)]
        public string MPKeyToken { get; set; }

        [StringLength(128)]
        public string DeploymentStatus { get; set; }

        public int? DeploymentStatusId { get; set; }

        [Key]
        [Column(Order = 2)]
        public DateTime ImportTime { get; set; }

        public DateTime? DeploymentCompleted { get; set; }
    }
}
