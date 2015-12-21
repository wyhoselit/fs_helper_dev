namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("SecureReferenceStaging")]
    public partial class SecureReferenceStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid SecureReferenceId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string SecureReferenceName { get; set; }

        [Key]
        [Column(Order = 2)]
        public byte SecureReferenceAccessibility { get; set; }

        public Guid? SecureReferenceContext { get; set; }

        [Key]
        [Column(Order = 3)]
        public Guid ManagementPackId { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}
