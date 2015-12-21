namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$IP_Log")]
    public partial class MT_System_NetworkManagement_IP_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_Netmask_94575027_F599_ACBB_E798_9B1CBB23D3A6 { get; set; }

        [StringLength(256)]
        public string Post_Netmask_94575027_F599_ACBB_E798_9B1CBB23D3A6 { get; set; }

        [StringLength(256)]
        public string Pre_Tag_39E3C026_D4C5_3AF4_DD58_0CEDBA482DC5 { get; set; }

        [StringLength(256)]
        public string Post_Tag_39E3C026_D4C5_3AF4_DD58_0CEDBA482DC5 { get; set; }

        [StringLength(256)]
        public string Pre_Description_6268DD26_79FE_55AC_37C4_747A109FA087 { get; set; }

        [StringLength(256)]
        public string Post_Description_6268DD26_79FE_55AC_37C4_747A109FA087 { get; set; }

        [StringLength(256)]
        public string Pre_Address_4351A03D_B9AB_CC8F_6F04_6135882AA918 { get; set; }

        [StringLength(256)]
        public string Post_Address_4351A03D_B9AB_CC8F_6F04_6135882AA918 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_RouteDistinguisher_3F644F3F_0526_669A_7AC4_CF9B2B7F4CF2 { get; set; }

        [StringLength(256)]
        public string Post_RouteDistinguisher_3F644F3F_0526_669A_7AC4_CF9B2B7F4CF2 { get; set; }

        [StringLength(256)]
        public string Pre_Key_E5006F89_0A34_4C15_9347_822001C413F3 { get; set; }

        [StringLength(256)]
        public string Post_Key_E5006F89_0A34_4C15_9347_822001C413F3 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
