namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class AMComponents
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int MachineObjID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(10)]
        public string ComponentName { get; set; }

        public int? RetryCount { get; set; }

        public int? MaxRetryCount { get; set; }
    }
}
