using System.Collections.Generic;
using FSPSHelper;
using FSPSHelper.Helper;
using FSPSHelper.Model;

namespace FoglightHelper
{
    public class FoglightHelper
    {
        private readonly RestHelper _restHelper;
        private string Token;

        public FoglightHelper(string baseUrl)
            :this(baseUrl, null)
        {
        }

        public FoglightHelper(
            string baseUrl
            , string accessKey
        )
        {
            OperationStatus.AddTrace($"baseUrl:{baseUrl}, accessKey: {accessKey}");
            _restHelper = new RestHelper(baseUrl);
            SetAuth(accessKey);
        }

        public RestHelper RestHelper => _restHelper;

        public OperationStatus OperationStatus { get; } = new OperationStatus();

        public string GetToken(string accessKey, bool renew = false)
        {
            var thisparams = new Dictionary<string, object>();
            thisparams.Add("authToken", accessKey);
            var response = _restHelper.Post("/security/login", null, thisparams);
            if (response.Status)
            {
                Token = response.DynamicData.data["access-token"].ToString();
                OperationStatus.AddTrace($"Token: {Token}");
            }
            else
            {
                OperationStatus.Status = false;
                OperationStatus.AddTrace("Access-token Error");
                OperationStatus.AddTrace(response.TraceLog);
                OperationStatus.AddTrace(response.Data);
            }

            return Token;
        }

        public void SetAuth(string accessKey)
        {
            if (accessKey.IsEmpty())
            {
                OperationStatus.Status = false;
                OperationStatus.AddTrace($"AccessKey not set: {accessKey}");
                return;
            }

            var token = GetToken(accessKey);
            _restHelper.SetKeyValToken("Access-Token", token);
        }
    }
}