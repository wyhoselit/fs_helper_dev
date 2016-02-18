namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class QDW_ServerGroupTable
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(255)]
        public string SiteName { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(255)]
        public string ViewName { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(255)]
        public string GroupName { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(255)]
        public string MachineName { get; set; }
    }
}
