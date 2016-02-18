namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MachineMntHistory")]
    public partial class MachineMntHistory
    {
        [Key]
        public int MntHID { get; set; }

        public int MCMachineObjID { get; set; }

        [MaxLength(85)]
        public byte[] UserID { get; set; }

        [StringLength(128)]
        public string MCMachineName { get; set; }

        [StringLength(40)]
        public string Operation { get; set; }

        public int? LogTime { get; set; }

        public int MntType { get; set; }

        public int MntLevel { get; set; }
    }
}
