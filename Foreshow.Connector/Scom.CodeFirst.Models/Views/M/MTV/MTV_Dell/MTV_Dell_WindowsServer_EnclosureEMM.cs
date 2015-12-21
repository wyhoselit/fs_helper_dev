namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Dell$WindowsServer$EnclosureEMM")]
    public partial class MTV_Dell_WindowsServer_EnclosureEMM
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string FirmwareVersion_616D76F4_472D_9D24_95D4_4C6775E4A145 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string ID_5450369F_396D_4AC9_BFE9_95F8EB83C65F { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string PartNumber_EB880FF6_77BF_0287_2C4F_D629CC33F31D { get; set; }

        [StringLength(256)]
        public string SCSIRate_B326A453_9A69_F2E2_1BCE_353DB15D1CBB { get; set; }

        [StringLength(256)]
        public string Type_F6734AB8_1DC9_5787_17FF_2B292D76175A { get; set; }

        [StringLength(256)]
        public string ID_E2CC7A07_0587_453F_5780_8BB724EEA9AD { get; set; }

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
