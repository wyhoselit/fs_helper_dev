namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Dell$Server$iDrac$NetworkInterfaceUnit_Log")]
    public partial class MT_Dell_Server_iDrac_NetworkInterfaceUnit_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_ProductName_1F2BA5CE_88AF_8F3C_1787_E88BBFF5C2CE { get; set; }

        [StringLength(256)]
        public string Post_ProductName_1F2BA5CE_88AF_8F3C_1787_E88BBFF5C2CE { get; set; }

        [StringLength(256)]
        public string Pre_IPv4Address_5FA8EF58_837A_B0DA_D863_0DF1C216F654 { get; set; }

        [StringLength(256)]
        public string Post_IPv4Address_5FA8EF58_837A_B0DA_D863_0DF1C216F654 { get; set; }

        [StringLength(256)]
        public string Pre_ID_4C9D6B14_432E_0636_E6E7_87B81F27F781 { get; set; }

        [StringLength(256)]
        public string Post_ID_4C9D6B14_432E_0636_E6E7_87B81F27F781 { get; set; }

        [StringLength(256)]
        public string Pre_MACAddress_18ABC7C5_5B51_75E9_859C_208A59EAA678 { get; set; }

        [StringLength(256)]
        public string Post_MACAddress_18ABC7C5_5B51_75E9_859C_208A59EAA678 { get; set; }

        [StringLength(256)]
        public string Pre_IPv6Address_1FBC79A1_DAB5_B0E9_19E4_321B23D3D0ED { get; set; }

        [StringLength(256)]
        public string Post_IPv6Address_1FBC79A1_DAB5_B0E9_19E4_321B23D3D0ED { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_LinkDuplexMode_27E85DF3_0D7A_AF20_B095_7106FFED0DC2 { get; set; }

        [StringLength(256)]
        public string Post_LinkDuplexMode_27E85DF3_0D7A_AF20_B095_7106FFED0DC2 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_Speed_A5614949_E6E0_CD1F_12CB_187B202F51D9 { get; set; }

        [StringLength(256)]
        public string Post_Speed_A5614949_E6E0_CD1F_12CB_187B202F51D9 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
