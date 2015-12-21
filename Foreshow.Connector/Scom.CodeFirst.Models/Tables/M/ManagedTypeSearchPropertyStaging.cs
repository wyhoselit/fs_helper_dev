namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ManagedTypeSearchPropertyStaging")]
    public partial class ManagedTypeSearchPropertyStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid ManagedTypeId { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid ManagedTypePropertyId { get; set; }

        [StringLength(256)]
        public string FilterName { get; set; }
    }
}
