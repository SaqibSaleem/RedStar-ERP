using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GeneralSettingBO
{
    public class HeaderFooterBO
    {
        public int Id { get; set; }
        public string LinkImage1 { get; set; }
        public string LinkImage2 { get; set; }
        public string LinkImage3 { get; set; }
        public string OfficeTiming { get; set; }
        public string Location { get; set; }
        public string Email { get; set; }
        public string PhonNo { get; set; }
        public int Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime ModifiedDate { get; set; }
        public int ModifiedBy { get; set; }
        public string sStatus { get; set; }
    }
}