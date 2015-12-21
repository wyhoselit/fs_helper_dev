namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$Warehouse$CubeExtension")]
    public partial class MT_Microsoft_SystemCenter_Warehouse_CubeExtension
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public string Path_18EAC831_7885_85A7_A3A0_A2C23B1D1096 { get; set; }

        public string Actions_3F201C40_4F3F_E496_669E_81C8B7526F54 { get; set; }

        public string ManyToManyRelationships_0710EE73_4CC1_640F_68DA_BAD919EC51BD { get; set; }

        public string Domain_B4EC57C4_9AB7_1E73_276F_7DD1DED4D018 { get; set; }

        public string NamedCalculations_1BD44213_FAED_E754_454F_689979A301CE { get; set; }

        [StringLength(256)]
        public string Comment_3D73C398_DA30_347E_3F59_F034DBBD3CBC { get; set; }

        [StringLength(256)]
        public string CustomMDX_056B2332_BB9A_DCEC_401F_B25A16485C60 { get; set; }

        public Guid? Internal_ManagementPackId_632F11E2_C888_9C4B_95F6_DA4D83B09E16 { get; set; }

        [Required]
        public string ID_17CBD51E_016D_B88E_2807_FBD8D2B8EE65 { get; set; }

        [StringLength(512)]
        public string Target_C3276AFE_0945_515A_2BDF_CA0C224BA32E { get; set; }

        public Guid? Internal_ParentId_29D6CD66_B56D_6340_248D_E37311561650 { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? Internal_ElementId_538A4619_C36F_1FC3_EF99_91E2C46FBB4B { get; set; }

        public string KPIS_CA0C20B6_38DD_D4B8_6C09_D7BBD5BCCBB6 { get; set; }

        public string Measures_1E453976_C4A3_3D6D_EE39_682940526AD2 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
