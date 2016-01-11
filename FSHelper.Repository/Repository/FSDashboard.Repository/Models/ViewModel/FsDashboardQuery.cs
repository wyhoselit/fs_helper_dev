namespace FsDashboard.Model
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Foreshow.Helper;

    #endregion

    public class FsDashboardQuery : DashboardData
    {
        private Dictionary<string, string> _replaceDictionary;

        private IDictionary<string, string> _queryDictionary;

        private string _query;

        public FsDashboardQuery()
        {
        }

        public FsDashboardQuery(string query)
        {
            Query = query;
        }

        public string Query
        {
            get
            {
                return _query;
            }
            set
            {
                _queryDictionary = value.ParseQueryString();
                _query = value;

                Replace = GetQueryValue("replace|r");
            }
        }

        private string _replace;

        private string _replaceMainSplitBy = "|";

        private string _replaceSubSplitBy = "=";

        public string ReplaceMainSplitBy
        {
            get
            {
                return _replaceMainSplitBy;
            }
            set
            {
                _replaceMainSplitBy = value;
            }
        }

        public string ReplaceSubSplitBy
        {
            get
            {
                return _replaceSubSplitBy;
            }
            set
            {
                _replaceSubSplitBy = value;
            }
        }

        public virtual IDictionary<string, string> QueryDictionary
        {
            get
            {
                return _queryDictionary;
            }
        }

        public string Replace
        {
            get
            {
                return _replace;
            }
            set
            {
                _replace = value;
                if (!_replace.IsEmpty())
                {
                    _replaceDictionary = _replace.ReplaceDictionary(_replaceMainSplitBy, _replaceSubSplitBy);
                }
            }
        }

        public virtual Dictionary<string, string> ReplaceDictionary
        {
            get
            {
                return _replaceDictionary;
            }
        }

        public string SortBy { get; set; }

        public string GetQueryValue(string key, string splitBy = "|")
        {
            return
                _queryDictionary.Where(
                    k => key.Split(splitBy).Any(f => k.Key.Equals(f, StringComparison.OrdinalIgnoreCase)))
                    .Select(v => v.Value)
                    .ToList()
                    .Join(" ");
        }
    }
}