namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_System$Announcement$Item")]
    public partial class MTV_System_Announcement_Item
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(4000)]
        public string Body_3D226BC1_0528_14EA_F3FB_3823A132B4F8 { get; set; }

        [Key]
        [Column(Order = 1)]
        public DateTime ExpirationDate_DDB905FF_A923_F97D_D00B_6430C2CD5E95 { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(256)]
        public string Id_8742B18B_0B63_CB19_6AFE_1EC418D9E27D { get; set; }

        public Guid? Priority_6986BA50_58CF_ABCA_FB58_8FCAB694E6C9 { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(256)]
        public string Title_A24FDDD9_5BC0_B3D0_E014_1F98C0B9143E { get; set; }
    }
}
