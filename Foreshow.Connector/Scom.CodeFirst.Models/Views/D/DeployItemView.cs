namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DeployItemView")]
    public partial class DeployItemView
    {
        public Guid? DeployItemId { get; set; }

        [Key]
        [Column(Order = 0)]
        [StringLength(256)]
        public string MPName { get; set; }

        [StringLength(128)]
        public string DeploymentStatus { get; set; }

        public int? DeploymentStatusId { get; set; }

        [StringLength(128)]
        public string EntityName { get; set; }

        [Key]
        [Column(Order = 1)]
        public DateTime ImportTime { get; set; }

        public DateTime? DeploymentCompleted { get; set; }

        [Column(TypeName = "xml")]
        public string TriggeringElement { get; set; }
    }
}
