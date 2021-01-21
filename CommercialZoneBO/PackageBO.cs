using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CommercialZoneBO
{
    public class PackageBO
    {
        public int Id { set; get; }
        public string PackageName { set; get; }
        public string Description { set; get; }
        public double Amount { set; get; }
        public int PackageDuration { set; get; }
        public string BannerPosition { set; get; }

    }
}