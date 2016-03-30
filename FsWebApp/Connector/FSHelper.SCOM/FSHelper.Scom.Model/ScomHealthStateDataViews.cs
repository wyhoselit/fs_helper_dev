using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FSHelper.Scom.Model
{
    using Foreshow.Helper;

    public class ScomHealthStateDataViews : List<ScomHealthStateDataView>
    {
        public ScomHealthStateDataViews()
        {
            
        }

        public ScomHealthStateDataViews(IEnumerable<ScomHealthStateDataView> views )
        {
            if (views.IsNull() || !views.Any())
            {
                return;
            }
            AddRange(views);
        }

        public ScomHealthStateDataViews(params ScomHealthStateDataView[] views)
        {
            if (views.IsNull() || !views.Any())
            {
                return;
            }
            AddRange(views);
        }
    }
}
