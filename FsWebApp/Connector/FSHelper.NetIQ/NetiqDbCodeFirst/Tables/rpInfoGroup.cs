namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("rpInfoGroup")]
    public partial class rpInfoGroup
    {
        [Key]
        [Column(Order = 0)]
        public int idInfoGroup { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(255)]
        public string Name { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(1000)]
        public string Description { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(255)]
        public string AggregationName { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(4000)]
        public string Aggregation { get; set; }

        [Key]
        [Column(Order = 5)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Status { get; set; }

        [Key]
        [Column(Order = 6)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int MaxItemID { get; set; }

        public int? TextPointerID { get; set; }
    }
}
