namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Dell$WindowsServer$EnrichedNetworkInterfaceUnit")]
    public partial class MTV_Dell_WindowsServer_EnrichedNetworkInterfaceUnit
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(256)]
        public string AdapterType_D30397DE_8D9F_8AD2_04F6_9BA5334ACD68 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Description_F8778B77_8A36_14C6_9F78_35BCB9CDA67F { get; set; }

        [StringLength(256)]
        public string DriverName_2C729F81_89CC_1482_5056_F888AF847E00 { get; set; }

        [StringLength(256)]
        public string DriverVersion_DB73DD73_E792_FF7B_0AEB_8DBE8326F97C { get; set; }

        [StringLength(256)]
        public string FCoECapable_822C5CA1_35A2_BF33_DB1D_AE735E81691A { get; set; }

        [StringLength(256)]
        public string FirmwareVersion_12F8FFED_14C3_873D_4822_27879364BE86 { get; set; }

        [StringLength(256)]
        public string index_47F953D9_A7DC_4D5F_9928_423D8940E1A8 { get; set; }

        [StringLength(256)]
        public string ip_15FF3B4A_17C5_681F_5DA4_CA3A733C0A29 { get; set; }

        [StringLength(256)]
        public string iSoECapable_5D600DFE_F519_2660_2585_4EBA2613F375 { get; set; }

        [StringLength(256)]
        public string MACAddress_4C97263A_9355_F3C3_62C1_1BA16897B8C3 { get; set; }

        [StringLength(256)]
        public string Manufacturer_9D787D54_AD96_22F9_D9C1_EB8A6E512136 { get; set; }

        [StringLength(256)]
        public string MTU_675E59E6_7C93_3083_CF31_FA2AC42FA226 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string NetConnectionID_A527CF7D_0BAA_464D_1509_2907902F4F03 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string ServiceName_70FE1B56_F487_C969_E897_2594F9575499 { get; set; }

        [StringLength(256)]
        public string SlotName_11196201_945E_0444_CEDA_4C8FE73AA874 { get; set; }

        [StringLength(256)]
        public string Speed_1262ADA1_5C8D_0C14_4837_221FBDA82D9F { get; set; }

        [StringLength(256)]
        public string TOECapable_0C618196_80CE_2A8B_3FBA_034CA735C570 { get; set; }

        [StringLength(256)]
        public string TOEEnabled_1DAFF917_01DD_7249_9F49_1DBDFFDE4728 { get; set; }

        [StringLength(256)]
        public string DeviceID_DF2FF114_783D_E8EC_DC76_0FC98EF70DB4 { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
