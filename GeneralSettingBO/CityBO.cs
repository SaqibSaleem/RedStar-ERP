using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GeneralSettingBO
{
    public class CityBO
    {
        public int Id { set; get; }
        public string Code { set; get; }
        public string Name { set; get; }
        public int Status { set; get; }
        public int CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public int StateId { set; get; }
        public string StateName { set; get; }
        public int CountryId { set; get; }
        public string CountryName { set; get; }
        public string sStatus { set; get; }
    }
}