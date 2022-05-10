using System;
using CefSharp;
using FsWebMonitor.Model;

namespace FsWebMonitor.Helper
{
    public class FsResourceRequestHandler : IResourceRequestHandler
    {
        private readonly bool _filter;

        private bool Disposed;

        //https://blog.csdn.net/jwb7832007/article/details/107823549
        public FsResourceRequestHandler()
        {
        }

        public FsResourceRequestHandler(FilterData filterData, bool filter)
        {
            FilterData = filterData;
            _filter = filter;
        }

        public FilterData FilterData { get; set; }

        public void Dispose()
        {
            if (Disposed)
                return;
            Disposed = true;
        }

        public ICookieAccessFilter GetCookieAccessFilter(IWebBrowser chromiumWebBrowser, IBrowser browser, IFrame frame,
            IRequest request)
        {
            return null;
        }

        public CefReturnValue OnBeforeResourceLoad(IWebBrowser chromiumWebBrowser, IBrowser browser, IFrame frame,
            IRequest request,
            IRequestCallback callback)
        {
            return CefReturnValue.Continue;
        }

        public IResourceHandler GetResourceHandler(IWebBrowser chromiumWebBrowser, IBrowser browser, IFrame frame,
            IRequest request)
        {
            return null;
        }

        public void OnResourceRedirect(IWebBrowser chromiumWebBrowser, IBrowser browser, IFrame frame, IRequest request,
            IResponse response, ref string newUrl)
        {
        }

        public bool OnResourceResponse(IWebBrowser chromiumWebBrowser, IBrowser browser, IFrame frame, IRequest request,
            IResponse response)
        {
            return false;
        }

        public IResponseFilter GetResourceResponseFilter(IWebBrowser chromiumWebBrowser, IBrowser browser, IFrame frame,
            IRequest request, IResponse response)
        {
            if (FilterData == null)
                return null;

            var fil = new FsResponseFilter(_filter);
            FilterData.AddFilter(request.Identifier, fil);
            return fil;
        }

        public void OnResourceLoadComplete(IWebBrowser chromiumWebBrowser, 
            IBrowser browser, IFrame frame,
            IRequest request,
            IResponse response, 
            UrlRequestStatus status, 
            long receivedContentLength
            )
        {
            if (request.Url == browser.MainFrame.Url)
            {
                //chromiumWebBrowser.GetBrowser().MainFrame.Url
                Console.WriteLine($"{browser.MainFrame.Url} return {response.StatusCode}");
                if (response.StatusCode > 99 || response.StatusCode < 400) return;

                status = UrlRequestStatus.Failed;
            }

            //var url = new Uri(request.Url);
            //if (url.Scheme == CefSharpSchemeHandlerFactory.SchemeName && memoryStream != null)
            //    {
            //    //TODO: Do something with the data here
            //    var data = memoryStream.ToArray();
            //    var dataLength = data.Length;
            //    //NOTE: You may need to use a different encoding depending on the request
            //    var dataAsUtf8String = Encoding.UTF8.GetString(data);
            //    }
        }

        public bool OnProtocolExecution(IWebBrowser chromiumWebBrowser, IBrowser browser, IFrame frame,
            IRequest request)
        {
            return false;
        }
    }
}