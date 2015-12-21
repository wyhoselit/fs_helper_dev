namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$Warehouse$SystemCenterCube_Log")]
    public partial class MT_Microsoft_SystemCenter_Warehouse_SystemCenterCube_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public string Pre_Path_18EAC831_7885_85A7_A3A0_A2C23B1D1096 { get; set; }

        public string Post_Path_18EAC831_7885_85A7_A3A0_A2C23B1D1096 { get; set; }

        public string Pre_Measures_ED7FC137_5AB7_D097_85B7_DC0BA8B3F9DA { get; set; }

        public string Post_Measures_ED7FC137_5AB7_D097_85B7_DC0BA8B3F9DA { get; set; }

        public string Pre_ManyToManyRelationships_81C83B1F_730B_C8DD_BD43_6F912D08094E { get; set; }

        public string Post_ManyToManyRelationships_81C83B1F_730B_C8DD_BD43_6F912D08094E { get; set; }

        public string Pre_Actions_3B2165A9_D213_AF32_CBAC_E330E9D3FCFC { get; set; }

        public string Post_Actions_3B2165A9_D213_AF32_CBAC_E330E9D3FCFC { get; set; }

        public string Pre_Domain_B4EC57C4_9AB7_1E73_276F_7DD1DED4D018 { get; set; }

        public string Post_Domain_B4EC57C4_9AB7_1E73_276F_7DD1DED4D018 { get; set; }

        public string Pre_MeasureGroups_E2AD797B_BB5C_E26F_9FD4_183209B99829 { get; set; }

        public string Post_MeasureGroups_E2AD797B_BB5C_E26F_9FD4_183209B99829 { get; set; }

        [StringLength(256)]
        public string Pre_Comment_3D73C398_DA30_347E_3F59_F034DBBD3CBC { get; set; }

        [StringLength(256)]
        public string Post_Comment_3D73C398_DA30_347E_3F59_F034DBBD3CBC { get; set; }

        public string Pre_Substitutions_83D73A19_64F6_B8A7_902D_76C95CBE8E73 { get; set; }

        public string Post_Substitutions_83D73A19_64F6_B8A7_902D_76C95CBE8E73 { get; set; }

        public Guid? Pre_Internal_ManagementPackId_632F11E2_C888_9C4B_95F6_DA4D83B09E16 { get; set; }

        public Guid? Post_Internal_ManagementPackId_632F11E2_C888_9C4B_95F6_DA4D83B09E16 { get; set; }

        public string Pre_ID_17CBD51E_016D_B88E_2807_FBD8D2B8EE65 { get; set; }

        public string Post_ID_17CBD51E_016D_B88E_2807_FBD8D2B8EE65 { get; set; }

        [StringLength(256)]
        public string Pre_CustomMDX_FAFE7EA8_FC84_0715_9C83_CC8F97A8B572 { get; set; }

        [StringLength(256)]
        public string Post_CustomMDX_FAFE7EA8_FC84_0715_9C83_CC8F97A8B572 { get; set; }

        public string Pre_NamedCalculations_399BC995_3DF1_A4BC_52D3_AD2C1E03E8A3 { get; set; }

        public string Post_NamedCalculations_399BC995_3DF1_A4BC_52D3_AD2C1E03E8A3 { get; set; }

        public Guid? Pre_Internal_ParentId_29D6CD66_B56D_6340_248D_E37311561650 { get; set; }

        public Guid? Post_Internal_ParentId_29D6CD66_B56D_6340_248D_E37311561650 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        public Guid? Pre_Internal_ElementId_538A4619_C36F_1FC3_EF99_91E2C46FBB4B { get; set; }

        public Guid? Post_Internal_ElementId_538A4619_C36F_1FC3_EF99_91E2C46FBB4B { get; set; }

        public string Pre_KPIS_34CF027A_8BA2_6E5E_39CC_9603EBB63545 { get; set; }

        public string Post_KPIS_34CF027A_8BA2_6E5E_39CC_9603EBB63545 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
