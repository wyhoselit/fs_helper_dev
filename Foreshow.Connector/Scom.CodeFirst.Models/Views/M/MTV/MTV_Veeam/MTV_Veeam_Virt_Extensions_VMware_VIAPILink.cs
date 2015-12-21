namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Veeam$Virt$Extensions$VMware$VIAPILink")]
    public partial class MTV_Veeam_Virt_Extensions_VMware_VIAPILink
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string id_10E0CE0B_2CE9_A571_7BBC_140DE26A8FE3 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string targetPort_9D4C82B7_DA02_83C9_E397_8A3EC1728615 { get; set; }

        [StringLength(256)]
        public string targetServer_28233C8B_2932_C510_4EAF_FF32F9556D2C { get; set; }

        [StringLength(256)]
        public string targetType_723FF0BB_E2EF_AE09_930A_D70110CFCCC4 { get; set; }

        [StringLength(256)]
        public string targetURL_08474DCE_D320_8A05_D921_E24FE6594188 { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
