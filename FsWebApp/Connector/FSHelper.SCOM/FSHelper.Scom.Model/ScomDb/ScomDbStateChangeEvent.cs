using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FSHelper.Scom.Model
{
    [Table("StateChangeEvent")]
    public class ScomDbStateChangeEvent
    {
        //[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        [Key]
        public Guid StateChangeEventId { get; set; }
        public Guid StateId { get; set; }
        public byte NewHealthState { get; set; }
        public byte OldHealthState { get; set; }
        public string Context { get; set; }
        public DateTime TimeGenerated { get; set; }
        public DateTime TimeAdded { get; set; }
    }
}