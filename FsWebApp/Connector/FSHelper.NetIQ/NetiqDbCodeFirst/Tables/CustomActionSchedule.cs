namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CustomActionSchedule")]
    public partial class CustomActionSchedule
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int id { get; set; }

        [Key]
        [Column(Order = 1)]
        public string name { get; set; }

        public int? val0 { get; set; }

        public int? val1 { get; set; }

        public int? val2 { get; set; }

        public int? val3 { get; set; }

        public int? val4 { get; set; }

        public int? val5 { get; set; }

        public int? val6 { get; set; }
    }
}
