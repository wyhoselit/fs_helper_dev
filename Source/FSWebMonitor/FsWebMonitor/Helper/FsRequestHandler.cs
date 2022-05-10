using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using CefSharp;
using FsWebMonitor.Model;

namespace FsWebMonitor.Helper
{
    public class FsRequestHandler : IRequestHandler
    {
        private readonly string _password;
        private readonly string _userName;
        private FsResourceRequestHandler _handler;
        private bool _filter = false;
        private bool _disposed = false;

        List<FilterData> Filters = new List<FilterData>();

        public FsRequestHandler(string userName, string password)
        {
            _userName = userName;
            _password = password;
        }

        public FsRequestHandler(
            string userName,
            string password,
            string name, 
            string url, 
            FsHttpMethod method = FsHttpMethod.GET, 
            bool filter = false)
        {
            _userName = userName;
            _password = password;
            Filters.Add(new FilterData(name,url,method));
            _filter = filter;
        }
        public FsRequestHandler(
            Dictionary<string, string> urls,
            FsHttpMethod method = FsHttpMethod.GET,
            bool filter = false)
        {
            foreach (var url in urls)
            {
                Filters.Add(new FilterData(url.Key, url.Value,method));
            }
            _filter = filter;
        }
        //https://blog.csdn.net/jwb7832007/article/details/107823549

        public bool GetAuthCredentials(IWebBrowser chromiumWebBrowser, IBrowser browser, string originUrl, bool isProxy,
            string host, int port, string realm, string scheme, IAuthCallback callback)
        {
            // NOTE: If you do not wish to implement this method returning false is the default behaviour
            // We also suggest you explicitly Dispose of the callback as it wraps an unmanaged resource.
            using (callback)
            {
                callback.Continue(_userName, _password);
            }
            //https://stackoverflow.com/questions/49667634/winforms-cefsharp-authentication-popup-for-basic-authentication-not-show

            //https://stackoverflow.com/questions/49667634/winforms-cefsharp-authentication-popup-for-basic-authentication-not-show/49670543#49670543
            return true;
        }

        public IResourceRequestHandler GetResourceRequestHandler(IWebBrowser chromiumWebBrowser, IBrowser browser,
            IFrame frame, IRequest request, bool isNavigation, bool isDownload, string requestInitiator,
            ref bool disableDefaultHandling)
        {
            //throw new NotImplementedException();
            //https://blog.csdn.net/jwb7832007/article/details/107823549
            //FilterData
            var fd = Filters.FirstOrDefault(u => request.Url.Contains(u.Url)&& (u.Method == FsHttpMethod.None || $"{u.Method}".ToLower()== request.Method.ToString()));
            if(fd != null)
            {
                _handler = new FsResourceRequestHandler(fd,_filter);
                return _handler;
            }
            _handler = new FsResourceRequestHandler();
            
            return _handler;
        }

        public bool OnBeforeBrowse(IWebBrowser chromiumWebBrowser, IBrowser browser, IFrame frame, IRequest request,
            bool userGesture, bool isRedirect)
        {
            return false;
        }

        public bool OnCertificateError(IWebBrowser chromiumWebBrowser, IBrowser browser, CefErrorCode errorCode,
            string requestUrl, ISslInfo sslInfo, IRequestCallback callback)
        {
            // NOTE: If you do not wish to implement this method returning false is the default behaviour
            // We also suggest you explicitly Dispose of the callback as it wraps an unmanaged resource.
            //callback.Dispose();
            //return false;
            Task.Run(() =>
            {
                //NOTE: When executing the callback in an async fashion need to check to see if it's disposed
                if (!callback.IsDisposed)
                {
                    using (callback)
                    {
                        //We'll allow the expired certificate from badssl.com
                        //if (requestUrl.ToLower().Contains("https://expired.badssl.com/"))
                        //{
                            callback.Continue(true);
                        //}
                        //else
                        //{
                        //    callback.Continue(false);
                        //}
                    }
                }
            });
            //NOTE: When executing the callback in an async fashion need to check to see if it's disposed
            //if (!callback.IsDisposed)
            //{
            //    using (callback)
            //    {
            //        //To allow certificate
            //        //callback.Continue(true);
            //        //return true;
            //    }
            //}
            // 22Jan12 08H

            return true;
        }

        public void OnDocumentAvailableInMainFrame(IWebBrowser chromiumWebBrowser, IBrowser browser)
        {
            //throw new NotImplementedException();
        }

        public bool OnOpenUrlFromTab(IWebBrowser chromiumWebBrowser, IBrowser browser, IFrame frame, string targetUrl,
            WindowOpenDisposition targetDisposition, bool userGesture)
        {
            return OnOpenUrlFromTab(chromiumWebBrowser, browser, frame, targetUrl, targetDisposition, userGesture);
        }

        public void OnPluginCrashed(IWebBrowser chromiumWebBrowser, IBrowser browser, string pluginPath)
        {
            // TODO: Add your own code here for handling scenarios where a plugin crashed, for one reason or another.
        }

        public bool OnQuotaRequest(IWebBrowser chromiumWebBrowser, IBrowser browser, string originUrl, long newSize,
            IRequestCallback callback)
        {
            //NOTE: If you do not wish to implement this method returning false is the default behaviour
            // We also suggest you explicitly Dispose of the callback as it wraps an unmanaged resource.
            //callback.Dispose();
            //return false;

            //NOTE: When executing the callback in an async fashion need to check to see if it's disposed
            //if (!callback.IsDisposed)
            //{
            //    using (callback)
            //    {
            //        //Accept Request to raise Quota
            //        //callback.Continue(true);
            //        //return true;
            //    }
            //}

            return false;
        }

        public void OnRenderProcessTerminated(IWebBrowser chromiumWebBrowser, IBrowser browser,
            CefTerminationStatus status)
        {
            // TODO: Add your own code here for handling scenarios where the Render Process terminated for one reason or another.
            //  browserControl.Load(CefExample.RenderProcessCrashedUrl);
        }

        public void OnRenderViewReady(IWebBrowser chromiumWebBrowser, IBrowser browser)
        {
            //throw new NotImplementedException();
        }

        public bool OnSelectClientCertificate(IWebBrowser chromiumWebBrowser, IBrowser browser, bool isProxy,
            string host, int port, X509Certificate2Collection certificates, ISelectClientCertificateCallback callback)
        {
            return false;
        }

        ////22Jan03 12
        //public int OnResourceResponse(IWebBrowser browserControl, IBrowser browser, IFrame frame, IRequest request, IResponse response)
        //{
            
        //    return response.StatusCode ;
                
        //        //< 400 ? true: false;
        //}
    }
}