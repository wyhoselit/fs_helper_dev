namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Dell$LicenseConfigurationDiscovery$Sink")]
    public partial class MT_Dell_LicenseConfigurationDiscovery_Sink
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string TimeOutSeconds_9A4747F4_4236_992B_21F6_DEAB304CA54D { get; set; }

        [Required]
        [StringLength(256)]
        public string InstanceID_08B269CC_DB8C_FA59_B800_6B942F7EE851 { get; set; }

        [StringLength(256)]
        public string LicenseWebServerURL_2D2EB950_22A6_7610_B5AC_FA432EEE3F21 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
