using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CommercialZoneBO
{
    public class VendorPackageBO
    {
        public int Id { set; get; }
        public int PackageId { set; get; }
        public string PackageName { set; get; }
        public int VendorId { set; get; }
        public string VendorName { set; get; }
        public int PackageDuration { set; get; }
        public double PackageAmount { set; get; }
        public DateTime StartDate { set; get; }
        public DateTime EndDate { set; get; }
        public string BannerTop { set; get; }
        public string BannerLeft { set; get; }
        public string BannerRight { set; get; }
        public string BannerMiddle { set; get; }
        public string BannerBottom { set; get; }
        public int Status { set; get; }
        public int CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public string sStatus { set; get; }
    }
}