using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FsHelper.Netiq.Model
{
    [Table("JobObject")]
    public class NetiqDbJobObject
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int JobID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int TargetObjID { get; set; }

        public int ModificationTime { get; set; }
        public int RootSrvObjID { get; set; }
        public int Status { get; set; }

        [Column(TypeName = "timestamp")]
        [MaxLength(8)]
        [Timestamp]
        public byte[] tStamp { get; set; }
    }
}