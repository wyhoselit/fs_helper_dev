using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FromMvcToNancy.Models
{
    public class WebApplicationService
    {
        private readonly DateTime _created;

        private int _totalRequest;

        public WebApplicationService()
        {
            _created = DateTime.Now;
            _totalRequest = 0;
        }

        public DateTime GetcDateTime()
        {
            _totalRequest++;
            return _created;
        }

        public int TimeRequest()
        {
            return _totalRequest;
        }
    
}
}