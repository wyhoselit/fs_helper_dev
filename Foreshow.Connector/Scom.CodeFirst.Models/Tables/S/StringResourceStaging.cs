namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("StringResourceStaging")]
    public partial class StringResourceStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid StringResourceId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string StringResourceName { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid ManagementPackId { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}
