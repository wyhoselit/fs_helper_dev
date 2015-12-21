namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("OverrideableParameterStaging")]
    public partial class OverrideableParameterStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid OverrideableParameterId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string OverrideableParameterName { get; set; }

        public Guid? ModuleTypeId { get; set; }

        public Guid? MonitorTypeId { get; set; }

        public Guid? ManagementPackId { get; set; }

        public string Xpath { get; set; }

        [Key]
        [Column(Order = 2)]
        public byte OPType { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}
