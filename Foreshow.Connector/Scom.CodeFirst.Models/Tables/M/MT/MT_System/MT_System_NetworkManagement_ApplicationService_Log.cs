namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$ApplicationService_Log")]
    public partial class MT_System_NetworkManagement_ApplicationService_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_Description_E7EA3B1A_AE02_8090_1090_C2F5BE5F6D0E { get; set; }

        [StringLength(256)]
        public string Post_Description_E7EA3B1A_AE02_8090_1090_C2F5BE5F6D0E { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_Key_6B335AD3_7438_BD35_BC2B_CC792CCE070D { get; set; }

        [StringLength(256)]
        public string Post_Key_6B335AD3_7438_BD35_BC2B_CC792CCE070D { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_ServiceKey_43E7C21C_D873_B827_B190_B919D5B798B9 { get; set; }

        [StringLength(256)]
        public string Post_ServiceKey_43E7C21C_D873_B827_B190_B919D5B798B9 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
