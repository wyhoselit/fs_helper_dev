namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$Unix$Computer")]
    public partial class MT_Microsoft_Unix_Computer
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string NetworkName_0C1E0081_29B4_6B8E_4474_B35A65ED6483 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public int? PhysicalProcessors_2C8997D7_CF22_C510_825D_266793761BB1 { get; set; }

        [StringLength(256)]
        public string Architecture_8DF7D8FF_DD68_94A1_5D46_FC563CE5514E { get; set; }

        [StringLength(256)]
        public string TimeZoneOffset_F792D5F3_2F21_4542_2F27_7D6622898864 { get; set; }

        [StringLength(256)]
        public string IPAddress_54A13B0F_AF4D_4658_B6F3_B6A416083748 { get; set; }

        public int? LogicalProcessors_5F931A7B_B1B0_C670_BC33_4D5B629EA8F7 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string AgentVersion_77A23EDE_74F3_6AF6_868B_A3A62C9E8071 { get; set; }

        [StringLength(256)]
        public string HostServerName_7F2BCFF9_F3AC_73BD_D6B5_2A0A9255DB60 { get; set; }

        [StringLength(256)]
        public string DNSName_8BFEBBF4_EA01_18BB_05D1_F4F8B0D26056 { get; set; }

        [StringLength(256)]
        public string VirtualMachineName_ADDAA520_3E4F_6B23_F6E9_B58164675FB5 { get; set; }

        [StringLength(256)]
        public string IsVirtualMachine_413DC8AD_91B3_9E73_E27F_C9CC6A6E64C2 { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string SSHPort_322CCA5B_54E4_35F6_67CC_FC7058390611 { get; set; }

        [Required]
        [StringLength(256)]
        public string PrincipalName_9B69B803_AA0A_3726_252F_5CA384AA5F58 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
