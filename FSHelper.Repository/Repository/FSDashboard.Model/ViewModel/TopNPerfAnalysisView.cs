using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsDashboard.Model
{
    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    public class TopNPerfAnalysisView :TopNAnalysisView
    {
        public override string ToString()
        {
            return this.ToJson(JsonFormatting.Indented);
        }
    }
}
