namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ComponentImplementation
    {
        public Guid ComponentImplementationId { get; set; }

        public Guid ManagementPackId { get; set; }

        public byte ComponentImplementationAccessibility { get; set; }

        [Required]
        [StringLength(256)]
        public string ComponentImplementationName { get; set; }

        public Guid ComponentImplementationTypeId { get; set; }

        public string ComponentImplementationTarget { get; set; }

        public int ComponentImplementationPlatform { get; set; }

        [Required]
        public string ComponentImplementationXml { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }
    }
}
