namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$Windows$ComputerNetworkAdapter_Log")]
    public partial class MT_Microsoft_Windows_ComputerNetworkAdapter_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_DHCPEnabled_12C2EB1F_8EF9_CA7D_0D01_6FDEF12F2E1A { get; set; }

        [StringLength(256)]
        public string Post_DHCPEnabled_12C2EB1F_8EF9_CA7D_0D01_6FDEF12F2E1A { get; set; }

        [StringLength(256)]
        public string Pre_DHCPServer_E7407964_0AA0_4575_2262_48EC4153B0E6 { get; set; }

        [StringLength(256)]
        public string Post_DHCPServer_E7407964_0AA0_4575_2262_48EC4153B0E6 { get; set; }

        [StringLength(256)]
        public string Pre_IPAddress_F0AF5873_82A9_8209_5010_F5EE90CDF9FD { get; set; }

        [StringLength(256)]
        public string Post_IPAddress_F0AF5873_82A9_8209_5010_F5EE90CDF9FD { get; set; }

        [StringLength(256)]
        public string Pre_ServiceName_F6241C3E_96A7_C8E3_6E14_4915550E7014 { get; set; }

        [StringLength(256)]
        public string Post_ServiceName_F6241C3E_96A7_C8E3_6E14_4915550E7014 { get; set; }

        [StringLength(64)]
        public string Pre_MACAddress_BBDEC53A_409C_7DBF_05E9_8CA3A6CE2986 { get; set; }

        [StringLength(64)]
        public string Post_MACAddress_BBDEC53A_409C_7DBF_05E9_8CA3A6CE2986 { get; set; }

        [StringLength(256)]
        public string Pre_AdapterType_E398B4F3_BAFE_737C_C6E2_C155D00BB1E2 { get; set; }

        [StringLength(256)]
        public string Post_AdapterType_E398B4F3_BAFE_737C_C6E2_C155D00BB1E2 { get; set; }

        [StringLength(256)]
        public string Pre_DeviceID_B40F93C8_29A5_BD3B_6BF3_849F5F1C7C83 { get; set; }

        [StringLength(256)]
        public string Post_DeviceID_B40F93C8_29A5_BD3B_6BF3_849F5F1C7C83 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_PerfmonInstance_F888AD15_F79E_ED46_9902_EBFC515E0B29 { get; set; }

        [StringLength(256)]
        public string Post_PerfmonInstance_F888AD15_F79E_ED46_9902_EBFC515E0B29 { get; set; }

        [StringLength(256)]
        public string Pre_IPSubnet_F6CC45B3_D93E_CCC9_EED1_2FD31580D330 { get; set; }

        [StringLength(256)]
        public string Post_IPSubnet_F6CC45B3_D93E_CCC9_EED1_2FD31580D330 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_Index_D1961C43_B5EA_5771_1487_472E7F3E674B { get; set; }

        [StringLength(256)]
        public string Post_Index_D1961C43_B5EA_5771_1487_472E7F3E674B { get; set; }

        [StringLength(256)]
        public string Pre_Manufacturer_80469B4C_7F1D_77C7_BF62_822E8941A99F { get; set; }

        [StringLength(256)]
        public string Post_Manufacturer_80469B4C_7F1D_77C7_BF62_822E8941A99F { get; set; }

        [StringLength(256)]
        public string Pre_DNSDomain_D2B3B342_32DE_72F1_3E79_B4F94CF35B62 { get; set; }

        [StringLength(256)]
        public string Post_DNSDomain_D2B3B342_32DE_72F1_3E79_B4F94CF35B62 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
