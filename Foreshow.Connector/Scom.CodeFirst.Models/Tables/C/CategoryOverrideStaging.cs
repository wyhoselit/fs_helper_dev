namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CategoryOverrideStaging")]
    public partial class CategoryOverrideStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid CategoryOverrideId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string OverrideName { get; set; }

        [Key]
        [Column(Order = 2)]
        public byte CategoryId { get; set; }

        [Key]
        [Column(Order = 3)]
        public Guid TypeContext { get; set; }

        public Guid? InstanceContext { get; set; }

        [Key]
        [Column(Order = 4)]
        public string Value { get; set; }

        [Key]
        [Column(Order = 5)]
        public bool Enforced { get; set; }

        [Key]
        [Column(Order = 6)]
        public Guid ManagementPackId { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}
