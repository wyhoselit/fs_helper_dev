using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsWeb.WebApp.Modules.Helper
{
    using Foreshow.Helper;

    using FsWeb.Models;

    using Nancy;
    using Nancy.Helpers;

    public static class NancyExtensions
    {
        public static Dictionary<string, string> ToDictionary(this DynamicDictionary dictionary)
        {
            return dictionary.GetDynamicMemberNames().ToDictionary(
                    memberName => memberName,
                    memberName => (string)dictionary[memberName]);
        }

       
        public static Dictionary<string, string> ReplaceDictionary(this string[] replace, string splitBy)
        {
            if (replace.IsNull() || !replace.Any()) return null;
            var replaceDic = new Dictionary<string, string>();
            foreach (var thisReplace in replace)
            {
              replaceDic.AddRange(thisReplace.ToDictionary(splitBy));
            }
            return replaceDic;
        } 

        public static string GetPaginationHeader(this Dictionary<string, string> query, 
            Url requestUrl,
            ApiRequestConfig requestConfig
            , int totalCount)
        {
            var totalPages = (int)Math.Ceiling((double)totalCount / requestConfig.PageSize);

            var currentLink =
                HttpUtility.UrlEncode(
                    string.Format(
                        requestUrl.BasePath + requestUrl.Path + "?{0}",
                        string.Join("&", query.Select(kvp => string.Format("{0}={1}", kvp.Key, kvp.Value)))));


            query["Page"] = (requestConfig.Page - 1).ToString();
            
            var prevLink = requestConfig.Page > 1
                               ? HttpUtility.UrlEncode(
                                   string.Format(
                                       requestUrl.BasePath+requestUrl.Path + "?{0}",
                                       string.Join(
                                           "&",
                                           query.Select(kvp => string.Format("{0}={1}", kvp.Key, kvp.Value)))))
                               : "";
            query["Page"] = (requestConfig.Page + 1).ToString();

            var nextLink = requestConfig.Page < totalPages
                               ? HttpUtility.UrlEncode(
                                   string.Format(
                                       requestUrl.BasePath + requestUrl.Path + "?{0}",
                                       string.Join(
                                           "&",
                                           query.Select(kvp => string.Format("{0}={1}", kvp.Key, kvp.Value)))))
                               : "";
            var paginationHeader =
                new
                {
                    currentPage = requestConfig.Page,
                    pageSize = requestConfig.PageSize,
                    totalCount,
                    totalPages,
                    previousPageLink = prevLink,
                    currentPageLInk = currentLink,
                    nextPageLink = nextLink
                };

            return paginationHeader.ToJson();
        }
    }
}
