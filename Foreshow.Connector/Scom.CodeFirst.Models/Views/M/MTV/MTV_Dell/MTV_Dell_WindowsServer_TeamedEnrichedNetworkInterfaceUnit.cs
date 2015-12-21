namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Dell$WindowsServer$TeamedEnrichedNetworkInterfaceUnit")]
    public partial class MTV_Dell_WindowsServer_TeamedEnrichedNetworkInterfaceUnit
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(256)]
        public string AdapterType_2FFBB612_624A_FAC9_7FDF_53A703EF025D { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Description_3A71B7B8_8D98_E7AA_411C_308F944B9EDE { get; set; }

        [StringLength(256)]
        public string DriverName_ADCA764F_9561_52F1_1027_BFFD8B1CC67C { get; set; }

        [StringLength(256)]
        public string DriverVersion_05CB43D5_4B9A_CEA8_176D_612241FCB0DA { get; set; }

        [StringLength(256)]
        public string FirmwareVersion_0510E758_9C0E_8A33_B4A9_445073270C6A { get; set; }

        [StringLength(256)]
        public string index_C4966BA4_AE70_0CAB_51C8_1F2F49E18675 { get; set; }

        [StringLength(256)]
        public string ip_97DD603B_73F4_8B44_288F_1B73346A4FD3 { get; set; }

        [StringLength(256)]
        public string MACAddress_79626686_9799_8D77_59C8_4B3065FEA032 { get; set; }

        [StringLength(256)]
        public string Manufacturer_21D672FB_768C_F703_CD6D_78C6A5693A40 { get; set; }

        [StringLength(256)]
        public string MTU_A2C8C6D7_9754_EC1E_9D94_0DC904E92960 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string NetConnectionID_70F8AF2D_8E5C_2481_B9D0_A778EC6FAFB7 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string ServiceName_F69CA773_B091_AC58_C52B_7421B64E194D { get; set; }

        [StringLength(256)]
        public string SlotName_36624F4D_07FA_7727_7655_FC89B88F21A1 { get; set; }

        [StringLength(256)]
        public string Speed_35209CDE_CEF0_DCAD_8BDB_D02644B2B140 { get; set; }

        [StringLength(256)]
        public string TeamType_348D6D25_92A9_5A58_8856_2B5E1EE60D05 { get; set; }

        [StringLength(256)]
        public string TOECapable_D27F29DC_7A14_03E7_ADD9_9DEA2E18EA46 { get; set; }

        [StringLength(256)]
        public string TOEEnabled_5E583339_BE7B_C86A_046E_314B5EA88DF7 { get; set; }

        [StringLength(256)]
        public string DeviceID_DF2FF114_783D_E8EC_DC76_0FC98EF70DB4 { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
