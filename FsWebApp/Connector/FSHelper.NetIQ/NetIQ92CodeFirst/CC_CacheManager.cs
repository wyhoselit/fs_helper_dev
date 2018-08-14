namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CC_CacheManager
    {
        [Key]
        public int CacheManagerID { get; set; }

        [Required]
        [StringLength(256)]
        public string Name { get; set; }

        public int Status { get; set; }

        [StringLength(1024)]
        public string Description { get; set; }

        [StringLength(512)]
        public string Version { get; set; }
    }
}
