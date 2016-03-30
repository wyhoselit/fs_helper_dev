namespace FSHelper.Scom.Model
{
    public class ScomPerformanceDataFilter : ScomPerformanceDataView
    {
        public ScomPerformanceDataFilter()
        {
            SplitBy = " ";
        }

        public string Age { get; set; }
        public string SplitBy { get; set; }
    }
}