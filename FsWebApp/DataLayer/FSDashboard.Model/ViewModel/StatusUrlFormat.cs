using System;
using Foreshow.Helper;

namespace FsDashboard.Model.ViewModel
{
    [Serializable]
    public class StatusUrlFormat
    {
        public StatusUrlFormat()
        {
        }

        public StatusUrlFormat(string baseUrl, string query = "", string getvalue = "")
        {
            Url = baseUrl;

            if (query.Match("://"))
            {
                //id have own base url;
                Url = query;
            }
            else
            {
                if (Url.Contains("?") && query.StartsWith("?"))
                {
                    query = "&" + query.TrimStart('?');
                    Url += query;
                }
                else
                {
                    Url = $"{Url.TrimEnd('/')}/{query.TrimStart('/')}";
                }
            }

            if (!getvalue.IsEmpty())
            {
                if (Url.Contains(PropertySplitWith))
                {
                    Url += PropertySplitWith + getvalue.Replace(PropertySplitWith, ",");
                }
                else
                {
                    Url += PropertySplitWith + getvalue.Replace(PropertySplitWith, "");
                }
            }
        }

        public string Url { get; set; }
        public string PropertySplitWith { get; set; } = "@@";

        public virtual bool IsComplete()
        {
            if (Url.IsEmpty()) return false;
            try
            {
                return Url.CheckAbsoluteUri();
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}