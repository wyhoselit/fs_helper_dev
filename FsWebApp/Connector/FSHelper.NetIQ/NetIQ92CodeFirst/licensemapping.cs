namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("licensemapping")]
    public partial class licensemapping
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int id { get; set; }

        [StringLength(128)]
        public string String1 { get; set; }

        [StringLength(128)]
        public string String2 { get; set; }

        [StringLength(128)]
        public string String3 { get; set; }

        [StringLength(128)]
        public string String4 { get; set; }

        [StringLength(128)]
        public string String5 { get; set; }

        [StringLength(128)]
        public string String6 { get; set; }

        [StringLength(128)]
        public string String7 { get; set; }

        [StringLength(128)]
        public string String8 { get; set; }
    }
}
