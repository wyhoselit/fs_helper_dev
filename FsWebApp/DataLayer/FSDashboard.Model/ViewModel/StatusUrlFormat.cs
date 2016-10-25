using System;
using System.Collections.Generic;
using System.Linq;
using Foreshow.Helper;

namespace FsDashboard.Model.ViewModel
{
    public class StatusUrlFormat
    {
        private string _thisUrl;
        public StatusUrlFormat()
        {
        }

        public StatusUrlFormat(string baseUrl, string query = "", string getvalue = "")
        {

            _thisUrl = baseUrl;

            if (query.Match("://"))
            {
                //id have own base url;
                _thisUrl = query;
            }
            else
            {
                if (_thisUrl.Contains("?") && query.StartsWith("?"))
                {
                    query = "&" + query.TrimStart('?');
                    _thisUrl += query;
                }
                else
                {
                    _thisUrl = $"{_thisUrl.TrimEnd('/')}/{query.TrimStart('/')}";
                 }
                
            }

            if (!getvalue.IsEmpty())
            {
                if (_thisUrl.Contains(PropertySplitWith))
                {
                    _thisUrl += PropertySplitWith + getvalue.Replace(PropertySplitWith, ",");
                }
                else
                {
                    _thisUrl += PropertySplitWith + getvalue.Replace(PropertySplitWith, "");
                }
            }
           
        }
        
        public string Url
        {
            get
            {
                return _thisUrl;
            }
            set
            {
                _thisUrl = value;
            }
        }

        public string PropertySplitWith { get; set; } = "@@";

        public virtual bool IsComplete()
        {
            if (_thisUrl.IsEmpty()) return false;
            try
            {
                return _thisUrl.CheckAbsoluteUri();
            }
            catch (Exception)
            {
                return false;
            }
        }

        

    }
}