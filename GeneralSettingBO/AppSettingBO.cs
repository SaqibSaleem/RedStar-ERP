using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GeneralSettingBO
{
    public class AppSettingBO
    {
        public int Id { get; set; }
        public string AppTitle { get; set; }
        public string AppLogo { get; set; }
        public string AppFVIcon { get; set; }
        public string CopyRights { get; set; }
        public int Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime ModifiedDate { get; set; }
        public int ModifiedBy { get; set; }
        public string sStatus { set; get; }
        public string FaceBook { set; get; }
        public string Instagram { set; get; }
        public string Twitter { set; get; }
        public string Address { set; get; }
        public string Phone { set; get; }
        public string EmailAddress { set; get; }
        public string Timing { set; get; }
        public string WhatsApp { set; get; }

    }
}