namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DataSource")]
    public partial class DataSource
    {
        [Key]
        [Column(Order = 0)]
        public int idDataSource { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(255)]
        public string DataSourceName { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(255)]
        public string ServerName { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(255)]
        public string DatabaseName { get; set; }

        [StringLength(255)]
        public string SubDatabaseName { get; set; }

        public int? Type { get; set; }

        [StringLength(255)]
        public string UserName { get; set; }

        [MaxLength(255)]
        public byte[] Passwd { get; set; }
    }
}
