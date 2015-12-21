namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CategoryStaging")]
    public partial class CategoryStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid CategoryId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string CategoryName { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid ManagementPackId { get; set; }

        public Guid? CategoryTarget { get; set; }

        [StringLength(256)]
        public string CategoryManagementPackName { get; set; }

        [StringLength(256)]
        public string CategoryManagementPackVersion { get; set; }

        [StringLength(256)]
        public string CategoryManagementPackPublicKeyToken { get; set; }

        [Key]
        [Column(Order = 3)]
        public Guid CategoryValue { get; set; }
    }
}
