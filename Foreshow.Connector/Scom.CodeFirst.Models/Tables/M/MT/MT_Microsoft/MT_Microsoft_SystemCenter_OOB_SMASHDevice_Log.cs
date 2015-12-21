namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$OOB$SMASHDevice_Log")]
    public partial class MT_Microsoft_SystemCenter_OOB_SMASHDevice_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_SMBIOSGuid_78F36DB5_FFC2_B416_13B6_CD4E1C88BC15 { get; set; }

        [StringLength(256)]
        public string Post_SMBIOSGuid_78F36DB5_FFC2_B416_13B6_CD4E1C88BC15 { get; set; }

        [StringLength(256)]
        public string Pre_Name_9B083A4F_E3B9_B1B5_F6FB_1B108130C12D { get; set; }

        [StringLength(256)]
        public string Post_Name_9B083A4F_E3B9_B1B5_F6FB_1B108130C12D { get; set; }

        [StringLength(256)]
        public string Pre_ServiceTag_750D76E1_093C_F435_11F1_A8EC3AC7CC4C { get; set; }

        [StringLength(256)]
        public string Post_ServiceTag_750D76E1_093C_F435_11F1_A8EC3AC7CC4C { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
