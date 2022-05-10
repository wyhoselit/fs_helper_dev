using Microsoft.VisualStudio.TestTools.UnitTesting;
using FSPSHelper;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Net;
using System.Net.Security;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;
using RestSharp;
using RestSharp.Authenticators;
using JsonConverter = System.Text.Json.Serialization.JsonConverter;

namespace FSPSHelper.Tests
{
    [TestClass()]
    public class RestHelperTests
    {
        public RestHelperTests()
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
            //bypass ssl validation check globally for whole application.
            ServicePointManager.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;

        }

        [TestMethod()]
        public void RestHelperTest()
        {

            //https://stackoverflow.com/questions/9620278/how-do-i-make-calls-to-a-rest-api-using-c
            var client = new RestClient("https://localhost:8443/api/v1");

            //client.RemoteCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;
            var auth = client.Authenticator;

            var token = "00f66b8d698ae4:d8a97f4b28673712ed5b4449";
            var request = new RestRequest("/security/login");

            //request.AddHeader("Accept", "application/x-www-form-urlencoded");
            // Content type is not required when adding parameters this way
            // This will also automatically UrlEncode the values
            request.AddParameter("authToken", token);
            var response = client.ExecuteAsync(request, Method.Post).Result;

            Console.WriteLine(response.StatusCode);
            //Console.WriteLine(response.Content);
            dynamic tokenResponse =
                JsonConvert.DeserializeObject<JObject>(response.Content);
            string accessToken = tokenResponse.data["access-token"];
            Console.WriteLine($"token: {accessToken}");

            if (accessToken != null)
            {
                //var jwtToken = new JwtAuthenticator(accessToken);
                request = new RestRequest("/user/current");
                request.AddOrUpdateParameter("Access-Token", accessToken, ParameterType.HttpHeader);
                var user = client.ExecuteAsync(request).Result;
                Console.WriteLine(user.StatusCode);
                Console.WriteLine(response.Content);

            }
            //Console.WriteLine($"access-token: {tokenResponse["access-token"]}");

            //request.AddHeader("Accept", "application/x-www-form-urlencoded");

            //request.AddParameter("application/x-www-form-urlencoded", $"authToken={token}", ParameterType.RequestBody);
            //IRestResponse response = client.Execute(request);
            //if (response.StatusCode != HttpStatusCode.OK)
            //{
            //    Console.WriteLine("Access Token cannot obtain, process terminate");
            //  }

            //var tokenResponse = JsonConvert.DeserializeObject<TokenValidationResponse>(response.Content);

            //Assert.Fail();
        }

    }
}