namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class QDW_DTSTracking
    {
        [Key]
        [Column(Order = 0)]
        public int idQDW_DTSTracking { get; set; }

        [Key]
        [Column(Order = 1)]
        public DateTime SQLTime { get; set; }

        [StringLength(255)]
        public string RDBServerName { get; set; }

        [StringLength(255)]
        public string RDBSQLServerName { get; set; }

        [StringLength(255)]
        public string RDBDatabaseName { get; set; }

        [StringLength(255)]
        public string Version { get; set; }

        [StringLength(255)]
        public string Description { get; set; }

        public Guid? DTSLineage_Full { get; set; }

        public int? DTSLineage_Short { get; set; }
    }
}
