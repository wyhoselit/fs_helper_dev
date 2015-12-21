namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$Windows$Server$2008$R2$OperatingSystem")]
    public partial class MT_Microsoft_Windows_Server_2008_R2_OperatingSystem
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string PowerPlan_68EE198F_ABF0_E151_D754_A2DAB9C44C23 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
