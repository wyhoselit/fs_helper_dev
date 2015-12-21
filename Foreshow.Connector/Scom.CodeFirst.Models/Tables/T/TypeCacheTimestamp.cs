namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TypeCacheTimestamp
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(255)]
        public string CacheTypeName { get; set; }

        [Key]
        [Column(Order = 1)]
        public DateTime LastModified { get; set; }
    }
}
