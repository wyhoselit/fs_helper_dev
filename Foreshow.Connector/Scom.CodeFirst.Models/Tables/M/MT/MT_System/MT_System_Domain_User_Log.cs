namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$Domain$User_Log")]
    public partial class MT_System_Domain_User_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_Initials_5777D276_95A6_4949_1775_A2D548D9B474 { get; set; }

        [StringLength(256)]
        public string Post_Initials_5777D276_95A6_4949_1775_A2D548D9B474 { get; set; }

        [StringLength(256)]
        public string Pre_Domain_E36D56F2_AD60_E76E_CD5D_9F7AB51AD395 { get; set; }

        [StringLength(256)]
        public string Post_Domain_E36D56F2_AD60_E76E_CD5D_9F7AB51AD395 { get; set; }

        [StringLength(256)]
        public string Pre_State_07DB7E81_22E2_F883_E029_CBEF1B921EA6 { get; set; }

        [StringLength(256)]
        public string Post_State_07DB7E81_22E2_F883_E029_CBEF1B921EA6 { get; set; }

        [StringLength(256)]
        public string Pre_Department_312201FE_C1B3_E95A_01DF_E132E9BD3EC9 { get; set; }

        [StringLength(256)]
        public string Post_Department_312201FE_C1B3_E95A_01DF_E132E9BD3EC9 { get; set; }

        [StringLength(256)]
        public string Pre_Country_CE01FBF1_27FB_DD1E_7EE4_7E9EE3F635C8 { get; set; }

        [StringLength(256)]
        public string Post_Country_CE01FBF1_27FB_DD1E_7EE4_7E9EE3F635C8 { get; set; }

        [StringLength(256)]
        public string Pre_Zip_659D90A7_FAB7_6AF4_1B08_1D78B2A32598 { get; set; }

        [StringLength(256)]
        public string Post_Zip_659D90A7_FAB7_6AF4_1B08_1D78B2A32598 { get; set; }

        [StringLength(256)]
        public string Pre_BusinessPhone2_0612ADE9_6913_10D9_4B12_82B2110BCBFB { get; set; }

        [StringLength(256)]
        public string Post_BusinessPhone2_0612ADE9_6913_10D9_4B12_82B2110BCBFB { get; set; }

        [StringLength(256)]
        public string Pre_LastName_651E2AAF_6AA9_9423_9D90_4F150DB24C0D { get; set; }

        [StringLength(256)]
        public string Post_LastName_651E2AAF_6AA9_9423_9D90_4F150DB24C0D { get; set; }

        [StringLength(256)]
        public string Pre_Pager_E79D9580_9319_B275_9825_FD202D9C38E3 { get; set; }

        [StringLength(256)]
        public string Post_Pager_E79D9580_9319_B275_9825_FD202D9C38E3 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_BusinessPhone_DF56B912_F9E0_3565_4228_086CEABE35C2 { get; set; }

        [StringLength(256)]
        public string Post_BusinessPhone_DF56B912_F9E0_3565_4228_086CEABE35C2 { get; set; }

        [StringLength(256)]
        public string Pre_Company_8CD345AC_E9BC_E5FE_88BA_D281FC29637D { get; set; }

        [StringLength(256)]
        public string Post_Company_8CD345AC_E9BC_E5FE_88BA_D281FC29637D { get; set; }

        [StringLength(256)]
        public string Pre_Fax_60125C1D_A052_B038_3428_880837885320 { get; set; }

        [StringLength(256)]
        public string Post_Fax_60125C1D_A052_B038_3428_880837885320 { get; set; }

        [StringLength(256)]
        public string Pre_Office_E56FF064_8BE8_C0DF_B41D_BB567F74AD7F { get; set; }

        [StringLength(256)]
        public string Post_Office_E56FF064_8BE8_C0DF_B41D_BB567F74AD7F { get; set; }

        [StringLength(256)]
        public string Pre_UserName_6AF77E23_669B_123F_B392_323C17097BBD { get; set; }

        [StringLength(256)]
        public string Post_UserName_6AF77E23_669B_123F_B392_323C17097BBD { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(256)]
        public string Pre_Title_9FC4484D_A0D6_886A_9FB4_5C29E0172EC9 { get; set; }

        [StringLength(256)]
        public string Post_Title_9FC4484D_A0D6_886A_9FB4_5C29E0172EC9 { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_Mobile_3A783612_39EC_94B5_E71D_2D4C71B3C883 { get; set; }

        [StringLength(256)]
        public string Post_Mobile_3A783612_39EC_94B5_E71D_2D4C71B3C883 { get; set; }

        [StringLength(256)]
        public string Pre_HomePhone_FDDA48C4_C220_725E_3F2E_32658EFD53E9 { get; set; }

        [StringLength(256)]
        public string Post_HomePhone_FDDA48C4_C220_725E_3F2E_32658EFD53E9 { get; set; }

        [StringLength(1024)]
        public string Pre_StreetAddress_C1935911_F3AB_8FF6_3DF5_76D73894C682 { get; set; }

        [StringLength(1024)]
        public string Post_StreetAddress_C1935911_F3AB_8FF6_3DF5_76D73894C682 { get; set; }

        [StringLength(256)]
        public string Pre_HomePhone2_F9BE9B12_1F88_D35A_2AC6_A6B1049FB80A { get; set; }

        [StringLength(256)]
        public string Post_HomePhone2_F9BE9B12_1F88_D35A_2AC6_A6B1049FB80A { get; set; }

        [StringLength(256)]
        public string Pre_City_363F9AB4_DE91_69F0_854F_5F577324A353 { get; set; }

        [StringLength(256)]
        public string Post_City_363F9AB4_DE91_69F0_854F_5F577324A353 { get; set; }

        [StringLength(256)]
        public string Pre_FirstName_4424C8D5_9E30_E87D_9124_1816663FAFFC { get; set; }

        [StringLength(256)]
        public string Post_FirstName_4424C8D5_9E30_E87D_9124_1816663FAFFC { get; set; }

        [StringLength(256)]
        public string Pre_EmployeeId_0743124F_168A_95A0_1F99_7B26AF587F50 { get; set; }

        [StringLength(256)]
        public string Post_EmployeeId_0743124F_168A_95A0_1F99_7B26AF587F50 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
