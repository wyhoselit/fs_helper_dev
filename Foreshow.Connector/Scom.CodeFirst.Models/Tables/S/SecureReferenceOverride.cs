namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("SecureReferenceOverride")]
    public partial class SecureReferenceOverride
    {
        public Guid SecureReferenceOverrideId { get; set; }

        [Required]
        [StringLength(256)]
        public string OverrideName { get; set; }

        public Guid? SecureReferenceId { get; set; }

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
