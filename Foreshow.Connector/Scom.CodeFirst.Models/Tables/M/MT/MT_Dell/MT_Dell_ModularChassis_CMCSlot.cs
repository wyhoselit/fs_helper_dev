namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Dell$ModularChassis$CMCSlot")]
    public partial class MT_Dell_ModularChassis_CMCSlot
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string FormFactor_5AF4AA0B_AF6F_1613_5A3B_5E9EA396E9F4 { get; set; }

        [StringLength(256)]
        public string ServiceTag_2B4A0D0B_ED77_156A_F8D2_E67DC00FCAC0 { get; set; }

        [Required]
        [StringLength(256)]
        public string PrimarySlot_9256C64A_2B86_953A_8107_666D559CC815 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string PowerStatus_E1CAC70B_2C4E_62AF_C311_949423C688E6 { get; set; }

        [StringLength(256)]
        public string ExtensionSlot_751EF7E0_EC3D_55D7_48E2_E2810CAFD7EF { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
