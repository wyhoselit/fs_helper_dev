#region

using System.Collections.Generic;
using Foreshow.Helper.Model;

#endregion

namespace Foreshow.Helper.FET.Model.LogStatus.View
{
    public class LogStatusNodes : List<LogStatusNode>
    {
        public string Information
        {
            get { return this.ToJson(JsonFormatting.Indented); }
        }
    }
}