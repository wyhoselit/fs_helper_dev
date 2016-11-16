using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;

namespace FSHelper.Scom.Model
{
    public class ScomAlertDataViews: List<ScomAlertDataView>
    {
        public ScomAlertDataViews()
        {
            
        }

        public ScomAlertDataViews(IEnumerable<ScomAlertDataView> views )
        {
            if (views.IsNull() || !views.Any())
            {
                return;
            }
            AddRange(views);
        }

        public ScomAlertDataViews(params ScomAlertDataView[] views)
        {
            if (views.IsNull() || !views.Any())
            {
                return;
            }
            AddRange(views);
        }
    }
}
