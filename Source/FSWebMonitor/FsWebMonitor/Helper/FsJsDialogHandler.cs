using System;
using System.Collections.Generic;
using System.Text;
using CefSharp;

namespace FsWebMonitor.Helper
{
    public class FsJsDialogHandler :IJsDialogHandler
    {
        //https://stackoverflow.com/questions/41748935/issue-avoiding-js-alert-in-cefsharp-browser
        public bool OnJSDialog(IWebBrowser chromiumWebBrowser, IBrowser browser, string originUrl, CefJsDialogType dialogType,
            string messageText, string defaultPromptText, IJsDialogCallback callback, ref bool suppressMessage)
        {
            //suppressMessage = true;
            callback.Continue(true);
            return true;
        }

        public bool OnBeforeUnloadDialog(IWebBrowser chromiumWebBrowser, IBrowser browser, string messageText, bool isReload,
            IJsDialogCallback callback)
        {
            callback.Continue(true);
            return true;
        }

        public void OnResetDialogState(IWebBrowser chromiumWebBrowser, IBrowser browser)
        {
            //throw new NotImplementedException();
        }

        public void OnDialogClosed(IWebBrowser chromiumWebBrowser, IBrowser browser)
        {
            //throw new NotImplementedException();
        }
    }
}
