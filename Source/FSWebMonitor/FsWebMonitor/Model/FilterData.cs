using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using CefSharp.DevTools.DOMSnapshot;
using FsWebMonitor.Helper;

namespace FsWebMonitor.Model
{
    public class FilterData : IDisposable
    {
        //https://blog.csdn.net/jwb7832007/article/details/107823549
        public string Name { get;set;}
        public string Url { get;set;}
        public FsHttpMethod Method { get;set;} = FsHttpMethod.GET;

        public bool HasData => Filter?.Data?.Length > 0;

        public UInt64 Identifier { get;set;}
        public FsResponseFilter Filter { get;set;}
        private  bool _disposed = false;
        public FilterData(string name, string url)
        {
            Name = name;
            Url = url;
        }

        public FilterData(string name, string url, FsHttpMethod method)
        {
            Name = name;
            Url = url;
            Method = method;
        }

        public void AddFilter(UInt64 _identifier, FsResponseFilter _filter)
        {
            Filter?.Dispose(true);
            Identifier = _identifier;
            Filter = _filter;
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }
            Filter?.Dispose(true);
            _disposed = true;
        }

        public override string ToString()
        {
            return $"Name = {Name}, DataStr = {Filter?.DataStr}";
        }
    }
}
