namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ComponentBehavior
    {
        public Guid ComponentBehaviorId { get; set; }

        public Guid ManagementPackId { get; set; }

        public byte ComponentBehaviorAccessibility { get; set; }

        [Required]
        [StringLength(256)]
        public string ComponentBehaviorName { get; set; }

        public Guid ComponentBehaviorBehaviorTypeId { get; set; }

        public Guid ComponentBehaviorComponentTypeId { get; set; }

        [Required]
        public string ComponentBehaviorXml { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }
    }
}
