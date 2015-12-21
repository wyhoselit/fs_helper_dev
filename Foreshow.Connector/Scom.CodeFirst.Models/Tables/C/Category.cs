namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Category")]
    public partial class Category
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

        [Key]
        [Column(Order = 4)]
        public DateTime TimeAdded { get; set; }

        [Key]
        [Column(Order = 5)]
        public DateTime LastModified { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }
    }
}
