namespace FsHelper.Netiq.Model
{
    #region

    using System;

    using Foreshow.Helper;

    #endregion

    public class NetiqPerformanceDataView : NetiqDataView
    {
        
        public string Units { get; set; }

        

        public override string ToString()
        {
            return this.ToJsonNullIgnore();
        }
    }
}