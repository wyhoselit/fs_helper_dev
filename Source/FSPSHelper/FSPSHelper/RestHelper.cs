using System;
using System.Net;
using System.Reflection;
using log4net;
using RestSharp;
using RestSharp.Serializers.Utf8Json;

namespace FSPSHelper
{
    public partial class RestHelper
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private string _baseUrl;
        private TimeSpan _cacheTime;

        public IRestClient RestClient;

        public RestHelper(string baseUrl)
            : this(baseUrl, 60)
        {
        }

        public RestHelper(string baseUrl, int cacheInSec)
        {
            ServicePointManager.SecurityProtocol =
                SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
            //bypass ssl validation check globally for whole application.
            ServicePointManager.ServerCertificateValidationCallback +=
                (sender, certificate, chain, sslPolicyErrors) => true;

            _baseUrl = baseUrl;
            _cacheTime = TimeSpan.FromSeconds(cacheInSec);
            RestClient = new RestClient(baseUrl);
            RestClient.RemoteCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;
            RestClient.UseUtf8Json();

        }
    }
}