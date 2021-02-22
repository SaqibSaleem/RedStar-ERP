using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ResidentbBO
{
    public class ResidentVechileEntryBO
    {
        public Int64 Id { set; get; }
        public string VehicleNo { set; get; }
        public string ResidentNo { set; get; }
        public int ResidentId { set; get; }
        public DateTime EntryDateTime { set; get; }
        public string BarCodeNo { set; get; }
        public byte[] VechileImage { set; get; }
        public int Status { set; get; }
         public DateTime CreatedDate { set; get; }
        public int CreatedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public int ModifedBy { set; get; }
        public string EntryInOut { set; get; }
        public byte[] CNICImage { set; get; }
        public int VehicleTypeId { set; get; }
        public string VehicleTypeName { set; get; }
        public DateTime EntryTime { set; get; }
        public DateTime ExitTime { set; get; }
        public string VehicleStatus { set; get; }
    }
}