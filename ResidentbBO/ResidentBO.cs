using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ResidentbBO
{
    public class ResidentBO
    {
        public int Id { set; get; }
        public string ResidentNo { set; get; }
        public string Description { set; get; }
        public int Status { set; get; }
        public int CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public string sStatus { set; get; }
        public int ResidentPropertyTypeId { set; get; }
        public string ResidentPropertyTypeName { set; get; }
        public string FirstName { set; get; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string CNIC { get; set; }
        public string Documents { get; set; }
        public string DocumentsTwo { get; set; }
        public DateTime ExpiryDate { get; set; }
        public string BlockNo { set; get; }
        public string CellNo { set; get; }
        public string EmailAddress { set; get; }
        public string ResidentPropertyBlock { set; get; }

    }
}