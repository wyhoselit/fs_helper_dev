namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TypeProjection")]
    public partial class TypeProjection
    {
        public Guid TypeProjectionId { get; set; }

        [Required]
        [StringLength(256)]
        public string TypeProjectionName { get; set; }

        public Guid ManagementPackId { get; set; }

        public Guid TypeProjectionSeed { get; set; }

        public byte Accessibility { get; set; }

        public string ComponentXML { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        [StringLength(255)]
        public string ModifiedBy { get; set; }

        public virtual ManagedType ManagedType { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }
    }
}
