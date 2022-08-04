using System;
using FSPSHelper.Helper;
using FSPSHelper.Model;
using FsWebMonitor.Helper;

namespace FsWebMonitor.Model
{
    public class NavigationTimeAnalysis
    {
        public double Apdex = 0;
        public int Sample =0;
        public double AppCacheTime;

        public DateTime CheckTime = DateTime.Now;

        public double ConnectTime;
        public double CRPComplete;
        public double CRPDCL;

        public double CRPInteractive;
        public double DnsTime;
        public int FrustratedCount = 0; // > SlaInms*4  

        public double LoadTime;
        public NavigationTiming NavigationTiming;

        public double PageLoadTime;
        public double ProcessTime;
        public double RedirectTime;
        public double RenderTime;
        public double RequestTime;
        public double ResourceTime;
        public double ResponseTime;
        public int SatisfiedCount = 0; // <=SlaInms
        public double SecureTime;
        public double SLATime;
        public double TcpTime;
        public int ToleratingCount = 0; // > SlaInms

        public double UnLoadTime;
        public string Url;
        public string DisplayName;
        public object Setting;

        public NavigationTimeAnalysis()
        {
        }

        public NavigationTimeAnalysis(NavigationTiming val)
        {
            NavigationTiming = val;
            var thisVal = NavigationTiming.ToNavigationTime();
            Url = thisVal.Url;
            //22Jan12 
            HttpStatusCode = thisVal.HttpStatusCode;
            
            //Setting = thisVal.Setting;

            CheckTime = thisVal.CheckTime;

            Success = thisVal.Success;
            Message = thisVal.Message;
            AppCacheTime = thisVal.AppCacheTime;
            ConnectTime = thisVal.ConnectTime;
            CRPComplete = thisVal.CRPComplete;
            CRPDCL = thisVal.CRPDCL;

            CRPInteractive = thisVal.CRPInteractive;
            DnsTime = thisVal.DnsTime;

            LoadTime = thisVal.LoadTime;

            PageLoadTime = thisVal.PageLoadTime;
            ProcessTime = thisVal.ProcessTime;
            RedirectTime = thisVal.RedirectTime;
            RenderTime = thisVal.RenderTime;
            RequestTime = thisVal.RequestTime;
            ResourceTime = thisVal.ResourceTime;
            ResponseTime = thisVal.ResponseTime;
            SecureTime = thisVal.SecureTime;
            TcpTime = thisVal.TcpTime;

            UnLoadTime = thisVal.UnLoadTime;
            NavigationPercent = thisVal.ToNavigationPercent();
        }

        //public NavigationTimeAnalysis(dynamic raw)
        //{
        //    NavigationTiming = new NavigationTiming(raw);
        //}
        public int HttpStatusCode { get;set;}

        public bool Success { get; set; }

        public string Message { get; set; }

        public NavigationTimeAnalysis NavigationPercent { get; set; }

        public override string ToString()
        {
            try
            {
                return this.ToJson(JsonFormatting.Indented);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return e.Message;
            }
        }
    }
}