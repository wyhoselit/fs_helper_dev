namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MSDesignation")]
    public partial class MSDesignation
    {
        [Key]
        [Column(Order = 0)]
        public int MCID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int MachineObjID { get; set; }

        public int? PrimaryMSID { get; set; }

        public int? SecondaryMSID { get; set; }

        [StringLength(255)]
        public string PrimaryMSNameSpecifiedAtAgent { get; set; }

        [StringLength(255)]
        public string SecondaryMSNameSpecifiedAtAgent { get; set; }
    }
}
