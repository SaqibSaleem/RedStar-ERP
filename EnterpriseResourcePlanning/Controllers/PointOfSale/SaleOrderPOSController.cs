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
        //[HttpPost]
        //public ActionResult SavePOSSaleOrder(FormCollection collection)
        //{
        //    SaleOrderPOSBO objSaleOrderPOSBO = new SaleOrderPOSBO();
        //    //objSaleOrderPOSBO.EmployeeId=
        //    string SaleManCode = collection["txtSaleman"];
        //    if (collection["cmbEmployee"] == "")
        //    {
        //        objSaleOrderPOSBO.EmployeeId = -1;
        //    }
        //    else
        //    {
        //        objSaleOrderPOSBO.EmployeeId = Convert.ToInt32(collection["cmbEmployee"]);
        //    }
        //    if (collection["txtCustomerId"] == "")
        //    {
        //        objSaleOrderPOSBO.CustomerId = -1;
        //    }
        //    else
        //    {
        //        objSaleOrderPOSBO.CustomerId = Convert.ToInt32(collection["txtCustomerId"]);
        //    }
        //    objSaleOrderPOSBO.BillNo = collection["txtBillNo"];
        //    objSaleOrderPOSBO.DiscountId = -1;
        //    objSaleOrderPOSBO.DiscountType = "None";
        //    objSaleOrderPOSBO.DiscountValue = 0;
        //    objSaleOrderPOSBO.DiscountTotal = 0;
        //    objSaleOrderPOSBO.DiscountValue=Convert.ToDouble( collection["txtDiscount"]);
        //    objSaleOrderPOSBO.OrderTotal= Convert.ToDouble(collection["txtGrandTotal"]);
        //    objSaleOrderPOSBO.DiscountTotal = Convert.ToDouble(collection["txtDiscount"]);
        //    objSaleOrderPOSBO.SaleTax= 0;  
        //    objSaleOrderPOSBO.NetAmountNetAmount= Convert.ToDouble(collection["txtNetAmount"]);
        //    objSaleOrderPOSBO.Status = 1;
        //    objSaleOrderPOSBO.CreatedDate = System.DateTime.Now;
            
        //    objSaleOrderPOSBO.CreatedBy = Convert.ToInt32(Session["UserId"]); ;
        //    objSaleOrderPOSBO.CreatedDate = System.DateTime.Now;
        //    objSaleOrderPOSBO.ModifiedBy = Convert.ToInt32(Session["UserId"]); ;
        //    objSaleOrderPOSBO.ModifiedDate = System.DateTime.Now;
        //    objSaleOrderPOSBO.BranchId = Convert.ToInt32(Session["BranchId"]);
        //    objSaleOrderPOSBO.CompanyId= Convert.ToInt32(Session["CompanyId"]);
        //    objSaleOrderPOSBO.YearNo = System.DateTime.Now.Year;
        //    objSaleOrderPOSBO.FinancialYearId = 1;
        //    objSaleOrderPOSBO.PointAwarded = 0;
        //    objSaleOrderPOSBO.RedeemPoint = 0;
        //    objSaleOrderPOSBO.RedeemAmount = 0;
        //    objSaleOrderPOSBO.PyamentTypeId = Convert.ToInt32(collection["cmbPaymentType"]); ;
        //    objSaleOrderPOSBO.PaymentType = "";
        //    objSaleOrderPOSBO.PaymentAmount = 0;
        //    objSaleOrderPOSBO.Balance = 0;
        //    objSaleOrderPOSBO.RetailWholeSale = "Retail";
        //    objSaleOrderPOSBO.Commission = 0;
        //    objSaleOrderPOSBO.CommissionValue = 0;
        //    objSaleOrderPOSBO.CompanyId = 1;
        //    objSaleOrderPOSBO.RefundInvoiceNo = "";
        //    DataTable dtOrderDetail = new DataTable();
        //    dtOrderDetail.Columns.Add("ProductId",typeof(int));

        //    dtOrderDetail.Columns.Add("SalePrice", typeof(double));
        //    dtOrderDetail.Columns.Add("PurchasePrice", typeof(double));

        //    dtOrderDetail.Columns.Add("Quantity", typeof(double));
        //    dtOrderDetail.Columns.Add("GrossTotal", typeof(double));
        //    dtOrderDetail.Columns.Add("Discount", typeof(double));
        //    dtOrderDetail.Columns.Add("TotalAmount", typeof(double));
        //    dtOrderDetail.Columns.Add("SalesTax", typeof(double));
        //    dtOrderDetail.Columns.Add("DiscountPer", typeof(double));
        //    dtOrderDetail.Columns.Add("SalesTaxValue", typeof(double));
            
            
        //    dtOrderDetail.Columns.Add("EmployeeId", typeof(int));
        //    dtOrderDetail.Columns.Add("Commission", typeof(int));
        //    dtOrderDetail.Columns.Add("CommissionValue", typeof(double));
        //    dtOrderDetail.Columns.Add("RefundClaimNormal", typeof(int));
        //    dtOrderDetail.Columns.Add("DisPerFlatInd", typeof(int));
            






        //    return View();
        //}
    }
}