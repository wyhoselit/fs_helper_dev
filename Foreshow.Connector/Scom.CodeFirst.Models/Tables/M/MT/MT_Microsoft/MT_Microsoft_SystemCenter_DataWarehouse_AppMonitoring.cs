namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$DataWarehouse$AppMonitoring")]
    public partial class MT_Microsoft_SystemCenter_DataWarehouse_AppMonitoring
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(255)]
        public string MainDatabaseServerName_5C00C79B_6B71_6EEE_4ADE_80C11F84527A { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(255)]
        public string MainDatabaseName_1541A5D9_3632_15A7_AA6A_6490BD26F458 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
