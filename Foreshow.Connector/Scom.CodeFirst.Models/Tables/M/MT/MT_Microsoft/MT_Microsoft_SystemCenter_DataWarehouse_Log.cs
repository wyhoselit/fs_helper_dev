namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$DataWarehouse_Log")]
    public partial class MT_Microsoft_SystemCenter_DataWarehouse_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(255)]
        public string Pre_MainDatabaseServerName_2C77AA48_DB0A_5D69_F8FF_20E48F3AED0F { get; set; }

        [StringLength(255)]
        public string Post_MainDatabaseServerName_2C77AA48_DB0A_5D69_F8FF_20E48F3AED0F { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(255)]
        public string Pre_ReportRootFolderName_935E6ACF_5C4F_D326_1742_EC0B385A7995 { get; set; }

        [StringLength(255)]
        public string Post_ReportRootFolderName_935E6ACF_5C4F_D326_1742_EC0B385A7995 { get; set; }

        [StringLength(255)]
        public string Pre_MyReportsFolderName_97B0106C_C810_25F3_A4F2_DD6C67CB443D { get; set; }

        [StringLength(255)]
        public string Post_MyReportsFolderName_97B0106C_C810_25F3_A4F2_DD6C67CB443D { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(255)]
        public string Pre_MainDatabaseName_F46548FC_0DFA_877A_A52C_BB8731EBD70D { get; set; }

        [StringLength(255)]
        public string Post_MainDatabaseName_F46548FC_0DFA_877A_A52C_BB8731EBD70D { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(255)]
        public string Pre_ReportingServerUrl_0A962976_6409_BB6D_3276_E84BD95B0BAC { get; set; }

        [StringLength(255)]
        public string Post_ReportingServerUrl_0A962976_6409_BB6D_3276_E84BD95B0BAC { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
