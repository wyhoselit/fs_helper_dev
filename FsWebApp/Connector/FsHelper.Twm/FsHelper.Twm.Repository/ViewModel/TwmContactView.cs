using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsHelper.Twm.Repository.Model;

namespace FsHelper.Twm.Repository.ViewModel
{
    public class TwmContactView : TwmContact
    {
        public TwmContactView()
            :this(new TwmContact())
        {
            
        }
        public TwmContactView(TwmContact contact)
        {
            Sn = contact.Sn;
            Hostname = contact.Hostname;
            Instance = contact.Instance;
            Db_name = contact.Db_name;
            Adm1 = contact.Adm1;
            Adm1_Phone = contact.Adm1_Phone;
            Adm2 = contact.Adm2;
            Adm2_Phone = contact.Adm2_Phone;
            
        }

        public virtual string Admins
        {
            get
            {
                if (Sn.IsEmpty()) return string.Empty;

                return $"{Adm1}\n{Adm2}";
            }
        }


        public virtual string AdminsPhone 
        {
            get
            {
                if (Sn.IsEmpty()) return string.Empty;

                return $"{Adm1}({Adm1_Phone})\n{Adm2}({Adm2_Phone})";
            } 
        } 
        
        
        public virtual string Key
        {
            get
            {
                if (!Instance.IsEmpty()) return $"{Hostname}:{Instance}";
                if (!Db_name.IsEmpty()) return $"{Hostname}:{Db_name}";
                return $"{Hostname}";
            }
        }

        public override string ToString()
        {
            return $"{Hostname}<{Key}>: {AdminsPhone}";
        }

    }
}
