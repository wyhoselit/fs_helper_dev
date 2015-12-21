namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DeployItemStaging")]
    public partial class DeployItemStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid DeployItemId { get; set; }

        [Key]
        [Column(Order = 1)]
        public string DeployItemName { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid DeploySequenceId { get; set; }

        public Guid? MPElementId { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(255)]
        public string DeployerAssemblyName { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(255)]
        public string Outcome { get; set; }

        [Key]
        [Column(Order = 5)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int StatusId { get; set; }

        [Key]
        [Column(Order = 6)]
        public bool ForDelete { get; set; }

        [Key]
        [Column(Order = 7)]
        public byte[] Deployer { get; set; }

        [Key]
        [Column(Order = 8, TypeName = "xml")]
        public string Entity { get; set; }

        public DateTime? Execution { get; set; }
    }
}
