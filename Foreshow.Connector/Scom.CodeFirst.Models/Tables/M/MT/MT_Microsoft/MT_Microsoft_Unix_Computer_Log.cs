namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$Unix$Computer_Log")]
    public partial class MT_Microsoft_Unix_Computer_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_NetworkName_0C1E0081_29B4_6B8E_4474_B35A65ED6483 { get; set; }

        [StringLength(256)]
        public string Post_NetworkName_0C1E0081_29B4_6B8E_4474_B35A65ED6483 { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public int? Pre_PhysicalProcessors_2C8997D7_CF22_C510_825D_266793761BB1 { get; set; }

        public int? Post_PhysicalProcessors_2C8997D7_CF22_C510_825D_266793761BB1 { get; set; }

        [StringLength(256)]
        public string Pre_Architecture_8DF7D8FF_DD68_94A1_5D46_FC563CE5514E { get; set; }

        [StringLength(256)]
        public string Post_Architecture_8DF7D8FF_DD68_94A1_5D46_FC563CE5514E { get; set; }

        [StringLength(256)]
        public string Pre_TimeZoneOffset_F792D5F3_2F21_4542_2F27_7D6622898864 { get; set; }

        [StringLength(256)]
        public string Post_TimeZoneOffset_F792D5F3_2F21_4542_2F27_7D6622898864 { get; set; }

        [StringLength(256)]
        public string Pre_IPAddress_54A13B0F_AF4D_4658_B6F3_B6A416083748 { get; set; }

        [StringLength(256)]
        public string Post_IPAddress_54A13B0F_AF4D_4658_B6F3_B6A416083748 { get; set; }

        public int? Pre_LogicalProcessors_5F931A7B_B1B0_C670_BC33_4D5B629EA8F7 { get; set; }

        public int? Post_LogicalProcessors_5F931A7B_B1B0_C670_BC33_4D5B629EA8F7 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_AgentVersion_77A23EDE_74F3_6AF6_868B_A3A62C9E8071 { get; set; }

        [StringLength(256)]
        public string Post_AgentVersion_77A23EDE_74F3_6AF6_868B_A3A62C9E8071 { get; set; }

        [StringLength(256)]
        public string Pre_HostServerName_7F2BCFF9_F3AC_73BD_D6B5_2A0A9255DB60 { get; set; }

        [StringLength(256)]
        public string Post_HostServerName_7F2BCFF9_F3AC_73BD_D6B5_2A0A9255DB60 { get; set; }

        [StringLength(256)]
        public string Pre_DNSName_8BFEBBF4_EA01_18BB_05D1_F4F8B0D26056 { get; set; }

        [StringLength(256)]
        public string Post_DNSName_8BFEBBF4_EA01_18BB_05D1_F4F8B0D26056 { get; set; }

        [StringLength(256)]
        public string Pre_VirtualMachineName_ADDAA520_3E4F_6B23_F6E9_B58164675FB5 { get; set; }

        [StringLength(256)]
        public string Post_VirtualMachineName_ADDAA520_3E4F_6B23_F6E9_B58164675FB5 { get; set; }

        [StringLength(256)]
        public string Pre_IsVirtualMachine_413DC8AD_91B3_9E73_E27F_C9CC6A6E64C2 { get; set; }

        [StringLength(256)]
        public string Post_IsVirtualMachine_413DC8AD_91B3_9E73_E27F_C9CC6A6E64C2 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_SSHPort_322CCA5B_54E4_35F6_67CC_FC7058390611 { get; set; }

        [StringLength(256)]
        public string Post_SSHPort_322CCA5B_54E4_35F6_67CC_FC7058390611 { get; set; }

        [StringLength(256)]
        public string Pre_PrincipalName_9B69B803_AA0A_3726_252F_5CA384AA5F58 { get; set; }

        [StringLength(256)]
        public string Post_PrincipalName_9B69B803_AA0A_3726_252F_5CA384AA5F58 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
