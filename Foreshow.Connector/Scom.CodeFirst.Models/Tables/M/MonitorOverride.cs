namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MonitorOverride")]
    public partial class MonitorOverride
    {
        public Guid MonitorOverrideId { get; set; }

        [Required]
        [StringLength(256)]
        public string OverrideName { get; set; }

        public Guid MonitorId { get; set; }

        public Guid OverrideableParameterId { get; set; }

        public Guid TypeContext { get; set; }

        public Guid? InstanceContext { get; set; }

        [Required]
        public string Value { get; set; }

        public bool Enforced { get; set; }

        public Guid ManagementPackId { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }
    }
}
