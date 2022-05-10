using System;
using System.IO;
using FSPSHelper.Model;
using Status.DataModel.ObjectModel;

namespace FSStatusHelper
{
    public partial class StatusHelper : IDisposable
    {
        public readonly StatusObjectModel StatusObjectModel;
        private string _cacheFolder;
        private int _cacheHour;
        public OperationStatus OperationStatus = new OperationStatus(true);

        public StatusHelper(string endpointUri)
            : this(endpointUri, "Administrator", "")
        {
        }

        public StatusHelper(string endpointUri
            , string username
            , string password)
            : this(endpointUri, username, password, 120000, 60000)
        {
        }

        public StatusHelper(string endpointUri
            , string username
            , string password
            , int keepAliveInterval
            , int defaultSessionTimeout)
        {
            OperationStatus.AddTrace($"endpointUri:{endpointUri}, username: {username}");
            StatusServerClient = new StatusServerClient(username,
                    password,
                    endpointUri,
                    keepAliveInterval: keepAliveInterval,
                    defaultSessionTimeout: defaultSessionTimeout)
                {AcceptUntrustedCertificate = true};
            if (IsConnect)
            {
                var sResult = StatusServerClient.GetObjectModel(out StatusObjectModel);
                if (sResult.IsNotGood())
                    OperationStatus = OperationStatus.CreateFromException("Cannot getObjectModel", sResult.Exception);
            }
            else
            {
                OperationStatus.AddTrace("Status Server not Connect.");
            }
        }

        public StatusServerClient StatusServerClient { get; }

        public bool IsConnect
        {
            get
            {
                var sResult = StatusServerClient.Connect();
                if (sResult.IsNotGood())
                {
                    OperationStatus =
                        OperationStatus.CreateFromException("Cannot Connect to Status Server", sResult.Exception);

                    return sResult.IsGood();
                }

                return true;
            }
        }

        public void Dispose()
        {
            StatusServerClient?.EndSession();
            StatusServerClient?.Dispose();
            GC.SuppressFinalize(this);
        }

        public void Disconnect()
        {
            StatusServerClient.EndSession();
        }

        public void SetCacheFolder(string folder, int cacheHour = 8)
        {
            //20.10.10
            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

            _cacheFolder = folder;
            if (cacheHour > 0) _cacheHour = cacheHour;
        }
    }
}