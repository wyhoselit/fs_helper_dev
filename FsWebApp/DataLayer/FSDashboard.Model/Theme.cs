using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsDashboard.Model
{
    public class Theme
    {
        //https://psycodedeveloper.wordpress.com/2013/01/18/implementing-your-own-colour-themes-in-a-c-windows-forms-application/
        //http://tympanus.net/codrops/2011/12/08/25-examples-of-perfect-color-combinations-in-web-design/
        //http://www.onextrapixel.com/2013/10/25/40-stunning-website-designs-with-great-color-schemes/
        //https://premium.wpmudev.org/blog/choose-color-scheme-your-website/
        public string Background { get; set; }
        
        public string GagetForeground { get; set; }
        public string GagetBackground { get; set; }
        
        public string ItemForeground { get; set; }
        public string ItemBackground { get; set; }

        public string Critical { get; set; }
        public string Warning { get; set; }
        public string Information { get; set; }
        public string OnLine { get; set; }
        public string Unknown { get; set; }

        public string OffLine { get; set; }
    }
}
