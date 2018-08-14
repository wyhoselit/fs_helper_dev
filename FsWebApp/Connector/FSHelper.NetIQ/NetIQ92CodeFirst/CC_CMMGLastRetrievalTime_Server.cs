namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CC_CMMGLastRetrievalTime_Server
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int LocalMGID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int CacheManagerID { get; set; }

        public int LastRetrievalTime_Server { get; set; }

        public int FullRetrievalRequired_Server { get; set; }

        public int MyLastVSGModRefreshTime_Server { get; set; }

        public int? ReservedInteger1 { get; set; }

        public int? ReservedInteger2 { get; set; }

        public virtual CC_ManagementGroup CC_ManagementGroup { get; set; }
    }
}
