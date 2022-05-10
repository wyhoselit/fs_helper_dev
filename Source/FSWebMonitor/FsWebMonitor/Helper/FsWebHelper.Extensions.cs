using System;
using FSPSHelper.Helper;
using FsWebMonitor.Model;

namespace FsWebMonitor.Helper
{
    public static class FsWebHelperHelper
    {
        public static NavigationTimeAnalysis ToNavigationTime(this NavigationTiming val)
        {
            //https://w3c.github.io/navigation-timing/
            var result = new NavigationTimeAnalysis();


            //return Time
            if (val == null) return result;
            result.Success = val.Success;
            result.Message = val.Message;
            result.Url = val.Url;
            result.CheckTime = val.CheckTime;
            //fix large number
            if (val.LoadEventEnd == 0 && val.NavigationStart == 0)
            {
                Console.WriteLine("ToNavigationTime: no LoadEventEnd NavigationStart");
                Console.WriteLine(val);

                return result;
            }

            //fix no LoadEventEnd fixed
            var now = DateTime.Now.DateTimeToUnixTimeMilliseconds();
            if (val.LoadEventEnd.IsNull() || val.LoadEventEnd <= 0) val.LoadEventEnd = now;
            //1229 16 bug fixed negative value??
            if (val.LoadEventEnd > 0)
            {
                result.PageLoadTime = val.LoadEventEnd - val.NavigationStart;

                if (result.PageLoadTime <= 0) return result;

                result.LoadTime = val.LoadEventEnd - val.DomComplete; // val.LoadEventStart;

                //renderTime = perfData.domComplete - perfData.domLoading;
                result.RenderTime = val.LoadEventEnd - val.ResponseEnd; // val.DomLoading;
            }


            if (val.RedirectEnd > 0)
                //11.1/21 15
                //0107/21 10 count from fetchstart
                result.RedirectTime = val.FetchStart - val.NavigationStart; // val.RedirectStart;
            if (val.UnloadEventEnd > 0)
                //11.1/21 16
                //0107/21 10 count from fetchstart
                result.UnLoadTime = val.FetchStart - val.NavigationStart; //val.UnloadEventStart;

            //0107/21 10 count from fetchstart
            if (val.FetchStart > 0)
                result.AppCacheTime = val.DomainLookupStart - val.FetchStart;


            //val.RedirectEnd > 0
            //? val.DomainLookupStart - val.RedirectEnd
            //: val.DomainLookupStart - val.NavigationStart; //val.FetchStart;
            if (val.DomainLookupEnd > 0) result.DnsTime = val.DomainLookupEnd - val.DomainLookupStart;
            if (val.ConnectEnd > 0) result.TcpTime = val.ConnectEnd - val.DomainLookupEnd; //val.ConnectStart;
            if (val.SecureConnectionStart > 0) result.SecureTime = val.SecureConnectionStart - val.ConnectStart;
            //connectTime = perfData.respoPagePagesdfjdksl;fjsadfc vxfcdasdfasdfsdfnseEnd - perfData.requestStart;
            if (val.ResponseEnd > 0)
            {
                result.ConnectTime = val.ResponseEnd - val.DomainLookupEnd; //val.RequestStart;
                result.ResponseTime = val.ResponseEnd - val.ResponseStart;
                //https://developer.mozilla.org/en-US/docs/Web/API/Navigation_timing_API

                result.ResourceTime = val.ResponseEnd - val.NavigationStart;
            }

            if (val.ResponseStart > 0) result.RequestTime = val.ResponseStart - val.ConnectEnd; // val.RequestStart;
            if (val.DomInteractive > 0)
                //Critical Rendering Path
                //https://developers.google.com/web/fundamentals/performance/critical-rendering-path/measure-crp
                result.CRPInteractive = val.DomInteractive - val.DomLoading;
            if (val.DomContentLoadedEventStart > 0) result.CRPDCL = val.DomContentLoadedEventStart - val.DomLoading;
            if (val.DomComplete > 0)
            {
                result.CRPComplete = val.DomComplete - val.DomLoading;
                result.ProcessTime = val.DomComplete - val.ResponseEnd; // val.DomLoading;
            }

            return result;
        }

        public static NavigationTimeAnalysis ToNavigationPercent(this NavigationTiming val)
        {
            var result = new NavigationTimeAnalysis();
            //return Time
            if (val == null) return result;
            return val.ToNavigationTime().ToNavigationPercent();
        }

        public static NavigationTimeAnalysis ToNavigationPercent(this NavigationTimeAnalysis navTime)
        {
            var result = new NavigationTimeAnalysis();
            //return Time
            if (navTime == null) return result;
            if (navTime.PageLoadTime == 0) return result;

            result.ResourceTime = Math.Round(navTime.ResourceTime * 100 / navTime.PageLoadTime, 2);
            result.RedirectTime = Math.Round(navTime.RedirectTime * 100 / navTime.PageLoadTime, 2);
            result.UnLoadTime = Math.Round(navTime.UnLoadTime * 100 / navTime.PageLoadTime, 2);
            result.AppCacheTime = Math.Round(navTime.AppCacheTime * 100 / navTime.PageLoadTime, 2);
            result.DnsTime = Math.Round(navTime.DnsTime * 100 / navTime.PageLoadTime, 2);

            result.TcpTime = Math.Round(navTime.TcpTime * 100 / navTime.PageLoadTime, 2);
            result.SecureTime = Math.Round(navTime.SecureTime * 100 / navTime.PageLoadTime, 2);

            result.ConnectTime = Math.Round(navTime.ConnectTime * 100 / navTime.PageLoadTime, 2);
            result.RequestTime = Math.Round(navTime.RequestTime * 100 / navTime.PageLoadTime, 2);
            result.ResponseTime = Math.Round(navTime.ResponseTime * 100 / navTime.PageLoadTime, 2);

            result.RenderTime = Math.Round(navTime.RenderTime * 100 / navTime.PageLoadTime, 2);
            result.CRPInteractive = Math.Round(navTime.CRPInteractive * 100 / navTime.PageLoadTime, 2);
            result.CRPDCL = Math.Round(navTime.CRPDCL * 100 / navTime.PageLoadTime, 2);
            result.CRPComplete = Math.Round(navTime.CRPComplete * 100 / navTime.PageLoadTime, 2);

            result.ProcessTime = Math.Round(navTime.ProcessTime * 100 / navTime.PageLoadTime, 2);
            result.LoadTime = Math.Round(navTime.LoadTime * 100 / navTime.PageLoadTime, 2);

            return result;
        }
    }
}