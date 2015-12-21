namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class BehaviorType
    {
        public Guid BehaviorTypeId { get; set; }

        public Guid ManagementPackId { get; set; }

        public byte BehaviorTypeAccessibility { get; set; }

        [Required]
        [StringLength(256)]
        public string BehaviorTypeName { get; set; }

        public Guid? BehaviorTypeBase { get; set; }

        [Required]
        public string BehaviorTypeXml { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }
    }
}
