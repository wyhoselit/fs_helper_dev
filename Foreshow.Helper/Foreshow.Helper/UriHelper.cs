using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Foreshow.Helper
{
    public static class UriHelper
    {
        ///http://stackoverflow.com/questions/659887/get-url-parameters-from-a-string-in-net
        /// 

        ///
        /// http://stackoverflow.com/questions/7578857/how-to-check-whether-a-string-is-a-valid-http-url
        /// 
        public static bool CheckAbsoluteUri(this string uriName)
        {

            Uri uriResult;
            var result = Uri.TryCreate(uriName, UriKind.Absolute, out uriResult)
                && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
            return result;
        }

        public static Dictionary<string, string> DecodeQueryParameters(this Uri uri)
        {
            if (uri == null)
                throw new ArgumentNullException("uri");

            if (uri.Query.Length == 0)
                return new Dictionary<string, string>();

            return uri.Query.TrimStart('?')
                            .Split(new[] { '&', ';' }, StringSplitOptions.RemoveEmptyEntries)
                            .Select(kvp => kvp.Split(new[] { '=' }, StringSplitOptions.RemoveEmptyEntries))
                            .ToDictionary(kvp => kvp[0],
                                          kvp => kvp.Length > 2 ? string.Join("=", kvp, 1, kvp.Length - 1) : (kvp.Length > 1 ? kvp[1] : ""));

        }

        public static IDictionary<string, string> ParseQueryString(this string path)
        {
            var returnVal = new Dictionary<string,string>();
            try
            {
                if (path.IsEmpty()) return returnVal;
                if (path.IndexOf("?", StringComparison.Ordinal) <= 0)
                    return returnVal;

                path = path.Replace(path.Split("?")[0],"");
                //todo: System.ArgumentException: An item with the same key has already been added.
            //http://stackoverflow.com/questions/3319016/convert-list-to-dictionary-using-linq-and-not-worrying-about-duplicates
            //http://stackoverflow.com/questions/5573722/how-do-you-get-the-duplicate-key-that-todictionary-has-failed-on
                return path
                            .TrimStart('?')
                            .Split(new[] { '&', ';' }, StringSplitOptions.RemoveEmptyEntries)
                            .Select(kvp => kvp.Split(new[] { '=' }, StringSplitOptions.RemoveEmptyEntries))
                            .ToDictionary(kvp => kvp[0],
                                          kvp => kvp.Length > 2 ? string.Join("=", kvp, 1, kvp.Length - 1) : (kvp.Length > 1 ? kvp[1] : ""));
               
            }
            catch (Exception)
            {

                return path
                            .Split(new[] { '&', ';' }, StringSplitOptions.RemoveEmptyEntries)
                            .Select(kvp => kvp.Split(new[] { '=' }, StringSplitOptions.RemoveEmptyEntries))
                            .ToDictionary(kvp => kvp[0],
                                          kvp => kvp.Length > 2 ? string.Join("=", kvp, 1, kvp.Length - 1) : (kvp.Length > 1 ? kvp[1] : ""));
            }
             
        }

        public static IDictionary<string, string> ToDictionary(this NameValueCollection nvc)
        {
            ////http://stackoverflow.com/questions/16549758/copy-key-values-from-namevaluecollection-to-generic-dictionary
            return nvc.AllKeys
                      //.Where(n =>  n.IsEmpty() || nvc[n].IsEmpty()   )
                      .ToDictionary(k => k.IsNull()? nvc[k]: k , k => k.IsNull()? "" : nvc[k])
                      .Where(k => !( k.Key.IsEmpty() && k.Value.IsEmpty() ))
                      .ToDictionary(k => k.Key, k=> k.Value)
                      ;
        }

        public static IDictionary<TKey, TValue> ToDictionary<TKey, TValue>(this NameValueCollection col)
        {


            ////http://stackoverflow.com/questions/16549758/copy-key-values-from-namevaluecollection-to-generic-dictionary
            var dict = new Dictionary<TKey, TValue>();
            var keyConverter = TypeDescriptor.GetConverter(typeof(TKey));
            var valueConverter = TypeDescriptor.GetConverter(typeof(TValue));

            foreach (var k in col.AllKeys)
            {
                var key = k;

                var val = col[key];

                if (key.IsNull())
                {
                    key = val;
                    val = "";
                }
                if (!(key.IsEmpty() && val.IsEmpty()))
                {
                    dict.Add((TKey)keyConverter.ConvertFromString(key) , (TValue) valueConverter.ConvertFromString(val));
                }
                    
            }
            return dict;
            //var dict = new Dictionary<TKey, TValue>();
            //var keyConverter = TypeDescriptor.GetConverter(typeof(TKey));
            //var valueConverter = TypeDescriptor.GetConverter(typeof(TValue));

            //foreach (string name in col)
            //{
            //    TKey key = (TKey)keyConverter.ConvertFromString(name);
            //    TValue value = (TValue)valueConverter.ConvertFromString(col[name]);
            //    if (key.ToString().IsEmpty())
            //    {
            //        key = (TKey)keyConverter.ConvertFromString(col[name]);
            //        value = (TValue) valueConverter.ConvertFromString("");
            //    }
            //    if()
            //    dict.Add(key, value);
            //}

            //return dict;



  
        }
    }
}
