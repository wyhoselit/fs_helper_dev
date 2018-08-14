namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("licensesum")]
    public partial class licensesum
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int id { get; set; }

        public int qty { get; set; }

        public int expiration { get; set; }

        [StringLength(20)]
        public string viewname { get; set; }

        [StringLength(255)]
        public string displayname { get; set; }

        public int status { get; set; }
    }
}
