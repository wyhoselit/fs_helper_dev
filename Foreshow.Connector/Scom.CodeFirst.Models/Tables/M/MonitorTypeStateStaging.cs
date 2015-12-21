namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MonitorTypeStateStaging")]
    public partial class MonitorTypeStateStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid MonitorTypeStateId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid MonitorTypeId { get; set; }

        public Guid? ManagementPackId { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(256)]
        public string MNTSName { get; set; }

        [Key]
        [Column(Order = 3)]
        public bool MNTSNoDetection { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}
