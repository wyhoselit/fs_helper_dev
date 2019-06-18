using System;
using System.Collections.Generic;
using Foreshow.Helper;

namespace FsDashboard.Model.ViewModel
{
    [Serializable]
    public class ApiRequestConfig
    {
        private string _criticalColor;
        private string _formula = "val";
        private string _infoColor;
        private string _maColor;
        private string _naColor;
        private string _numFomart = "0.00";
        private string _offLineColor;
        private string _onLineColor;
        private string _sort;
        private string _title;
        private string _unKnownColor;
        private string _warnColor;
        //private int _currentPage;

        //private int _pageSize;

        //private string _sortBy;

        public string Title
        {
            get { return _title; }
            set { _title = value.UrlUnescape(); }
        }

        public string Sort
        {
            get { return _sort; }
            set { _sort = value.UrlUnescape(); }
        }

        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public string NumFormat
        {
            get { return _numFomart; }
            set { _numFomart = value; }
        }

        public string Formula
        {
            get { return _formula; }
            set { _formula = value; }
        }
        public string FormulaSample { get; } = "formula=v/100,100-v,v*100/8";
        public double? LowValue { get; set; }
        public double? MiddleValue { get; set; }
        public double? HighValue { get; set; }
        public double? MaxValue { get; set; }
        public double? MinValue { get; set; }
        public double? SampleCount { get; set; }
        //                  <input type="text" name="Tags" value="Tag1,Tag2,Tag3"/>
        //<input type="text" name="Ints" value="1,2,3,4,4,5,6,3,2,21,1"/>
        //                  public string[] Tags;
        //public int[] Ints;
        //underscores (Name_1, Name_2 etc.)
        //brackets (Name[1], Name[2] etc.)


        public string[] Replace { get; set; }
        public string ReplaceSample { get; } = "replace=.hidden.this.string/find.this!!replace.with.me,more!!replace,regexlike(.*)!!$1";
        public string ReplaceSplit { get; set; } = "!!";
        public string ConvertCase { get; set; } //upper/u,lower/l,title/t
        public string ConvertCaseSample { get; } = "ConvertCase=upper/u,lower/l,title/t";
        public string[] Fields { get; set; }
        public ColorRange InfoRange { get; set; } = new ColorRange();
        public ColorRange WarnRange { get; set; } = new ColorRange();
        public ColorRange CriticalRange { get; set; } = new ColorRange();
        public List<ColorRange> ColorRanges { get; set; } = new List<ColorRange>();

        public string InfoColor
        {
            get { return _infoColor; }
            set { _infoColor = value.UrlUnescape(); }
        }

        public string InformationColor
        {
            get { return _infoColor; }
            set { _infoColor = value.UrlUnescape(); }
        }

        public string WarnColor
        {
            get { return _warnColor; }
            set { _warnColor = value.UrlUnescape(); }
        }

        public string CriticalColor
        {
            get { return _criticalColor; }
            set { _criticalColor = value.UrlUnescape(); }
        }

        public string OnLineColor
        {
            get { return _onLineColor; }
            set { _onLineColor = value.UrlUnescape(); }
        }

        public string OffLineColor
        {
            get { return _offLineColor; }
            set { _offLineColor = value.UrlUnescape(); }
        }

        public string UnkownColor
        {
            get { return _unKnownColor; }
            set { _unKnownColor = value.UrlUnescape(); }
        }

        public string MaColor
        {
            get { return _maColor; }
            set { _maColor = value.UrlUnescape(); }
        }

        public string NaColor
        {
            get { return _naColor; }
            set { _naColor = value.UrlUnescape(); }
        }
    }
}