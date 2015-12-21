namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class BehaviorImplementation
    {
        public Guid BehaviorImplementationId { get; set; }

        public Guid ManagementPackId { get; set; }

        public byte BehaviorImplementationAccessibility { get; set; }

        [Required]
        [StringLength(256)]
        public string BehaviorImplementationName { get; set; }

        public Guid BehaviorImplementationTypeId { get; set; }

        public int BehaviorImplementationPlatform { get; set; }

        [Required]
        public string BehaviorImplementationXml { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }
    }
}
