using System;

namespace FsWebMonitor.Model
{
    public class NavigationTiming
    {
        public DateTime CheckTime = DateTime.Now;

        public NavigationTiming()
        {
        }

        //https://www.webpagetest.org/
        public NavigationTiming(dynamic raw)
        {
            if (raw == null) return;
            try
            {
                Raw = raw;
                Url = raw.Url;
                //Setting = raw.Setting;

                HttpStatusCode = raw.HttpStatusCode ?? 0;

                Success = raw.Success ?? false;
                Message = raw.Message ?? "";

                //https://w3c.github.io/navigation-timing/
                NavigationStart = raw.navigationStart ?? 0;

                RedirectStart = raw.redirectStart ?? 0;
                RedirectEnd = raw.redirectEnd ?? 0;

                UnloadEventStart = raw.unloadEventStart ?? 0;
                UnloadEventEnd = raw.unloadEventEnd ?? 0;

                FetchStart = raw.fetchStart ?? 0;

                DomainLookupEnd = raw.domainLookupEnd ?? 0;
                DomainLookupStart = raw.domainLookupStart ?? 0;

                ConnectStart = raw.connectStart ?? 0;
                SecureConnectionStart = raw.secureConnectionStart ?? 0;
                ConnectEnd = raw.connectEnd ?? 0;

                RequestStart = raw.requestStart ?? 0;
                ResponseStart = raw.responseStart ?? 0;
                ResponseEnd = raw.responseEnd ?? 0;

                DomInteractive = raw.domInteractive ?? 0;
                DomContentLoadedEventStart = raw.domContentLoadedEventStart ?? 0;
                DomContentLoadedEventEnd = raw.domContentLoadedEventEnd ?? 0;
                DomComplete = raw.domComplete ?? 0;
                DomLoading = raw.domLoading ?? 0;
                LoadEventStart = raw.loadEventStart ?? 0;
                LoadEventEnd = raw.loadEventEnd ?? 0;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        public string Url { get; set; }
        public object Setting { get; set; }

        public object Raw { get; set; }

        //22Jan12 
        public int HttpStatusCode { get; set; }
        public bool Success { get; set; }

        public string Message { get; set; }

        //public DateTime CheckTime => DateTimeOffset.FromUnixTimeMilliseconds(Convert.ToInt64(NavigationStart)).DateTime;

        //redirectEnd= 0
        //redirectStart= 0
        public double RedirectEnd { get; set; }
        public double RedirectStart { get; set; }


        //unloadEventEnd= 0
        //unloadEventStart= 0
        public double UnloadEventEnd { get; set; }
        public double UnloadEventStart { get; set; }


        //fetchStart= 1629356733265
        public double FetchStart { get; set; }

        //navigationStart= 1629356733000
        public double NavigationStart { get; set; }


        public double DomainLookupEnd { get; set; }
        public double DomainLookupStart { get; set; }


        //connectEnd= 1629356733301
        //connectStart= 1629356733266
        public double ConnectEnd { get; set; }
        public double ConnectStart { get; set; }

        //secureConnectionStart= 1629356733273
        public double SecureConnectionStart { get; set; }


        //requestStart= 1629356733301
        //responseEnd= 1629356733715
        //responseStart= 1629356733573
        public double RequestStart { get; set; }
        public double ResponseEnd { get; set; }

        public double ResponseStart { get; set; }


        //domComplete= 1629356734011
        //domContentLoadedEventEnd= 1629356733838
        //domContentLoadedEventStart= 1629356733838
        //domInteractive= 1629356733779
        //domLoading= 1629356733580
        //domainLookupEnd= 1629356733266
        //domainLookupStart= 1629356733266
        //marks when the page and all of its subresources are ready. as the name implies, all of the processing is complete and all of the resources on the page (images, etc.) have finished downloading - in other words, the loading spinner has stopped spinning.
        public double
            DomComplete { get; set; }

        public double DomContentLoadedEventEnd { get; set; }

        //typically marks when both the DOM and CSSOM are ready.  marks the point when both the DOM is ready and there are no stylesheets that are blocking JavaScript execution - meaning we can now (potentially) construct the render tree. 
        public double
            DomContentLoadedEventStart { get; set; }

        //marks when DOM is ready. marks the point when the browser has finished parsing all of the HTML and DOM construction is complete.
        public double
            DomInteractive { get; set; }


        //this is the starting timestamp of the entire process, the browser is about to start parsing the first received bytes of the HTML document.
        public double DomLoading { get; set; }


        //loadEventEnd= 1629356734016
        //loadEventStart= 1629356734011
        public double LoadEventEnd { get; set; }

        public double
            LoadEventStart
        {
            get;
            set;
        } //as a final step in every page load the browser fires an onload event which can trigger additional application logic.


        //toJSON= CefSharp.Internals.JavascriptCallbackProxy
    }
}