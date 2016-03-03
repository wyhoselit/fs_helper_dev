using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsWeb.Models
{
    using FsWeb.Models.ViewModels;

    public class ApiRequestConfig
    {
        //private int _currentPage;

        //private int _pageSize;

        //private string _sortBy;

        public ApiRequestConfig()
        {
            PageSize= 10;
            Page = 1;
            NumFormat = "##.#";
            Formula = "val";
            ReplaceSplit = "||";
            ColorRanges = new List<ColorRange>();
            CriticalRange = new ColorRange();
            WarnRange = new ColorRange();
            CriticalRange = new ColorRange();
            InfoRange = new ColorRange();
        }

        public string Title { get; set; }
        public string Sort { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public string NumFormat { get; set; }
        public string Formula { get; set; }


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


        public string InfoColor { get; set; }
        public string WarnColor { get; set; }
        public string CriticalColor { get; set; }
        public string OnLineColor { get; set; }
        public string OffLineColor { get; set; }
        public string UnkownColor { get; set; }
        public string MaColor { get; set; }
        public string NaColor { get; set; }
    }
}
