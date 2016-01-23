namespace FsDashboard.Repository.Models.ViewModel
{
    #region

    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    #endregion

    public class TopNPerfAnalysisView : TopNAnalysisView
    {
        public override string ToString()
        {
            return this.ToJson(JsonFormatting.Indented);
        }
    }
}