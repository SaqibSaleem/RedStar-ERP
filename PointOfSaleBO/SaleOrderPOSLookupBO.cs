using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PointOfSaleBO
{
    public class SaleOrderPOSLookupBO
    {
        public List<PosDiscountType> sPosDiscountType { get; set; }
        public List<PosPaymentType> sPosPaymentType { get; set; }
        public List<PosVechiletype> sPosVechiletype { get; set; }
        public List<PosVehicle> sPosVehicle { get; set; }
    }
    public class PosDiscountType
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
    public class PosPaymentType
    {
        public int Id { get; set; }
        public string PaymentTypeName { get; set; }
    }
    public class PosVechiletype
    {
        public int Id { get; set; }
        public string vechiletypeName { get; set; }
    }
    public class PosVehicle
    {
        public int Id { get; set; }
        public string VehicleNo { get; set; }
    }
}