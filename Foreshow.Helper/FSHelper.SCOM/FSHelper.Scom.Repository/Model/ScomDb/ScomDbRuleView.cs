using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FSHelper.Scom.Repository.Model
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.SqlTypes;

    [Table("RuleView")]
    public class ScomDbRuleView
    {
        //http://stackoverflow.com/questions/425389/c-sharp-equivalent-of-sql-server-datatypes
        //uniqueidentifier              SqlGuid                       Guid 
        [Key]
        [Column(Order = 0)]
        public Guid Id { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string Name { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 3)]
        public Guid TargetMonitoringClassId { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(256)]
        public string Category { get; set; }

        [Key]
        [Column(Order = 5)]
        public byte Enabled { get; set; }

        [Key]
        [Column(Order = 6)]
        public bool ConfirmDelivery { get; set; }

        [Key]
        [Column(Order = 7)]
        public byte Priority { get; set; }

        [Key]
        [Column(Order = 8)]
        public bool Remotable { get; set; }

        [Key]
        [Column(Order = 9)]
        public byte DiscardLevel { get; set; }

        [Key]
        [Column(Order = 10)]
        public DateTime TimeAdded { get; set; }

        [Key]
        [Column(Order = 11)]
        public DateTime LastModified { get; set; }

        [Key]
        [Column(Order = 12)]
        public bool ContentReadable { get; set; }

        public string DisplayName { get; set; }

        [StringLength(3)]
        public string LanguageCode { get; set; }

        public string Description { get; set; }

    }
}
