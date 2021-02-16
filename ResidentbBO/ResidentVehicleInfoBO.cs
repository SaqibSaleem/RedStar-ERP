using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ResidentbBO
{
    public class ResidentVehicleInfoBO
    {
        public int Id { set; get; }
        public int VehcileTypeId { set; get; }
        public string VehicleTypeName { set; get; }
        public string Brand { set; get; }
        public string Picture { get; set; }
        public string Model { get; set; }
        public string Color { get; set; }
        public DateTime ManufactureYear { get; set; }
        public string VehicleNumber { get; set; }
        public DateTime ValidTill { get; set; }
        public int DriverNo { get; set; }
        public int Status { set; get; }
        public int CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public decimal Amount { set; get; }
        public string sStatus { set; get; }
        public int ResidentId { get; set; }
        public string StickerNo { set; get; }
        public string ResidentNo { get; set; }
        public DateTime CardExpiryDate { set; get; }
        public string Remarks { get; set; }
        public int RemarksStatus { get; set; }
    }
}