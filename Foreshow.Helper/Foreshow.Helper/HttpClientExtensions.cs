using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Foreshow.Helper
{
    using System.Net;
    using System.Net.Http;

    using Foreshow.Helper.Model;

    public static class HttpClientExtensions
    {
        
        //https://gist.github.com/alexandrevicenzi/9216739
        public const string MimeJson = "application/json";
        public static Task<HttpResponseMessage> PatchAsync(this HttpClient client, string requestUri, HttpContent content)
        {
            HttpRequestMessage request = new HttpRequestMessage
            {
                Method = new HttpMethod("PATCH"),
                RequestUri = new Uri(client.BaseAddress + requestUri),
                Content = content,
            };

            return client.SendAsync(request);
        }

        public static async Task<string> GetAsync(this string url, string query = "")
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(url);
                query = Uri.EscapeUriString("?" + query.TrimStart('?'));

                using (var r = await client.GetAsync(query))
                {
                    if (r.IsSuccessStatusCode || r.StatusCode == HttpStatusCode.NoContent)
                    {
                        string result = await r.Content.ReadAsStringAsync();
                        return result;
                    }
                    else
                    {
                        return "";
                    }
                    
                }
            }
        }
        public static async Task<OperationStatus> GetAsyncOperationStatus(this string url, string query = "")
        {
            var opStatus = new OperationStatus { Status = true };

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(url);
                query = Uri.EscapeUriString("?" + query.TrimStart('?'));

                using (var r = await client.GetAsync(query))
                {
                    opStatus.Data = await r.Content.ReadAsStringAsync();
                    opStatus.OperationID = r.StatusCode;

                    if (r.IsSuccessStatusCode || r.StatusCode == HttpStatusCode.NoContent)
                    {
                        return opStatus;
                    }
                    else
                    {
                        opStatus.Status = false;
                        opStatus.Message = r.StatusCode.ToString();
                        return opStatus;
                    }
                }
            }
        }

        //public static Task<HttpResponseMessage> PostJsonAsync(this HttpClient client, string requestUri, Type type, object value)
        //{
        //    return client.PostAsync(requestUri, new ObjectContent(type, value, new JsonMediaTypeFormatter(), MimeJson));
        //}

        //public static Task<HttpResponseMessage> PutJsonAsync(this HttpClient client, string requestUri, Type type, object value)
        //{
        //    return client.PutAsync(requestUri, new ObjectContent(type, value, new JsonMediaTypeFormatter(), MimeJson));
        //}

        //public static Task<HttpResponseMessage> PatchJsonAsync(this HttpClient client, string requestUri, Type type, object value)
        //{
        //    return client.PatchAsync(requestUri, new ObjectContent(type, value, new JsonMediaTypeFormatter(), MimeJson));
        //}
    }
}
