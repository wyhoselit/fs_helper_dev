namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$DataWarehouse")]
    public partial class MT_Microsoft_SystemCenter_DataWarehouse
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(255)]
        public string MainDatabaseServerName_2C77AA48_DB0A_5D69_F8FF_20E48F3AED0F { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(255)]
        public string ReportRootFolderName_935E6ACF_5C4F_D326_1742_EC0B385A7995 { get; set; }

        [StringLength(255)]
        public string MyReportsFolderName_97B0106C_C810_25F3_A4F2_DD6C67CB443D { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(255)]
        public string MainDatabaseName_F46548FC_0DFA_877A_A52C_BB8731EBD70D { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(255)]
        public string ReportingServerUrl_0A962976_6409_BB6D_3276_E84BD95B0BAC { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
