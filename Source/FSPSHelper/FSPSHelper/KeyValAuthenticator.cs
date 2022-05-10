using System.Threading.Tasks;
using FSPSHelper.Helper;
using RestSharp;
using RestSharp.Authenticators;

namespace FSPSHelper
{
    public class KeyValAuthenticator : IAuthenticator
    {
        private readonly string _key;
        private readonly string _value;

        public KeyValAuthenticator(string key, string value)
        {
            if (key.IsNotEmpty() && value.IsNotEmpty())
            {
                _key = key;
                _value = value;
            }
        }

        public ValueTask Authenticate(RestClient client, RestRequest request)
        {
            if (_key.IsNotEmpty() && _value.IsNotEmpty())
                request.AddOrUpdateParameter(_key, _value, ParameterType.HttpHeader);
            return new ValueTask();
        }

        //public ValueTask Authenticate(RestClient client, RestRequest request)
        //{
        //    if (_key.IsNotEmpty() && _value.IsNotEmpty())
        //        request.AddOrUpdateParameter(_key, _value, ParameterType.HttpHeader);
        //    return new ValueTask();
        //}
    }
}