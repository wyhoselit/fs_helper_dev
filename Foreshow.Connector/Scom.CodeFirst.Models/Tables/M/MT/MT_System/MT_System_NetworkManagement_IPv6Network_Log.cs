namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$IPv6Network_Log")]
    public partial class MT_System_NetworkManagement_IPv6Network_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_Key_964DA60D_F9AE_32BC_AC16_AA8E0C182B95 { get; set; }

        [StringLength(256)]
        public string Post_Key_964DA60D_F9AE_32BC_AC16_AA8E0C182B95 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public int? Pre_PrefixLength_2F97F2DF_E8A0_83D6_2ED8_4519F8A9648F { get; set; }

        public int? Post_PrefixLength_2F97F2DF_E8A0_83D6_2ED8_4519F8A9648F { get; set; }

        [StringLength(256)]
        public string Pre_Description_026A7983_1951_571A_FAEF_C722B828C560 { get; set; }

        [StringLength(256)]
        public string Post_Description_026A7983_1951_571A_FAEF_C722B828C560 { get; set; }

        [StringLength(256)]
        public string Pre_NetworkNumber_D3DCB694_9E36_B696_B8BA_E502F76A653C { get; set; }

        [StringLength(256)]
        public string Post_NetworkNumber_D3DCB694_9E36_B696_B8BA_E502F76A653C { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
