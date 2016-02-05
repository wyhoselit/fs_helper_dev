namespace FSHelper.Scom.Model
{
    public class ScomPerformanceDataFilter : ScomPerformanceDataView
    {
        public ScomPerformanceDataFilter()
        {
            SplitBy = "|";
        }

        public string SplitBy { get; set; }
    }
}