namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CCSMV_ServerForTree
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int SrvObjID { get; set; }

        public int InsertionTime { get; set; }

        public int? ReservedInteger1 { get; set; }

        [StringLength(256)]
        public string ReservedString1 { get; set; }
    }
}
