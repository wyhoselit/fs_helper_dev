namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class nqAMTS_JobSteps
    {
        [Key]
        [Column(Order = 0)]
        public Guid StepID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int JobID { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Sequence { get; set; }

        [StringLength(256)]
        public string Name { get; set; }

        [StringLength(4000)]
        public string Description { get; set; }

        [Key]
        [Column(Order = 3)]
        public string Command { get; set; }
    }
}
