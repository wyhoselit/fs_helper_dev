namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_System$NetworkManagement$RedundancyGroup")]
    public partial class MTV_System_NetworkManagement_RedundancyGroup
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Description_2A4D97B9_31AD_14EA_53F8_736A61D55336 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string Key_71705487_8B39_282F_A381_4CA8FFBF5695 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public int? GroupNumber_762E1D2C_61D0_624D_60D9_44DF0B221C32 { get; set; }

        [StringLength(256)]
        public string VirtualIP_605B82B4_1019_E539_EBE2_3ACA0E7F9DFB { get; set; }

        [StringLength(256)]
        public string VirtualMAC_0E94FC63_736C_A00D_1AD6_25896AA3E59F { get; set; }
    }
}
