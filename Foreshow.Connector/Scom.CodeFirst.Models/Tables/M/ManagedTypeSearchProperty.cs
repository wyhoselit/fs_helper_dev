namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ManagedTypeSearchProperty")]
    public partial class ManagedTypeSearchProperty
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

        [Key]
        [Column(Order = 3)]
        public DateTime TimeAdded { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }
    }
}
