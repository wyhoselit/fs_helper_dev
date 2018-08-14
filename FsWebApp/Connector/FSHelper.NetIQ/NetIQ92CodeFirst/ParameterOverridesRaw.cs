namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ParameterOverridesRaw")]
    public partial class ParameterOverridesRaw
    {
        [Key]
        public int RawPropID { get; set; }

        [StringLength(513)]
        public string ksname { get; set; }

        [StringLength(40)]
        public string propname { get; set; }

        [StringLength(100)]
        public string proptype { get; set; }

        public int? status { get; set; }

        public int? paramindex { get; set; }

        [StringLength(256)]
        public string ksgname { get; set; }
    }
}
