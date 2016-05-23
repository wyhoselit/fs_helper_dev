using Foreshow.Helper;
using FsDashboard.Model.ViewModel;

namespace FsWeb.Status.Engine
{
    public static class WebAppExtensions
    {

        public static StatusUrlFormat GetUrlFormat(this string id, string baseUrl)
        {
            if (id.Match("://"))
            {
                //id have own base url;
                baseUrl = id.GetUrl();
            }
            else
            {
                baseUrl = "{0}/{1}".FormatString(baseUrl.TrimEnd('/'), id.GetUrl().TrimStart('/'));
            }
            
            return new StatusUrlFormat { BaseUrl = baseUrl, Query = id.GetQuery(), GetValue = id.GetProperty() };
        }
        public static string GetProperty(this string url)
        {
            if (!url.Contains("@@"))
            {
                return string.Empty;
            }
            return url.Split("@@")[1].Trim();
        }
        public static string GetQuery(this string url)
        {
            if (!url.Contains("?"))
            {
                return string.Empty;
            }
            return url
                .Substring(url.IndexOf("?") + 1)
                .Split("@@")[0].Trim();
        }

        public static string GetUrl(this string url)
        {
            if (url.Contains("?"))
            {

                return url.Substring(0, url.IndexOf("?"));
            }
            if (url.Contains("@@"))
            {
                return url.Substring(0, url.IndexOf("@@"));
            }
            return url.Trim();
        }
    }
}