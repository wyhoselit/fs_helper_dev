namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$NetworkDevice_Log")]
    public partial class MT_Microsoft_SystemCenter_NetworkDevice_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_SystemLocation_D8B615DC_D28B_8C8C_E07D_193E17E9F915 { get; set; }

        [StringLength(256)]
        public string Post_SystemLocation_D8B615DC_D28B_8C8C_E07D_193E17E9F915 { get; set; }

        [StringLength(256)]
        public string Pre_Version_52526B66_E90C_9D7A_CA19_546155316FFE { get; set; }

        [StringLength(256)]
        public string Post_Version_52526B66_E90C_9D7A_CA19_546155316FFE { get; set; }

        [StringLength(256)]
        public string Pre_SystemContact_376E002A_D4C4_DB5E_5C5C_A6BCC35E8679 { get; set; }

        [StringLength(256)]
        public string Post_SystemContact_376E002A_D4C4_DB5E_5C5C_A6BCC35E8679 { get; set; }

        [StringLength(256)]
        public string Pre_SystemOID_420E84DF_C1D2_459E_E21B_8642EE550F30 { get; set; }

        [StringLength(256)]
        public string Post_SystemOID_420E84DF_C1D2_459E_E21B_8642EE550F30 { get; set; }

        [StringLength(256)]
        public string Pre_IPAddress_90FC0471_EFF4_5488_6759_333DC02EA562 { get; set; }

        [StringLength(256)]
        public string Post_IPAddress_90FC0471_EFF4_5488_6759_333DC02EA562 { get; set; }

        [StringLength(256)]
        public string Pre_SystemDescription_2319B39F_0E57_00FF_DDF6_1B941576EEEE { get; set; }

        [StringLength(256)]
        public string Post_SystemDescription_2319B39F_0E57_00FF_DDF6_1B941576EEEE { get; set; }

        [StringLength(256)]
        public string Pre_Name_605BC9B8_B2F2_1B02_F1E2_44B4FCA7E4A7 { get; set; }

        [StringLength(256)]
        public string Post_Name_605BC9B8_B2F2_1B02_F1E2_44B4FCA7E4A7 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(256)]
        public string Pre_CommunityString_9F1F52FF_FAEE_CC65_7C77_C6FD90B58366 { get; set; }

        [StringLength(256)]
        public string Post_CommunityString_9F1F52FF_FAEE_CC65_7C77_C6FD90B58366 { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
