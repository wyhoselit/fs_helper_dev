namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ParameterOverrides
    {
        [Key]
        public int overrideid { get; set; }

        public int entityid { get; set; }

        public int entitytype { get; set; }

        public int versid { get; set; }

        [Required]
        [StringLength(256)]
        public string actionkp { get; set; }

        [StringLength(256)]
        public string ksname { get; set; }

        [Required]
        [StringLength(40)]
        public string propname { get; set; }

        [Required]
        [StringLength(100)]
        public string proptype { get; set; }

        public int? objid { get; set; }

        public int status { get; set; }

        [MaxLength(8)]
        public byte[] valuestamp { get; set; }

        public int? parentjobid { get; set; }

        public int paramindex { get; set; }

        [StringLength(256)]
        public string ksgname { get; set; }

        [Column(TypeName = "timestamp")]
        [MaxLength(8)]
        [Timestamp]
        public byte[] rowstamp { get; set; }

        public int ismsaction { get; set; }
    }
}
