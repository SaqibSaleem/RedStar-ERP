using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SecurityBO
{
    public class ModuleBO
    {
        public int Id { set; get; }
        public string ModuleName { set; get; }
        public string Description { set; get; }
        public int Status { set; get; }
        public DateTime CreatedDate { set; get; }
        public string sStatus { set; get; }
    }
}