namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ComponentOverride
    {
        public Guid ComponentOverrideId { get; set; }

        public Guid ManagementPackId { get; set; }

        [Required]
        [StringLength(256)]
        public string ComponentOverrideName { get; set; }

        public Guid ComponentOverrideTypeId { get; set; }

        public string ComponentOverrideContext { get; set; }

        [Required]
        public string ComponentOverrideXml { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }
    }
}
