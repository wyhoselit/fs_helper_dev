using System;
using System.Collections.Generic;
using System.Threading;
using CefSharp;
using CefSharp.OffScreen;
using FSPSHelper.Helper;
using FsWebMonitor.Helper;

namespace FSWebMonitor
{
    public partial class FsWebHelper
    {
        // chromium does not manage timeouts, so we'll implement one
        private readonly ManualResetEvent manualResetEvent = new ManualResetEvent(false);
        
        //https://stackoverflow.com/questions/35471261/using-cefsharp-offscreen-to-retrieve-a-web-page-that-requires-javascript-to-rend
        public FsWebHelper():
            this(null)
        {
            
        }
        public FsWebHelper(object setting = null)
        {
            var shutdownOnExit = true;
            var javascript = false;
            var plugin = false;
            try
            {
                var thisSetting = setting.ToJObject();
                shutdownOnExit = thisSetting.GetJToken("shutdownOnExit")?.ToObject<bool>() ?? true;

                javascript = thisSetting.GetJToken("javascript")?.ToObject<bool>() ?? false;
                plugin = thisSetting.GetJToken("plugin")?.ToObject<bool>() ?? false;

                var username = thisSetting.GetJToken("username")?.ToString() ?? "";
                var password = thisSetting.GetJToken("password")?.ToString() ?? "";
                if (username.IsNotEmpty()) Username = username;
                if (password.IsNotEmpty()) Password = password;
            }
            catch (Exception e)
            {
                Console.WriteLine("FsWebHelper setting error");
                Console.WriteLine(e);
            }


            if (!Cef.IsInitialized)
            {
                var settings = new CefSettings()
                {
                    IgnoreCertificateErrors = true
                };
                //https://stackoverflow.com/questions/52719498/how-to-fix-sso-connet-with-cefsharp-offline-browser-to-webserver-hosted-by-self
                //https://github.com/cefsharp/CefSharp/issues/1802
                //https://bitbucket.org/chromiumembedded/cef/issues/1150/ntlm-authentication-issue

                //settings.CefCommandLineArgs.Add("ignore-certificate-errors");
                settings.CefCommandLineArgs.Add("auth-server-whitelist","*");
                settings.CefCommandLineArgs.Add("auth-delegate-whitelist","*");
                settings.CefCommandLineArgs.Add("auth-negotiate-delegate-whitelist", "*");
                //https://github.com/cefsharp/CefSharp/issues/1711
                settings.CefCommandLineArgs.Add("allow-cross-origin-auth-prompt", "1");

                //{
                //    //By default CefSharp will use an in-memory cache, you need to     specify a Cache Folder to persist data
                //    CachePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                //        "CefSharp\\Cache")
                //};

                //Autoshutdown when closing
                CefSharpSettings.ShutdownOnExit = shutdownOnExit;

                //Perform dependency check to make sure all relevant resources are in our     output directory.
                Cef.Initialize(settings, true, browserProcessHandler: null);
            }

            var browserSettings = new BrowserSettings();
            //21.10.26 bug fixed for waiting javascript alert
            if(javascript == false)
                browserSettings.Javascript = CefState.Disabled;

            if(plugin == false)
                browserSettings.Plugins = CefState.Disabled;
            //browserSettings.


            RequestContext = new RequestContext();
            Page = new ChromiumWebBrowser("", browserSettings, RequestContext);
            //21.10.26 bug fixed for waiting javascript alert
            var jsHandler = new FsJsDialogHandler();
            Page.JsDialogHandler = jsHandler;

            PageInitialize();
        }

        public bool Error = false;
        public int HttpStatusCode ;

        public string ErrorMessage {get;set;}

        public string Username { get; set; }

        public string Password { get; set; }

        //https://stackoverflow.com/questions/52394485/how-to-get-cefsharp-to-work-with-configuration-anycpu-in-vs-common-library/52399457
        public ChromiumWebBrowser Page { get; }
        public RequestContext RequestContext { get; }

        private string _url ;

        public void OpenUrl(string url,
            object setting = null)
        {
            try
            {
                Error = false;
                ErrorMessage = string.Empty;
                _url = url;
                var thisSetting = setting.ToJObject();
                var thisUrl = thisSetting.GetJToken("url")?.ToString() ?? url;

                var username = thisSetting.GetJToken("username")?.ToString() ?? "";
                var password = thisSetting.GetJToken("password")?.ToString() ?? "";
                if (username.IsNotEmpty()) Username = username;
                if (password.IsNotEmpty()) Password = password;
                
                
                var timeout = thisSetting.GetJToken("timeout")?.ToObject<int>() ?? 60;


                if (Username.IsNotEmpty() || Password.IsNotEmpty())
                    Page.RequestHandler = new FsRequestHandler(Username, Password);

                try
                {

                    Uri thisURI;

                    if(Uri.TryCreate(thisUrl, UriKind.Absolute, out thisURI))
                    {
                        var host = thisURI.Authority;
                        var settings = new Dictionary<string, string>
                        {
                            ["auth.server_whitelist"] = $"*{host}*",
                            ["auth.negotiate_delegate_whitelist"] = $"*{host}*",
                            // only set-able via policies/registry :/
                            // ["auth.schemes"] = "ntlm" // "basic", "digest", "ntlm", "negotiate"
                            ["auth.schemes"] = "negotiate"
                        };
                        foreach (var s in settings)
                            if (!Page.RequestContext.SetPreference(s.Key, s.Value, out var error))
                            {
                                ErrorMessage += $"Error: {s.Key}: {error}";
                                Console.WriteLine($"Error setting '{s.Key}': {error}");
                            }
                    }
                }
                catch(Exception e)
                {
                    Console.WriteLine($"Set auth Error: {thisUrl}: {e.Message}");
                }
              
                Page.LoadingStateChanged += PageLoadingStateChanged;
                Page.LoadError += PageLoadError;
                Page.FrameLoadEnd += PageFrameLoadEnd;

                //Page.StatusMessage += PageStatusMessage;

                if (Page.IsBrowserInitialized)
                {
                    
                    Page.Load(thisUrl);
                    
                    //create a 60 sec timeout 
                    var isSignalled = manualResetEvent.WaitOne(TimeSpan.FromSeconds(timeout));
                    manualResetEvent.Reset();
                    

                    //As the request may actually get an answer, we'll force stop when the timeout is passed
                    if (!isSignalled) Page.Stop();
                }
            }
            catch (ObjectDisposedException)
            {
                //happens on the manualResetEvent.Reset(); when a cancelation token has disposed the context
            }

            Page.LoadingStateChanged -= PageLoadingStateChanged;
        }

        private void PageFrameLoadEnd(object sender, FrameLoadEndEventArgs e)
        {
            //https://stackoverflow.com/questions/63878372/is-there-any-possibility-to-get-status-code-i-e-200-301-302-after-loading-htm
            Console.WriteLine($"PageFrameLoadEnd: {e.Url} {e.HttpStatusCode}");
            
            if(e.Url != e.Browser.MainFrame.Url)
            {
                //not check url pass
                return;
            }
            HttpStatusCode = e.HttpStatusCode;
            if (e.HttpStatusCode == 0)
            {
                return;
            }
            if (e.HttpStatusCode <= 100 || e.HttpStatusCode == 400 || e.HttpStatusCode > 403)
            {
                ErrorMessage = $"{e.Url} return {e.HttpStatusCode}";
                Error = true;
            }
            else
            {
                Error = false;
                ErrorMessage= string.Empty;
            }
        }

        //private void PageStatusMessage(object sender, StatusMessageEventArgs e)
        //{
        //    Console.WriteLine(e.Value);
        //}

        private void PageLoadError(object sender, LoadErrorEventArgs e)
        {
            //https://github.com/cefsharp/CefSharp.MinimalExample/blob/master/CefSharp.MinimalExample.WinForms/BrowserForm.cs
            Error = true;
            ErrorMessage = $"{e.FailedUrl} with error ({e.ErrorCode}) {e.ErrorText}";
            if(e.ErrorCode == CefErrorCode.Aborted)
            {
                Console.WriteLine($"PageLoadError: {ErrorMessage}");
                return;
            }

        }

        private void PageLoadingStateChanged(object sender, LoadingStateChangedEventArgs e)
        {
            // Check to see if loading is complete - this event is called twice, one when loading starts
            // second time when it's finished
            if (!e.IsLoading) manualResetEvent.Set();
        }

        /// <summary>
        ///     Wait until page initialization
        /// </summary>
        private void PageInitialize()
        {
            SpinWait.SpinUntil(() => Page.IsBrowserInitialized);
        }
    }
}