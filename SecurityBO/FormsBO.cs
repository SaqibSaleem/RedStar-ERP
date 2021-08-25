using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SecurityBO
{
    public class FormsBO
    {
        public int Id { set; get; }
        public string FormName { set; get; }
        public string FormTitle { set; get; }
        public string Description { set; get; }
        public int Status { set; get; }
        public DateTime CreatedDate { set; get; }
        public string sStatus { set; get; }
    }
}