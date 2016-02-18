namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CC_ViewCCSG_Modtime
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int VSGID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Type { get; set; }

        public int? ModificationTime_Server { get; set; }

        public int? ModificationTime_Event { get; set; }

        public int? ModificationTime_Job { get; set; }

        public int? ReservedInteger1 { get; set; }
    }
}
