using System.Collections.Generic;
using Foreshow.Helper;
using FsDashboard.Model.ViewModel;

namespace FsWeb.Status.Engine
{
    public static class WebAppExtensions
    {

        public static string GetProperty(this StatusUrlFormat statusUrl)
        {
            if (!statusUrl.Url.Contains(statusUrl.PropertySplitWith))
            {
                return string.Empty;
            }
        
        //var splitProperty = url.Split(splitWith);
        //    if(!splitProperty.Any() || splitProperty.Count() != 2)
        //    {
        //        return String.Empty;
        //    }
        //    return splitProperty[1];
            return statusUrl.Url.Split(statusUrl.PropertySplitWith)[1].Trim();
        }
        public static string GetQuery(this StatusUrlFormat statusUrl)
        {
            if (!statusUrl.Url.Contains("?"))
            {
                return string.Empty;
            }
            return statusUrl.Url
                .Substring(statusUrl.Url.IndexOf("?") + 1)
                .Split(statusUrl.PropertySplitWith)[0].Trim();
        }

        public static string GetUrl(this StatusUrlFormat urlFormat)
        {
            if (urlFormat.Url.Contains("?"))
            {

                return urlFormat.Url.Substring(0, urlFormat.Url.IndexOf("?"));
            }
            if (urlFormat.Url.Contains(urlFormat.PropertySplitWith))
            {
                return urlFormat.Url.Substring(0, urlFormat.Url.IndexOf(urlFormat.PropertySplitWith));
            }
            return urlFormat.Url.Trim();
        }

        public static string GetUriId(this StatusUrlFormat urlFormat)
        {
            if (!urlFormat.IsComplete()) return string.Empty;
            return urlFormat.Url;
        }

        public static string[] GetFields(this StatusUrlFormat urlFormat)
        {
            //todo: add default?
            var fields = new List<string>();
            var query = urlFormat.GetQuery();
            if (query.Match("fields.*="))
            {
                foreach (var parm in query.Split("&"))
                {
                    if (parm.Match("fields.*="))
                    {
                        fields.AddRange(parm.Replace("fields", "")
                            .Trim()
                            .Replace("=", "")
                            .Trim()
                            .Split(","));
                    }
                }
            }
            return fields.ToArray();
        }

        public static string GetRequestId(this StatusUrlFormat urlFormat)
        {
            if (!urlFormat.IsComplete()) return string.Empty;
            if (urlFormat.GetQuery().IsEmpty())
                return urlFormat.GetUrl();

            return urlFormat.GetUrl() + "?" + urlFormat.GetQuery();
        }
    }
}