namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CC_Parameter
    {
        public int ParamID { get; set; }

        [Key]
        [StringLength(40)]
        public string ParamName { get; set; }

        [StringLength(10)]
        public string Format { get; set; }

        [StringLength(512)]
        public string ValueStr { get; set; }

        public int? ValueInt { get; set; }

        public double? ValueFloat { get; set; }

        public int? ValueDatetime { get; set; }
    }
}
