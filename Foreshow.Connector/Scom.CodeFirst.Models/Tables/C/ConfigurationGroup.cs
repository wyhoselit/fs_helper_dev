namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ConfigurationGroup")]
    public partial class ConfigurationGroup
    {
        public Guid ConfigurationGroupId { get; set; }

        [Required]
        [StringLength(256)]
        public string ConfigurationGroupName { get; set; }

        public Guid ManagementPackId { get; set; }

        public Guid Target { get; set; }

        public byte Accessibility { get; set; }

        public Guid? Context { get; set; }

        public Guid? ContextInstance { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }
    }
}
