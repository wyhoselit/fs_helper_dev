namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$Unix$CredentialRef_Log")]
    public partial class MT_Microsoft_Unix_CredentialRef_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_Key_B7FF2CA2_5677_29C6_CA58_571839DC106A { get; set; }

        [StringLength(256)]
        public string Post_Key_B7FF2CA2_5677_29C6_CA58_571839DC106A { get; set; }

        [StringLength(256)]
        public string Pre_IsSSHKey_C32B53A6_01F4_2B7F_BCAF_201E32BABE8A { get; set; }

        [StringLength(256)]
        public string Post_IsSSHKey_C32B53A6_01F4_2B7F_BCAF_201E32BABE8A { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_CredentialId_FF749E34_2A6D_3C72_482E_0B10632923BE { get; set; }

        [StringLength(256)]
        public string Post_CredentialId_FF749E34_2A6D_3C72_482E_0B10632923BE { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(256)]
        public string Pre_Type_573675E6_C919_BF8E_52DE_074AE9F09F62 { get; set; }

        [StringLength(256)]
        public string Post_Type_573675E6_C919_BF8E_52DE_074AE9F09F62 { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
