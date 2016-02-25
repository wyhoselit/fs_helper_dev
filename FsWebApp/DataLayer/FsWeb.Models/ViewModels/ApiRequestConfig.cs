using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsWeb.Models
{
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
        }
        public string Sort { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public string Replace { get; set; }
        public string NumFormat { get; set; }
        public string Formula { get; set; }
    }
}
