using System.ComponentModel.DataAnnotations.Schema;

namespace FsHelper.Netiq.Model
{
    [Table("timezone")]
    public class NetiqDbTimezone
    {
        public int id { get; set; }
        public int objid { get; set; }
        public int time { get; set; }
        public int bias { get; set; }
        public int activebias { get; set; }
        public int mt { get; set; }
        //public virtual object Object { get; set; }
    }
}