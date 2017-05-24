using System;

namespace FsDashboard.Model.ViewModel
{
    #region

    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    #endregion

    [Serializable]
    public class TopNPerfAnalysisView : TopNAnalysisView
    {
        public override string ToString()
        {
            return this.ToJson(JsonFormatting.Indented);
        }
    }
}