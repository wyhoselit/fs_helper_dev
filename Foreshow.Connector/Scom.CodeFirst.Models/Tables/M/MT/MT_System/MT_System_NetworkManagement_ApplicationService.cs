namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$ApplicationService")]
    public partial class MT_System_NetworkManagement_ApplicationService
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Description_E7EA3B1A_AE02_8090_1090_C2F5BE5F6D0E { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [Required]
        [StringLength(256)]
        public string Key_6B335AD3_7438_BD35_BC2B_CC792CCE070D { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string ServiceKey_43E7C21C_D873_B827_B190_B919D5B798B9 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
