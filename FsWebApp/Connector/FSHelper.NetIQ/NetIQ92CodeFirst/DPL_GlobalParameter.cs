namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class DPL_GlobalParameter
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IDParam { get; set; }

        [StringLength(400)]
        public string ParamName { get; set; }

        public string ParamValue { get; set; }

        [MaxLength(8)]
        public byte[] tStamp { get; set; }
    }
}
