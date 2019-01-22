using System;
using Foreshow.Helper;
using Foreshow.Helper.Model;

namespace FsDashboard.Model.ViewModel
{
    #region

    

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