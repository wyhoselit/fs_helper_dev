namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Dell$Server$NetworkInterfaceUnit")]
    public partial class MTV_Dell_Server_NetworkInterfaceUnit
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string FamilyVersion_F005CF19_1848_C405_3067_8BCCBEEA0809 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string ID_77002042_44C7_62BC_6F6B_E845A9118D07 { get; set; }

        [StringLength(256)]
        public string IPv4Address_9549FF27_A642_5B16_7111_3AD98F300323 { get; set; }

        [StringLength(256)]
        public string IPv6Address_BB72E54B_D2FA_BAD5_4B40_345B5CE84107 { get; set; }

        [StringLength(256)]
        public string LinkDuplexMode_A0D74D01_AEAE_3F2D_B796_72F0AAFEA8BD { get; set; }

        [StringLength(256)]
        public string LinkSpeed_B2147A64_269F_B4DE_03C5_D4F0F3DEF50B { get; set; }

        [StringLength(256)]
        public string MediaType_292EC5A9_6198_E761_823E_A6BEE08B10A9 { get; set; }

        [StringLength(256)]
        public string NICMode_1386F0FC_9051_23B7_DAD0_8EEBA0BE07ED { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string PermanentMACAddress_2747AD32_2C4E_91FE_4EA7_7068F36BC9F9 { get; set; }

        [StringLength(256)]
        public string ProductName_6AF1B9A4_A208_633E_9F7A_A85A631B42AE { get; set; }

        [StringLength(256)]
        public string VendorName_1C5FCFD5_9E3B_0CAB_6383_BF2416778149 { get; set; }

        [StringLength(256)]
        public string VirtualMACAddress_A2C16A4E_65FF_3F12_A656_041364603E95 { get; set; }

        [StringLength(256)]
        public string ID_F9ECBA4E_4707_1C9C_2CEC_F8DADDB9CBA2 { get; set; }

        [StringLength(256)]
        public string UID_13146A0F_BAF2_6D95_6F4D_976B40AD1DFB { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
