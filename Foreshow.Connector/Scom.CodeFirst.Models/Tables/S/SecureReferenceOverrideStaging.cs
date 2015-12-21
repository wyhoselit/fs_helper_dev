namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("SecureReferenceOverrideStaging")]
    public partial class SecureReferenceOverrideStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid SecureReferenceOverrideId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string OverrideName { get; set; }

        public Guid? SecureReferenceId { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid TypeContext { get; set; }

        public Guid? InstanceContext { get; set; }

        [Key]
        [Column(Order = 3)]
        public string Value { get; set; }

        [Key]
        [Column(Order = 4)]
        public bool Enforced { get; set; }

        [Key]
        [Column(Order = 5)]
        public Guid ManagementPackId { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}
