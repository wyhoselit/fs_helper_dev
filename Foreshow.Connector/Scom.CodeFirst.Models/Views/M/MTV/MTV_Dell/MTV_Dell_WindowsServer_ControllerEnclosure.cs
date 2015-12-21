namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Dell$WindowsServer$ControllerEnclosure")]
    public partial class MTV_Dell_WindowsServer_ControllerEnclosure
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(256)]
        public string AssetName_BBAFCEEB_7D57_00D7_0826_D70BF39E8269 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string AssetTag_40C19ACD_C46D_3D09_5445_1771A45A218D { get; set; }

        [StringLength(256)]
        public string BackplanePartNum_FD3B65D6_43F0_1ABE_9880_4B5D8292A9EB { get; set; }

        [StringLength(256)]
        public string Configuration_8962BF8F_99AD_A011_9D71_C659EFA40924 { get; set; }

        [StringLength(256)]
        public string Connector_3BFCC19B_AA8D_A44C_5369_E53AB07E1C4D { get; set; }

        [StringLength(256)]
        public string EnclosurePartNum_DA6C6449_F502_6390_05E0_9659B3958F56 { get; set; }

        [StringLength(256)]
        public string FirmwareVersion_8AEE56AF_8C9C_B665_00C5_0F81F73F468C { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string ID_E2CC7A07_0587_453F_5780_8BB724EEA9AD { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string SASAddress_24E947F8_F8D6_D22B_7986_7A803B8F9CDA { get; set; }

        [StringLength(256)]
        public string ServiceTag_CB3E4FC4_4A63_D034_E768_F3D71DB07CED { get; set; }

        [StringLength(256)]
        public string SplitbusPartNum_737E1287_E6D9_1741_5D4D_C0E26CD7ED40 { get; set; }

        [StringLength(256)]
        public string TargetID_35128D2F_6D3F_684B_32F8_3443DED76737 { get; set; }

        [StringLength(256)]
        public string ID_29FCCA03_BAB5_386E_3CD5_473A4A06A423 { get; set; }

        [StringLength(256)]
        public string DeviceID_6BCB9D3C_B12F_50AA_FB2E_20606BE6A48F { get; set; }

        [StringLength(256)]
        public string DeviceID_DF2FF114_783D_E8EC_DC76_0FC98EF70DB4 { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
