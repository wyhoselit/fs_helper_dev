using System;
using System.Collections.Generic;
using System.Text;
using CefSharp;

namespace FsWebMonitor.Helper
{
    public class FsRequestContextHandler: IRequestContextHandler
    {
        public void OnRequestContextInitialized(IRequestContext requestContext)
        {
            var settings = new Dictionary<string, string>
            {
                ["auth.server_whitelist"] = $"*",
                ["auth.negotiate_delegate_whitelist"] = $"*",
                // only set-able via policies/registry :/
                 ["auth.schemes"] = "negotiate" // "basic", "digest", "ntlm", "negotiate"
            };

            //https://stackoverflow.com/questions/52719498/how-to-fix-sso-connet-with-cefsharp-offline-browser-to-webserver-hosted-by-self
            foreach (var s in settings)
                if (!requestContext.SetPreference(s.Key, s.Value, out var error))
                    Console.WriteLine($"Error setting '{s.Key}': {error}");
        }

        public bool OnBeforePluginLoad(string mimeType, string url, bool isMainFrame, string topOriginUrl, WebPluginInfo pluginInfo,
            ref PluginPolicy pluginPolicy)
        {
            return true;
            throw new NotImplementedException();
        }

        public IResourceRequestHandler GetResourceRequestHandler(IBrowser browser, IFrame frame, IRequest request, bool isNavigation,
            bool isDownload, string requestInitiator, ref bool disableDefaultHandling)
        {
            return null ;
            throw new NotImplementedException();
            
        }
    }
}
