using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using PointOfSaleBL;
using PointOfSaleBO;
using InventoryBO;
using InventoryBL;
namespace EnterpriseResourcePlanning.Controllers.PointOfSale
{
    public class SaleOrderPOSController : Controller
    {
        // GET: SaleOrderPOS
        public ActionResult Index()
        {
            SaleOrderPOSLookupBO objPointOfSaleBO = new SaleOrderPOSLookupBO();
            SaleOrderPOSLookupBL objSaleOrderPOSLookupBL = new SaleOrderPOSLookupBL();
            return View(objSaleOrderPOSLookupBL.POSLookup().ToList());
        }
        [HttpPost]
        public ActionResult LoadDataByVehicleNo(string VehicleNo)
        {
            POSVehicleBO objPOSVehicleBO = new POSVehicleBO();
            objPOSVehicleBO.VehicleNo = VehicleNo;
            SaleOrderPOSLookupBL objSaleOrderPOSLookupBL = new SaleOrderPOSLookupBL();
            return Json(objSaleOrderPOSLookupBL.LoadDataByVehicleNo(objPOSVehicleBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult LoadItemDataPOS(string BarCode)
        {
            ItemBO objItemBO = new ItemBO();
            objItemBO.BarCode = BarCode;
            ItemBL objItemBL = new ItemBL();
            return Json(objItemBL.LoadItemDataPOS(objItemBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SavePOSSaleOrder(FormCollection collection)
        {
            SaleOrderPOSBO objSaleOrderPOSBO = new SaleOrderPOSBO();
            //objSaleOrderPOSBO.EmployeeId=
            string SaleManCode = collection["txtSaleman"];
            return View();
        }
    }
}