using System.Collections.Generic;
using Foreshow.Helper;
using FsWeb.Models.ViewModels;

namespace FsWeb.Models
{
    public class ApiRequestConfig
    {
        private string _criticalColor;
        private string _formula;
        private string _infoColor;
        private string _maColor;
        private string _naColor;
        private string _offLineColor;
        private string _onLineColor;
        private string _sort;
        private string _title;
        private string _unKnownColor;
        private string _warnColor;
        private string _numFomart;
        //private int _currentPage;

        //private int _pageSize;

        //private string _sortBy;

        public ApiRequestConfig()
        {
            PageSize = 10;
            Page = 1;
            NumFormat = "0.0";
            Formula = "val";
            ReplaceSplit = "||";
            ColorRanges = new List<ColorRange>();
            CriticalRange = new ColorRange();
            WarnRange = new ColorRange();
            CriticalRange = new ColorRange();
            InfoRange = new ColorRange();
        }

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

        public int Page { get; set; }
        public int PageSize { get; set; }
        public string NumFormat
        {
            get { return _numFomart; }
            set { _numFomart = value.UrlUnescape(); }
        }

        public string Formula
        {
            get { return _formula; }
            set { _formula = value.UrlUnescape(); }
        }

        public double? LowValue { get; set; }
        public double? MiddleValue { get; set; }
        public double? HighValue { get; set; }

        public double? SampleCount { get; set; }
        //                  <input type="text" name="Tags" value="Tag1,Tag2,Tag3"/>
        //<input type="text" name="Ints" value="1,2,3,4,4,5,6,3,2,21,1"/>
        //                  public string[] Tags;
        //public int[] Ints;
        //underscores (Name_1, Name_2 etc.)
        //brackets (Name[1], Name[2] etc.)


        public string[] Replace { get; set; }
        public string ReplaceSplit { get; set; }
        public string[] Fields { get; set; }
        public ColorRange InfoRange { get; set; }
        public ColorRange WarnRange { get; set; }
        public ColorRange CriticalRange { get; set; }
        public List<ColorRange> ColorRanges { get; set; }

        public string InfoColor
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