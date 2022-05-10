using System;
using System.Net;
using RestSharp;
using System.Net.Http;
using RestSharp.Serializers.Utf8Json;

namespace FSPSHelper
{
    public partial class RestHelper
    {
        private TimeSpan _cacheTime;

        public RestClient RestClient;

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

            //Log.Debug($"BaseUrl: = {baseUrl} cacheInSec: {cacheInSec}");

            BaseUrl = baseUrl;
            _cacheTime = TimeSpan.FromSeconds(cacheInSec);
            RestClient = new RestClient(baseUrl);
            //RestClient.RemoteCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;
            //RestClient.UseUtf8Json();
        }

        public string BaseUrl { get; }
    }
}