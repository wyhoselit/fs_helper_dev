using Foreshow.Helper;
using Foreshow.Helper.Model;

namespace FSHelper.Icinga.Model
{

    #region

    #endregion

    public class IcingaServicePerformanceRawView : IcingaServicePerformanceView
    {
        public IcingaPerfValue IcingaPerfValue { get; set; }

        public override string ToString()
        {
            return this.ToJson(JsonFormatting.Indented);
        }
    }
}