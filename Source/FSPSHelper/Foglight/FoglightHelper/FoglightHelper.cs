using System.Collections.Generic;
using System.IO;
using FSPSHelper;
using FSPSHelper.Helper;
using FSPSHelper.Model;

namespace FoglightHelper
{
    public class FoglightHelper
    {
        //20.10.10
        public string _cacheFolder;
        public int _cacheHour;
        private string Token;

        public FoglightHelper(string baseUrl)
            : this(baseUrl, null)
        {
        }

        public FoglightHelper(
            string baseUrl
            , string accessKey
        )
        {
            OperationStatus.AddTrace($"baseUrl:{baseUrl}, accessKey: {accessKey}");
            RestHelper = new RestHelper(baseUrl);
            SetAuth(accessKey);
        }

        public bool saveToCache => _cacheFolder.IsNotEmpty();

        public RestHelper RestHelper { get; }

        public OperationStatus OperationStatus { get; } = new OperationStatus();

        public string GetToken(string accessKey, bool renew = false)
        {
            var thisparams = new Dictionary<string, object>();
            thisparams.Add("authToken", accessKey);
            var response = RestHelper.Post("/security/login", null, thisparams);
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

        public void SetCacheFolder(string folder, int cacheHour = 8)
        {
            //20.10.10
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            _cacheFolder = folder;
            if (cacheHour > 0) _cacheHour = cacheHour;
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
            RestHelper.SetKeyValToken("Access-Token", token);
        }
    }
}