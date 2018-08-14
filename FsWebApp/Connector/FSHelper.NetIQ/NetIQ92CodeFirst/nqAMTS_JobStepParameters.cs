namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class nqAMTS_JobStepParameters
    {
        [Key]
        [Column(Order = 0)]
        public Guid StepID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Sequence { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(256)]
        public string ParamName { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(256)]
        public string ParamType { get; set; }

        public int? ParamSize { get; set; }

        [StringLength(4000)]
        public string ParamValue { get; set; }

        [StringLength(256)]
        public string ParamDirection { get; set; }
    }
}
