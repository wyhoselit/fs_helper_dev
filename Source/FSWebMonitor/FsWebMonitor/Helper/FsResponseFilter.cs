using System;
using System.IO;
using System.Text;
using CefSharp;

namespace FsWebMonitor.Helper
{
    public class FsResponseFilter : IResponseFilter
    {
        private bool _disposed;
        private bool _filter;
        private MemoryStream memoryStream;

        public FsResponseFilter(bool _filter)
        {
            this._filter = _filter;
        }

        public byte[] Data => memoryStream.ToArray();
        public string DataStr => Encoding.UTF8.GetString(memoryStream.ToArray());

        public void Dispose()
        {
        }

        public bool InitFilter()
        {
            memoryStream = new MemoryStream();
            return true;
        }

        public FilterStatus Filter(Stream dataIn, out long dataInRead, Stream dataOut, out long dataOutWritten)
        {
            //https://stackoverflow.com/questions/45816851/using-cefsharp-to-capture-resource-response-data-body/45818741
            if (dataIn == null)
            {
                dataInRead = 0;
                dataOutWritten = 0;
                return FilterStatus.Done;
            }

            dataInRead = dataIn.Length;
            dataOutWritten = Math.Min(dataInRead, dataOut.Length);

            //Important we copy dataIn to dataOut
            dataIn.CopyTo(dataOut);

            //Copy data to stream;
            dataIn.Position = 0;
            dataIn.CopyTo(memoryStream);

            return FilterStatus.Done;
        }

        public void Dispose(bool r)
        {
            if (_disposed)
                return;
            if (r)
            {
                memoryStream?.Dispose();
                memoryStream = null;
            }

            _disposed = true;
        }
    }
}