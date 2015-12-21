namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$SiteManagementServer_Log")]
    public partial class MT_Microsoft_SystemCenter_SiteManagementServer_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_SiteId_04AA9779_125D_CDD9_18C6_FB1CA1E7F1C7 { get; set; }

        [StringLength(256)]
        public string Post_SiteId_04AA9779_125D_CDD9_18C6_FB1CA1E7F1C7 { get; set; }

        [StringLength(256)]
        public string Pre_SiteName_642EB7B2_3CB5_E159_D3E0_559FF93A5AF7 { get; set; }

        [StringLength(256)]
        public string Post_SiteName_642EB7B2_3CB5_E159_D3E0_559FF93A5AF7 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
