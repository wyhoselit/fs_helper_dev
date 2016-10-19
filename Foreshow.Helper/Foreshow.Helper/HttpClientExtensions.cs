using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.Model;
using log4net;

namespace Foreshow.Helper
{
    public static class HttpClientExtensions
    {
        //https://gist.github.com/alexandrevicenzi/9216739
        public const string MimeJson = "application/json";
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static Task<HttpResponseMessage> PatchAsync(this HttpClient client, string requestUri,
            HttpContent content)
        {
            var request = new HttpRequestMessage
            {
                Method = new HttpMethod("PATCH"),
                RequestUri = new Uri(client.BaseAddress + requestUri),
                Content = content
            };

            return client.SendAsync(request);
        }

        public static async Task<string> PostAsync(this string url, string postData = "",
            string format = "application/json")
        {
            //http://stackoverflow.com/questions/10679214/how-do-you-set-the-content-type-header-for-an-httpclient-request
            using (var client = new HttpClient())
            {
                try
                {
                    client.BaseAddress = new Uri(url);
                    client.Timeout = TimeSpan.FromMinutes(1);
                    client.DefaultRequestHeaders.Accept
                        .Add(new MediaTypeWithQualityHeaderValue(format));

                    var request = new HttpRequestMessage(HttpMethod.Post, "relativeAddress");
                    request.Content = new StringContent(postData,
                        Encoding.UTF8,
                        format); //CONTENT-TYPE header


                    using (var r = await client.SendAsync(request))
                    {
                        if (r.IsSuccessStatusCode || r.StatusCode == HttpStatusCode.Accepted)
                        {
                            var result = await r.Content.ReadAsStringAsync();
                            return result;
                        }
                        return "";
                    }
                }
                catch (Exception exp)
                {
                    Logger.Error("PostAsync Error: ", exp);
                    return exp.Message + Environment.NewLine + exp.InnerException?.Message;
                }
            }
        }

        public static async Task<string> GetAsync(this string url, string query = "", string format = "application/json")
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(url);
                client.Timeout = TimeSpan.FromMinutes(1);
                query = Uri.EscapeUriString("?" + query.TrimStart('?'));
                client.DefaultRequestHeaders.Accept
                    .Add(new MediaTypeWithQualityHeaderValue(format));
                try
                {
                    using (var r = await client.GetAsync(query))
                    {
                        if (r.IsSuccessStatusCode || r.StatusCode == HttpStatusCode.Accepted)
                        {
                            var result = await r.Content.ReadAsStringAsync();
                            return result;
                        }
                        return "";
                    }
                }
                catch (Exception exp)
                {
                    Logger.Error("GetAsync Error: ", exp);
                    return exp.Message + Environment.NewLine + exp.InnerException?.Message;
                }
            }
        }

        public static async Task<OperationStatus> GetAsyncOperationStatus(this string url, string query = "",
            string format = "application/json")
        {
            var opStatus = new OperationStatus {Status = true};

            using (var client = new HttpClient())
            {
                try
                {
                    client.BaseAddress = new Uri(url);
                    client.Timeout = TimeSpan.FromMinutes(1);
                    query = Uri.EscapeUriString("?" + query.TrimStart('?'));
                    //http://stackoverflow.com/questions/10679214/how-do-you-set-the-content-type-header-for-an-httpclient-request
                    client.DefaultRequestHeaders.Accept
                        .Add(new MediaTypeWithQualityHeaderValue(format));
                    using (var r = await client.GetAsync(query))
                    {
                        opStatus.Data = await r.Content.ReadAsStringAsync();
                        opStatus.OperationID = r.StatusCode;

                        if (r.IsSuccessStatusCode || r.StatusCode == HttpStatusCode.Accepted)
                        {
                            return opStatus;
                        }
                        opStatus.Status = false;
                        opStatus.Message = r.StatusCode.ToString();
                        return opStatus;
                    }
                }
                catch (Exception exp)
                {
                    Logger.Error("GetAsyncOperationStatus Error: ", exp);
                    return OperationStatus.CreateFromException("Error", exp);
                }
            }
        }
    }
}