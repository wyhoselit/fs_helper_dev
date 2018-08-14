namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class nqAMTS_JobSchedules
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int JobID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string DefaultSeconds { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(256)]
        public string DefaultMinutes { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(256)]
        public string DefaultHours { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(256)]
        public string DefaultDayOfMonth { get; set; }

        [Key]
        [Column(Order = 5)]
        [StringLength(256)]
        public string DefaultMonth { get; set; }

        [Key]
        [Column(Order = 6)]
        [StringLength(256)]
        public string DefaultDayOfWeek { get; set; }

        [StringLength(256)]
        public string DefaultYear { get; set; }

        [StringLength(8)]
        public string DefaultStartTime { get; set; }

        public int? DefaultStartDay { get; set; }

        public int? DefaultStartMonth { get; set; }

        public int? DefaultStartYear { get; set; }

        [StringLength(8)]
        public string DefaultEndTime { get; set; }

        public int? DefaultEndDay { get; set; }

        public int? DefaultEndMonth { get; set; }

        public int? DefaultEndYear { get; set; }

        [StringLength(256)]
        public string ActiveSeconds { get; set; }

        [StringLength(256)]
        public string ActiveMinutes { get; set; }

        [StringLength(256)]
        public string ActiveHours { get; set; }

        [StringLength(256)]
        public string ActiveDayOfMonth { get; set; }

        [StringLength(256)]
        public string ActiveMonth { get; set; }

        [StringLength(256)]
        public string ActiveDayOfWeek { get; set; }

        [StringLength(256)]
        public string ActiveYear { get; set; }

        [StringLength(8)]
        public string ActiveStartTime { get; set; }

        public int? ActiveStartDay { get; set; }

        public int? ActiveStartMonth { get; set; }

        public int? ActiveStartYear { get; set; }

        [StringLength(8)]
        public string ActiveEndTime { get; set; }

        public int? ActiveEndDay { get; set; }

        public int? ActiveEndMonth { get; set; }

        public int? ActiveEndYear { get; set; }
    }
}
