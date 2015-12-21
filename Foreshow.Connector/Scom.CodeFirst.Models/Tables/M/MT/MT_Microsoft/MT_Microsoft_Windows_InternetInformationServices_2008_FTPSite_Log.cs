namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$Windows$InternetInformationServices$2008$FTPSite_Log")]
    public partial class MT_Microsoft_Windows_InternetInformationServices_2008_FTPSite_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public bool? Pre_AnonymousOnly_CE811E67_03B6_907C_B9B1_681C613C40F1 { get; set; }

        public bool? Post_AnonymousOnly_CE811E67_03B6_907C_B9B1_681C613C40F1 { get; set; }

        [StringLength(255)]
        public string Pre_URL_F6479B3A_B641_EA23_1BE3_B87D956983C4 { get; set; }

        [StringLength(255)]
        public string Post_URL_F6479B3A_B641_EA23_1BE3_B87D956983C4 { get; set; }

        [StringLength(255)]
        public string Pre_Path_BCA36289_FB72_7913_7222_521AEAA8EB18 { get; set; }

        [StringLength(255)]
        public string Post_Path_BCA36289_FB72_7913_7222_521AEAA8EB18 { get; set; }

        [StringLength(255)]
        public string Pre_LogType_8DD1DAA6_A718_806F_09C8_EA2FDB9A46BD { get; set; }

        [StringLength(255)]
        public string Post_LogType_8DD1DAA6_A718_806F_09C8_EA2FDB9A46BD { get; set; }

        [StringLength(255)]
        public string Pre_PerfCounterInstance_D30C2901_AB67_56DB_3968_6A5A0157DCB8 { get; set; }

        [StringLength(255)]
        public string Post_PerfCounterInstance_D30C2901_AB67_56DB_3968_6A5A0157DCB8 { get; set; }

        public bool? Pre_AllowAnonymous_7C476037_D997_034C_8EE5_7DCA5C4378B2 { get; set; }

        public bool? Post_AllowAnonymous_7C476037_D997_034C_8EE5_7DCA5C4378B2 { get; set; }

        public bool? Pre_LoggingEnabled_96471FA9_D09A_88A0_2A1E_B07D390CCA23 { get; set; }

        public bool? Post_LoggingEnabled_96471FA9_D09A_88A0_2A1E_B07D390CCA23 { get; set; }

        [StringLength(255)]
        public string Pre_SecureBindings_489AF58C_E413_2684_EFBA_1FB8AE7DA0FB { get; set; }

        [StringLength(255)]
        public string Post_SecureBindings_489AF58C_E413_2684_EFBA_1FB8AE7DA0FB { get; set; }

        [StringLength(255)]
        public string Pre_SiteID_CD2173F8_11FA_8F11_589C_2AF3F326F29B { get; set; }

        [StringLength(255)]
        public string Post_SiteID_CD2173F8_11FA_8F11_589C_2AF3F326F29B { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public int? Pre_MaxConnections_423B8FE5_AC71_23EA_C0C3_AFBB6C598AC3 { get; set; }

        public int? Post_MaxConnections_423B8FE5_AC71_23EA_C0C3_AFBB6C598AC3 { get; set; }

        [StringLength(255)]
        public string Pre_LogFileDirectory_E958417F_7F29_F8A0_0932_FB74ACF75CC1 { get; set; }

        [StringLength(255)]
        public string Post_LogFileDirectory_E958417F_7F29_F8A0_0932_FB74ACF75CC1 { get; set; }

        [StringLength(255)]
        public string Pre_ID_8C528780_B945_8D03_098C_F801C3AF45DB { get; set; }

        [StringLength(255)]
        public string Post_ID_8C528780_B945_8D03_098C_F801C3AF45DB { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(255)]
        public string Pre_LogFilePattern_D248EAFC_39E0_4087_7D17_DE8107709A51 { get; set; }

        [StringLength(255)]
        public string Post_LogFilePattern_D248EAFC_39E0_4087_7D17_DE8107709A51 { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(255)]
        public string Pre_AnonymousUsername_E8AF41CE_8950_927B_AC3D_2C219C77D34E { get; set; }

        [StringLength(255)]
        public string Post_AnonymousUsername_E8AF41CE_8950_927B_AC3D_2C219C77D34E { get; set; }

        public int? Pre_LogFileType_4C81BC72_2FC1_3934_FF32_EB745CFEEEAC { get; set; }

        public int? Post_LogFileType_4C81BC72_2FC1_3934_FF32_EB745CFEEEAC { get; set; }

        [StringLength(255)]
        public string Pre_Description_95DFD2F0_A4DA_8E27_EC3F_02621AE8BDAF { get; set; }

        [StringLength(255)]
        public string Post_Description_95DFD2F0_A4DA_8E27_EC3F_02621AE8BDAF { get; set; }

        public int? Pre_ConnectionTimeout_9D661B34_BBFA_59F9_359A_0371839FDD5F { get; set; }

        public int? Post_ConnectionTimeout_9D661B34_BBFA_59F9_359A_0371839FDD5F { get; set; }

        [StringLength(255)]
        public string Pre_ServerBindings_11C1274D_EB54_5734_2C54_B6F9D950A186 { get; set; }

        [StringLength(255)]
        public string Post_ServerBindings_11C1274D_EB54_5734_2C54_B6F9D950A186 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
