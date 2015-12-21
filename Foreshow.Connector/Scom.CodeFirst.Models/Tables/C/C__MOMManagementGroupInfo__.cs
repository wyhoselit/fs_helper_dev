namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("__MOMManagementGroupInfo__")]
    public partial class C__MOMManagementGroupInfo__
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(256)]
        public string ManagementGroupName { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid ManagementGroupId { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(256)]
        public string DBVersion { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(256)]
        public string MOMAdminGroup { get; set; }

        [Key]
        [Column(Order = 4)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int EnableErrorReports { get; set; }

        [Key]
        [Column(Order = 5)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int QueueErrorReports { get; set; }

        [Key]
        [Column(Order = 6)]
        [MaxLength(8000)]
        public byte[] SecureCookie { get; set; }

        [Key]
        [Column(Order = 7)]
        [StringLength(3)]
        public string LanguageCode { get; set; }
    }
}
