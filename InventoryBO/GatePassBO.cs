using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryBO
{
    public class GatePassBO
    {
        public int Id { set; get; }
        public int VehicleId { get; set; }
        public string VehicleNo { get; set; }
        public string DriverName { get; set; }
        public DateTime GatePassDate { get; set; }
        public string GatePassTo { get; set; }
        public string GatePassNo { get; set; }
        public int Status { set; get; }
        public int CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public int ModifiedBy { set; get; }
        public DateTime ModifiedDate { set; get; }
        public string sStatus { set; get; }
        public int SaleOrderId { get; set; }
        public string SaleOrderNo { get; set; }
    }
}