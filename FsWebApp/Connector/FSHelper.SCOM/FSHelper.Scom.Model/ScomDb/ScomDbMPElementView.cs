namespace Scom.CodeFirst
{
    #region

    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    #endregion

    [Table("MPElementView")]
    public class ScomDbMPElementView
    {
        [Key]
        [Column(Order = 0)]
        public Guid MPElementId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string MPElementName { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(23)]
        public string MPElementType { get; set; }

        public Guid? ManagementPackId { get; set; }
    }
}