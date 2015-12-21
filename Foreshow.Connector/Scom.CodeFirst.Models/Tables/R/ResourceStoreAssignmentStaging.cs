namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ResourceStoreAssignmentStaging")]
    public partial class ResourceStoreAssignmentStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid DeployItemId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid ResourceStoreId { get; set; }
    }
}
