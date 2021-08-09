using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PointOfSaleBO
{
    public class POSVehicleBO
    {
        public int Id { set; get; }
        public string VehicleNo { set; get; }
        public string CustomerName { set; get; }
        public string MobileNumber { set; get; }
        public int VehicleTyeId { set; get; }
        public string VehicleTypeName { set; get; }
        public double OliMilage { set; get; }
        public double CurrentMilage { set; get; }
        public double DuaMilage { set; get; }
        public double AvgMilage { set; get; }
        public DateTime PendingOilDate { set; get; }
        public string OilName { set; get; }
        public string OilFilter { set; get; }
        public string AirFilter { set; get; }
        public string ACFilter { set; get; }
        public string WorkerName { set; get; }
        public int ExpectedDays { set; get; }
        public double Credit { set; get; }
        public string Description { set; get; }
        public string OtherProduct { set; get; }
        public int OilNameProductId { set; get; }
        public int OilFilterProductId { set; get; }
        public int AirFilterProductId { set; get; }
        public int ACFilterProductId { set; get; }
        public int OtherProductId { set; get; }
        public int GeneralVehicleId { set; get; }
        public int VehicleModelId { set; get; }
        public int Status { set; get; }
        public int CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public string sStatus { set; get; }
        public string Maker { set; get; }
        public string ModelName { set; get; }
    }
}