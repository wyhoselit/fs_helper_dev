namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CC_CMLastModFetchTime
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int CacheManagerID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(40)]
        public string TableName { get; set; }

        public int LastRetrievalTime { get; set; }

        public int ModificationTime { get; set; }

        public int FullRetrievalRequired { get; set; }

        public int? MyLastVSGModRefreshTime { get; set; }
    }
}
