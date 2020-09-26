using System;
using FSPSHelper.Helper;
using FSPSHelper.Model;
using RestSharp.Authenticators;

namespace FSPSHelper
{
    public partial class RestHelper
    {
        public string JwtToken { get; set; }

        public void SetJwtToken(string token)
        {
            var jwtAuth = new JwtAuthenticator(token);
            RestClient.Authenticator = jwtAuth;
        }

        public void SetKeyValToken(string key, string token)
        {
            var keyValAuth = new KeyValAuthenticator(key, token);
            RestClient.Authenticator = keyValAuth;
        }

        //todo: get token and set Auth
        public OperationStatus SetAuthentication(
            object getAuthSetting
            )
        {
            var opStatus = new OperationStatus();
            try
            {
                if (getAuthSetting.IsNull())
                {
                    opStatus.Exception(new NullReferenceException());
                    opStatus.Message = "setting null";
                    opStatus.Data = getAuthSetting;
                    return opStatus;
                }
                var setting = (dynamic)getAuthSetting;
                
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }

            return opStatus;
        }
    }
}