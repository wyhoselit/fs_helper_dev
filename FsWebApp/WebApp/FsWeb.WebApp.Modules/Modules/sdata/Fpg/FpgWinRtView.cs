namespace FsWeb.WebApp.Modules.Modules.sdata.Fpg
{
    #region

    using System;

    using FsDashboard.Model;

    #endregion

    public class FpgWinRtView
    {
        public string DisplayName { get; set; }

        public DateTime ModificationTime { get; set; }

        public AlertState AlertState { get; set; }

        public string AlertColor { get; set; }

        public string Step1 { get; set; }

        public AlertState Step1AlertState { get; set; }

        public string Step1AlertColor { get; set; }

        public string Step1AlertDescription { get; set; }

        public string Step2 { get; set; }

        public AlertState Step2AlertState { get; set; }

        public string Step2AlertColor { get; set; }

        public string Step2AlertDescription { get; set; }

        public string Step3 { get; set; }

        public AlertState Step3AlertState { get; set; }

        public string Step3AlertColor { get; set; }

        public string Step3AlertDescription { get; set; }
    }
}