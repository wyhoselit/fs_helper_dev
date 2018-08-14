namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CC_MGServer
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int LocalMGID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int SrvObjID { get; set; }

        public int RootMachineObjID { get; set; }

        public int? ModificationTime { get; set; }

        public int? ModificationTime_Event { get; set; }

        public int? ModificationTime_Job { get; set; }

        public virtual CC_ManagementGroup CC_ManagementGroup { get; set; }

        public virtual Object Object { get; set; }

        public virtual Object Object1 { get; set; }
    }
}
