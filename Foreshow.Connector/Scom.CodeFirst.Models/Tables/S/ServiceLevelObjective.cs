namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ServiceLevelObjective")]
    public partial class ServiceLevelObjective
    {
        public Guid ServiceLevelObjectiveId { get; set; }

        [Required]
        [StringLength(256)]
        public string ServiceLevelObjectiveName { get; set; }

        public byte ServiceLevelObjectiveType { get; set; }

        public Guid ManagementPackId { get; set; }

        public Guid ConfigurationGroupId { get; set; }

        public Guid Target { get; set; }

        public byte Accessibility { get; set; }

        public string ConfigurationXML { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }
    }
}
