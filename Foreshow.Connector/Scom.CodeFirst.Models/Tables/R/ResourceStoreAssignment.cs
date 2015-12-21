namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ResourceStoreAssignment")]
    public partial class ResourceStoreAssignment
    {
        [Key]
        [Column(Order = 0)]
        public Guid DeployItemId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid ResourceStoreId { get; set; }

        [Key]
        [Column(Order = 2)]
        public DateTime TimeAdded { get; set; }

        [Key]
        [Column(Order = 3)]
        public DateTime LastModified { get; set; }

        public virtual DeployItem DeployItem { get; set; }

        public virtual ResourceStore ResourceStore { get; set; }
    }
}
