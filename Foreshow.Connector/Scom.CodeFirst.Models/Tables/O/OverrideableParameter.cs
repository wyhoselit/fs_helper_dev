namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("OverrideableParameter")]
    public partial class OverrideableParameter
    {
        public Guid OverrideableParameterId { get; set; }

        [Required]
        [StringLength(256)]
        public string OverrideableParameterName { get; set; }

        public Guid? ModuleTypeId { get; set; }

        public Guid? MonitorTypeId { get; set; }

        public Guid? ManagementPackId { get; set; }

        public string Xpath { get; set; }

        public byte OPType { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }

        public virtual ModuleType ModuleType { get; set; }

        public virtual MonitorType MonitorType { get; set; }
    }
}
