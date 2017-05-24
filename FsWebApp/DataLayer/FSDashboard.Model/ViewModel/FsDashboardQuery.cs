namespace FsDashboard.Model.ViewModel
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Foreshow.Helper;

    #endregion

    [Serializable]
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
            this.Query = query;
        }

        public string Query
        {
            get
            {
                return this._query;
            }
            set
            {
                this._queryDictionary = value.ParseQueryString();
                this._query = value;

                this.Replace = this.GetQueryValue("replace|r");
            }
        }

        private string _replace;

        private string _replaceMainSplitBy = "|";

        private string _replaceSubSplitBy = "=";

        public string ReplaceMainSplitBy
        {
            get
            {
                return this._replaceMainSplitBy;
            }
            set
            {
                this._replaceMainSplitBy = value;
            }
        }

        public string ReplaceSubSplitBy
        {
            get
            {
                return this._replaceSubSplitBy;
            }
            set
            {
                this._replaceSubSplitBy = value;
            }
        }

        public virtual IDictionary<string, string> QueryDictionary
        {
            get
            {
                return this._queryDictionary;
            }
        }

        public string Replace
        {
            get
            {
                return this._replace;
            }
            set
            {
                this._replace = value;
                if (!this._replace.IsEmpty())
                {
                    this._replaceDictionary = this._replace.ReplaceDictionary(this._replaceMainSplitBy, this._replaceSubSplitBy);
                }
            }
        }

        public virtual Dictionary<string, string> ReplaceDictionary
        {
            get
            {
                return this._replaceDictionary;
            }
        }

        public string SortBy { get; set; }

        public string GetQueryValue(string key, string splitBy = "|")
        {
            return
                this._queryDictionary.Where(
                    k => key.Split(splitBy).Any(f => k.Key.Equals(f, StringComparison.OrdinalIgnoreCase)))
                    .Select(v => v.Value)
                    .ToList()
                    .Join(" ");
        }
    }
}