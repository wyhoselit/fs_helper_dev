namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Dell$Server$MemoryUnit_Log")]
    public partial class MT_Dell_Server_MemoryUnit_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_Manufacturer_4F1A86A3_AFB5_4E17_3EBA_719AA4218023 { get; set; }

        [StringLength(256)]
        public string Post_Manufacturer_4F1A86A3_AFB5_4E17_3EBA_719AA4218023 { get; set; }

        [StringLength(256)]
        public string Pre_ID_664BE3AF_6D0A_E36B_49D7_6A774C7E42FA { get; set; }

        [StringLength(256)]
        public string Post_ID_664BE3AF_6D0A_E36B_49D7_6A774C7E42FA { get; set; }

        [StringLength(256)]
        public string Pre_Capacity_07F0C169_60E6_6CB8_115C_3F9875B9E7A0 { get; set; }

        [StringLength(256)]
        public string Post_Capacity_07F0C169_60E6_6CB8_115C_3F9875B9E7A0 { get; set; }

        [StringLength(256)]
        public string Pre_Speed_50F0A4A5_CA2B_7D42_AE64_7C56985E89A8 { get; set; }

        [StringLength(256)]
        public string Post_Speed_50F0A4A5_CA2B_7D42_AE64_7C56985E89A8 { get; set; }

        [StringLength(256)]
        public string Pre_Model_D3EB3877_647B_D8A8_7EB1_FF8F56D852D1 { get; set; }

        [StringLength(256)]
        public string Post_Model_D3EB3877_647B_D8A8_7EB1_FF8F56D852D1 { get; set; }

        [StringLength(256)]
        public string Pre_SerialNumber_35B811BC_7ED1_0FF4_B731_F54481FF6657 { get; set; }

        [StringLength(256)]
        public string Post_SerialNumber_35B811BC_7ED1_0FF4_B731_F54481FF6657 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_PartNumber_7BB76115_6619_7BCE_6F0B_5A1A7BD8414C { get; set; }

        [StringLength(256)]
        public string Post_PartNumber_7BB76115_6619_7BCE_6F0B_5A1A7BD8414C { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_MemoryType_7EFA47C2_2E96_5249_BA86_4C2D3D4CE688 { get; set; }

        [StringLength(256)]
        public string Post_MemoryType_7EFA47C2_2E96_5249_BA86_4C2D3D4CE688 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
