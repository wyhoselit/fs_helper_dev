using System;

namespace FsHelper.Twm.Repository.Model
{
    public class TwmContact
    {
        public string Sn { get; set; }
        public string Hostname { get; set; }
        public string Adm1 { get; set; }
        public string Adm1_Phone { get; set; }
        public string Adm2 { get; set; }
        public string Adm2_Phone { get; set; }
        public string Instance { get; set; }
        public string Db_name { get; set; }

        public DateTime UpdateTime { get; set; } = DateTime.Now;

        public override string ToString()
        {
            return $"{Hostname}<{Instance + Db_name}>: {Adm1}({Adm1_Phone})\n {Adm2}({Adm2_Phone})";
        }
    }
}