namespace FSHelper.Nagios.Model
{
    #region

    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    #endregion

    public class NagiosServicePerformanceRawView : NagiosServicePerformanceView
    {
        public NagiosPerfValue PerfValue { get; set; }

        public override string ToString()
        {
            return this.ToJson(JsonFormatting.Indented);
        }
    }
}