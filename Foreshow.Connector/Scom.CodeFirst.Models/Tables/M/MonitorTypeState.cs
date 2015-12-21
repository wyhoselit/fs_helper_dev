namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MonitorTypeState")]
    public partial class MonitorTypeState
    {
        public Guid MonitorTypeStateId { get; set; }

        public Guid MonitorTypeId { get; set; }

        public Guid ManagementPackId { get; set; }

        [Required]
        [StringLength(256)]
        public string MNTSName { get; set; }

        public bool MNTSNoDetection { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }

        public virtual MonitorType MonitorType { get; set; }
    }
}
