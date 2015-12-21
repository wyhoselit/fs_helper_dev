namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$Announcement$Item_Log")]
    public partial class MT_System_Announcement_Item_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public DateTime? Pre_ExpirationDate_DDB905FF_A923_F97D_D00B_6430C2CD5E95 { get; set; }

        public DateTime? Post_ExpirationDate_DDB905FF_A923_F97D_D00B_6430C2CD5E95 { get; set; }

        public Guid? Pre_Priority_6986BA50_58CF_ABCA_FB58_8FCAB694E6C9 { get; set; }

        public Guid? Post_Priority_6986BA50_58CF_ABCA_FB58_8FCAB694E6C9 { get; set; }

        [StringLength(4000)]
        public string Pre_Body_3D226BC1_0528_14EA_F3FB_3823A132B4F8 { get; set; }

        [StringLength(4000)]
        public string Post_Body_3D226BC1_0528_14EA_F3FB_3823A132B4F8 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(256)]
        public string Pre_Title_A24FDDD9_5BC0_B3D0_E014_1F98C0B9143E { get; set; }

        [StringLength(256)]
        public string Post_Title_A24FDDD9_5BC0_B3D0_E014_1F98C0B9143E { get; set; }

        [StringLength(256)]
        public string Pre_Id_8742B18B_0B63_CB19_6AFE_1EC418D9E27D { get; set; }

        [StringLength(256)]
        public string Post_Id_8742B18B_0B63_CB19_6AFE_1EC418D9E27D { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
