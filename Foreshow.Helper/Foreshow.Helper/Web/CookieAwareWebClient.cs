using System;
using System.Collections.Specialized;
using System.Net;
using System.Text;

namespace Foreshow.Helper.Web
{
    public class CookieAwareWebClient : WebClient
    {
        public CookieAwareWebClient(CookieContainer container)
        {
            CookieContainer = container;
        }

        public CookieAwareWebClient()
            : this(new CookieContainer())
        {
        }

        public CookieContainer CookieContainer { get; private set; }
        //https://channel9.msdn.com/Forums/TechOff/162017-Using-WebClient-to-enter-Form-based-Auth-system-How
        //http://stackoverflow.com/questions/17183703/using-webclient-or-webrequest-to-login-to-a-website-and-access-data
        //http://stackoverflow.com/questions/11118712/webclient-accessing-page-with-credentials
        //https://blog.kulman.sk/nancyfx-authentication-for-rest-api/
        public void Login(string loginPageAddress, NameValueCollection loginData)
        {
            CookieContainer container;

            var request = (HttpWebRequest) WebRequest.Create(loginPageAddress);

            request.Method = "POST";
            request.ContentType = "application/x-www-form-urlencoded";
            var buffer = Encoding.ASCII.GetBytes(loginData.ToString());
            request.ContentLength = buffer.Length;
            var requestStream = request.GetRequestStream();
            requestStream.Write(buffer, 0, buffer.Length);
            requestStream.Close();

            container = request.CookieContainer = new CookieContainer();

            var response = request.GetResponse();
            response.Close();
            CookieContainer = container;
        }

        protected override WebRequest GetWebRequest(Uri address)
        {
            var request = (HttpWebRequest) base.GetWebRequest(address);
            request.CookieContainer = CookieContainer;
            return request;
        }
    }
}