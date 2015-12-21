namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ComponentType
    {
        public Guid ComponentTypeId { get; set; }

        public Guid ManagementPackId { get; set; }

        public byte ComponentTypeAccessibility { get; set; }

        [Required]
        [StringLength(256)]
        public string ComponentTypeName { get; set; }

        public Guid? ComponentTypeBase { get; set; }

        public string ComponentTypeTarget { get; set; }

        [StringLength(256)]
        public string ComponentTypeLifetime { get; set; }

        [Required]
        public string ComponentTypeXml { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }
    }
}
