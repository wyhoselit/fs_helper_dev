namespace FsDashboard.Model.ViewModel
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
