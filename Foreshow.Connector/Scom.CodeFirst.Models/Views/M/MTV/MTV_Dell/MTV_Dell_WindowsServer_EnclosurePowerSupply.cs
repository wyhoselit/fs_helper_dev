namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Dell$WindowsServer$EnclosurePowerSupply")]
    public partial class MTV_Dell_WindowsServer_EnclosurePowerSupply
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
        public string ID_7B17899D_27ED_47DE_7479_062CFE09EAC9 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string PartNumber_B55CF693_F21F_48C4_59D8_B96DEFC97B7F { get; set; }

        [StringLength(256)]
        public string Number_D67DAA8C_07F6_EA14_39EF_943A1A3FDD93 { get; set; }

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
