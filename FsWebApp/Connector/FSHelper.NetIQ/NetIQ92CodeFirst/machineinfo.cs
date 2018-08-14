namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("machineinfo")]
    public partial class machineinfo
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int objid { get; set; }

        public int msobjid { get; set; }

        public int daylight { get; set; }

        public int status { get; set; }

        public int? modificationtime { get; set; }

        public int? ms2objid { get; set; }

        public virtual Object Object { get; set; }
    }
}
