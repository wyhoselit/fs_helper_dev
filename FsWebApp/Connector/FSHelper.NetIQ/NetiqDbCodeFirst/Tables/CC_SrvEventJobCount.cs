namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CC_SrvEventJobCount
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int RootMachineObjID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int SrvObjID { get; set; }

        public int? C1EventCount { get; set; }

        public int? C2EventCount { get; set; }

        public int? C3EventCount { get; set; }

        public int? C4EventCount { get; set; }

        public int? JobCount { get; set; }

        public virtual Object Object { get; set; }
    }
}
