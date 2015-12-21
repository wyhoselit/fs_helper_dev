namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Dell$WindowsServer$EnrichedNetworkInterfaceUnit_Log")]
    public partial class MT_Dell_WindowsServer_EnrichedNetworkInterfaceUnit_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_iSoECapable_5D600DFE_F519_2660_2585_4EBA2613F375 { get; set; }

        [StringLength(256)]
        public string Post_iSoECapable_5D600DFE_F519_2660_2585_4EBA2613F375 { get; set; }

        [StringLength(256)]
        public string Pre_index_47F953D9_A7DC_4D5F_9928_423D8940E1A8 { get; set; }

        [StringLength(256)]
        public string Post_index_47F953D9_A7DC_4D5F_9928_423D8940E1A8 { get; set; }

        [StringLength(256)]
        public string Pre_Speed_1262ADA1_5C8D_0C14_4837_221FBDA82D9F { get; set; }

        [StringLength(256)]
        public string Post_Speed_1262ADA1_5C8D_0C14_4837_221FBDA82D9F { get; set; }

        [StringLength(256)]
        public string Pre_Description_F8778B77_8A36_14C6_9F78_35BCB9CDA67F { get; set; }

        [StringLength(256)]
        public string Post_Description_F8778B77_8A36_14C6_9F78_35BCB9CDA67F { get; set; }

        [StringLength(256)]
        public string Pre_ip_15FF3B4A_17C5_681F_5DA4_CA3A733C0A29 { get; set; }

        [StringLength(256)]
        public string Post_ip_15FF3B4A_17C5_681F_5DA4_CA3A733C0A29 { get; set; }

        [StringLength(256)]
        public string Pre_MTU_675E59E6_7C93_3083_CF31_FA2AC42FA226 { get; set; }

        [StringLength(256)]
        public string Post_MTU_675E59E6_7C93_3083_CF31_FA2AC42FA226 { get; set; }

        [StringLength(256)]
        public string Pre_FCoECapable_822C5CA1_35A2_BF33_DB1D_AE735E81691A { get; set; }

        [StringLength(256)]
        public string Post_FCoECapable_822C5CA1_35A2_BF33_DB1D_AE735E81691A { get; set; }

        [StringLength(256)]
        public string Pre_TOEEnabled_1DAFF917_01DD_7249_9F49_1DBDFFDE4728 { get; set; }

        [StringLength(256)]
        public string Post_TOEEnabled_1DAFF917_01DD_7249_9F49_1DBDFFDE4728 { get; set; }

        [StringLength(256)]
        public string Pre_ServiceName_70FE1B56_F487_C969_E897_2594F9575499 { get; set; }

        [StringLength(256)]
        public string Post_ServiceName_70FE1B56_F487_C969_E897_2594F9575499 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_FirmwareVersion_12F8FFED_14C3_873D_4822_27879364BE86 { get; set; }

        [StringLength(256)]
        public string Post_FirmwareVersion_12F8FFED_14C3_873D_4822_27879364BE86 { get; set; }

        [StringLength(256)]
        public string Pre_SlotName_11196201_945E_0444_CEDA_4C8FE73AA874 { get; set; }

        [StringLength(256)]
        public string Post_SlotName_11196201_945E_0444_CEDA_4C8FE73AA874 { get; set; }

        [StringLength(256)]
        public string Pre_AdapterType_D30397DE_8D9F_8AD2_04F6_9BA5334ACD68 { get; set; }

        [StringLength(256)]
        public string Post_AdapterType_D30397DE_8D9F_8AD2_04F6_9BA5334ACD68 { get; set; }

        [StringLength(256)]
        public string Pre_TOECapable_0C618196_80CE_2A8B_3FBA_034CA735C570 { get; set; }

        [StringLength(256)]
        public string Post_TOECapable_0C618196_80CE_2A8B_3FBA_034CA735C570 { get; set; }

        [StringLength(256)]
        public string Pre_DriverName_2C729F81_89CC_1482_5056_F888AF847E00 { get; set; }

        [StringLength(256)]
        public string Post_DriverName_2C729F81_89CC_1482_5056_F888AF847E00 { get; set; }

        [StringLength(256)]
        public string Pre_DriverVersion_DB73DD73_E792_FF7B_0AEB_8DBE8326F97C { get; set; }

        [StringLength(256)]
        public string Post_DriverVersion_DB73DD73_E792_FF7B_0AEB_8DBE8326F97C { get; set; }

        [StringLength(256)]
        public string Pre_MACAddress_4C97263A_9355_F3C3_62C1_1BA16897B8C3 { get; set; }

        [StringLength(256)]
        public string Post_MACAddress_4C97263A_9355_F3C3_62C1_1BA16897B8C3 { get; set; }

        [StringLength(256)]
        public string Pre_Manufacturer_9D787D54_AD96_22F9_D9C1_EB8A6E512136 { get; set; }

        [StringLength(256)]
        public string Post_Manufacturer_9D787D54_AD96_22F9_D9C1_EB8A6E512136 { get; set; }

        [StringLength(256)]
        public string Pre_NetConnectionID_A527CF7D_0BAA_464D_1509_2907902F4F03 { get; set; }

        [StringLength(256)]
        public string Post_NetConnectionID_A527CF7D_0BAA_464D_1509_2907902F4F03 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
