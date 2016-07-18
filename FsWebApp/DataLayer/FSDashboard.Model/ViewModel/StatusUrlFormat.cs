using System;
using System.Collections.Generic;
using System.Linq;
using Foreshow.Helper;

namespace FsDashboard.Model.ViewModel
{
    public class StatusUrlFormat
    {
        public StatusUrlFormat()
        {
        }

        public StatusUrlFormat(string baseUrl, string query = "", string getvalue = "")
        {
            if (!baseUrl.CheckAbsoluteUri())
            {
                throw new ArgumentOutOfRangeException(baseUrl + " Not in Uri Format");
            }
            var thisUrl = baseUrl;
            if (query.CheckAbsoluteUri())
            {
                thisUrl = query;
            }
            else
            {
                if (thisUrl.Contains("?") && query.StartsWith("?"))
                {
                    query = "&" + query.TrimStart('?');
                    thisUrl += query;
                }
                else
                {
                    thisUrl = "{0}/{1}".FormatString(thisUrl.TrimEnd('/'), query.TrimStart('/'));
                    ;
                }
            }

            if (!getvalue.IsEmpty())
            {
                if (thisUrl.Contains("@@"))
                {
                    thisUrl += "@@" + getvalue.Replace("@@", ",");
                }
                else
                {
                    thisUrl += "@@" + getvalue.Replace("@@", "");
                }
            }


            BaseUrl = GetUrl(thisUrl);
            Query = GetQuery(thisUrl);
            GetValue = GetProperty(thisUrl);
        }

        public string BaseUrl { get; set; }
        public string Query { get; set; }
        public string GetValue { get; set; }

        public virtual bool isComplete()
        {
            if (BaseUrl.IsEmpty()) return false;
            try
            {
                return BaseUrl.CheckAbsoluteUri();
            }
            catch (Exception)
            {
                return false;
            }
        }

        public virtual string GetRequestId()
        {
            if (!isComplete()) return string.Empty;
            return BaseUrl + "?" + Query;
        }

        public virtual string GetUriId()
        {
            if (!isComplete()) return string.Empty;
            return BaseUrl + "?" + Query + "@@" + GetValue;
        }

        public static string GetProperty(string url, string splitWith = "@@")
        {
            
            if (!url.Contains(splitWith) )
            {
                return string.Empty;
            }
            var splitProperty = url.Split(splitWith);
            if(!splitProperty.Any() || splitProperty.Count() != 2)
            {
                return String.Empty;
            }
            return splitProperty[1];
        }

        public static string GetQuery(string url, string splitWith = "@@")
        {
            if (!url.Contains("?"))
            {
                return string.Empty;
            }
            return url
                .Substring(url.IndexOf("?") + 1)
                .Split(splitWith)[0];
        }

        public string[] GetFields()
        {
            var fields = new List<string>();
            if (Query.Match("fields.*="))
            {
                foreach (var parm in Query.Split("&"))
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

        public static string GetUrl(string url)
        {
            if (!url.CheckAbsoluteUri())
            {
                throw new ArgumentOutOfRangeException(url + " Not in Uri Format");
            }
            if (!url.Contains("?"))
            {
                return url;
            }

            return url.Substring(0, url.IndexOf("?"));
        }
    }
}