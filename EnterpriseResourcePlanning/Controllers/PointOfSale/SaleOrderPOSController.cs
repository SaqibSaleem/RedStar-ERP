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
            if (collection["cmbEmployee"] == "")
            {
                objSaleOrderPOSBO.EmployeeId = -1;
            }
            else
            {
                objSaleOrderPOSBO.EmployeeId = Convert.ToInt32(collection["cmbEmployee"]);
            }
            if (collection["txtCustomerId"] == "")
            {
                objSaleOrderPOSBO.CustomerId = -1;
            }
            else
            {
                objSaleOrderPOSBO.CustomerId = Convert.ToInt32(collection["txtCustomerId"]);
            }
            objSaleOrderPOSBO.OrderDate = Convert.ToDateTime(collection["txtOrderDate"]);
            objSaleOrderPOSBO.BillNo = collection["txtBillNo"];
            objSaleOrderPOSBO.DiscountId = -1;
            objSaleOrderPOSBO.DiscountType = "None";

            if (collection["txtDiscount"] == "")
            {
                objSaleOrderPOSBO.DiscountValue = 0;
            }
            else
            {
                objSaleOrderPOSBO.DiscountValue = Convert.ToDouble(collection["txtDiscount"]);
            }

            objSaleOrderPOSBO.OrderTotal = Convert.ToDouble(collection["txtGrandTotal"]);
            if (collection["txtDiscount"] == "")
            {
                objSaleOrderPOSBO.DiscountTotal = 0;
            }
            else
            {
                objSaleOrderPOSBO.DiscountTotal = Convert.ToDouble(collection["txtDiscount"]);
            }

            objSaleOrderPOSBO.SaleTax = 0;
            objSaleOrderPOSBO.NetAmountNetAmount = Convert.ToDouble(collection["txtNetAmount"]);
            objSaleOrderPOSBO.Status = 1;
            objSaleOrderPOSBO.CreatedDate = System.DateTime.Now;

            objSaleOrderPOSBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            objSaleOrderPOSBO.CreatedDate = System.DateTime.Now;
            objSaleOrderPOSBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            objSaleOrderPOSBO.ModifiedDate = System.DateTime.Now;
            if(Session["BranchId"].ToString()=="")
            {
                objSaleOrderPOSBO.BranchId = 0;
            }
            else
            {
                objSaleOrderPOSBO.BranchId = Convert.ToInt32(Session["BranchId"]);
            }
            
            objSaleOrderPOSBO.CompanyId = Convert.ToInt32(Session["CompanyId"]);
            objSaleOrderPOSBO.YearNo = System.DateTime.Now.Year;
            objSaleOrderPOSBO.FinancialYearId = 1;
            objSaleOrderPOSBO.PointAwarded = 0;
            objSaleOrderPOSBO.RedeemPoint = 0;
            objSaleOrderPOSBO.RedeemAmount = 0;
            objSaleOrderPOSBO.PyamentTypeId = Convert.ToInt32(collection["cmbPaymentType"]); ;
            objSaleOrderPOSBO.PaymentType = "";
            if (collection["txtReceivedAmount"] == "")
            {
                objSaleOrderPOSBO.PaymentAmount = 0;
            }
            else
            {
                objSaleOrderPOSBO.PaymentAmount = Convert.ToDouble(collection["txtReceivedAmount"]);
            }

            objSaleOrderPOSBO.Balance = 0;
            objSaleOrderPOSBO.RetailWholeSale = "Retail";
            objSaleOrderPOSBO.Commission = 0;
            objSaleOrderPOSBO.CommissionValue = 0;

            objSaleOrderPOSBO.RefundInvoiceNo = "";
            objSaleOrderPOSBO.Note = collection["txtNote"];
            DataTable dtOrderDetail = new DataTable();
            dtOrderDetail.Columns.Add("ProductId", typeof(int));

            dtOrderDetail.Columns.Add("SalePrice", typeof(double));
            dtOrderDetail.Columns.Add("PurchasePrice", typeof(double));

            dtOrderDetail.Columns.Add("Quantity", typeof(double));
            dtOrderDetail.Columns.Add("GrossTotal", typeof(double));
            dtOrderDetail.Columns.Add("Discount", typeof(double));
            dtOrderDetail.Columns.Add("TotalAmount", typeof(double));
            dtOrderDetail.Columns.Add("SalesTax", typeof(double));
            dtOrderDetail.Columns.Add("DiscountPer", typeof(double));
            dtOrderDetail.Columns.Add("SalesTaxValue", typeof(double));


            dtOrderDetail.Columns.Add("EmployeeId", typeof(int));
            dtOrderDetail.Columns.Add("Commission", typeof(double));
            dtOrderDetail.Columns.Add("CommissionValue", typeof(double));
            dtOrderDetail.Columns.Add("RefundClaimNormal", typeof(int));
            dtOrderDetail.Columns.Add("DisPerFlatInd", typeof(int));
            dtOrderDetail.Columns.Add("CompanyId", typeof(int));
            dtOrderDetail.Columns.Add("BranchId", typeof(int));


            string[] arrItemId = collection["txtItemId[]"].Split(',');
            string[] arrSalePrice = collection["txtOrderPrice[]"].Split(',');
            string[] arrQty = collection["txtOrderQty[]"].Split(',');
            string[] arrGrossAmount = collection["txtOrderSubTotal[]"].Split(',');
            string[] arrDiscountValue = collection["txtOrderDiscountValue[]"].Split(',');
            string[] arrTaxRate = collection["txtTaxRate[]"].Split(',');
            string[] arrDiscountPer = collection["txtOrderDiscount[]"].Split(',');
            string[] arrSaleTaxValue = collection["txtTaxValue[]"].Split(',');
            string[] arrEmployeeId = collection["txtEmployeeId[]"].Split(',');
            string[] arrDiscountPerFlat = collection["txtOrderDiscountPerFlat[]"].Split(',');
            for (int i = 0; i < arrItemId.Length; i++)
            {
                int iDiscPerFlatInd = 0;
                if (arrDiscountPerFlat[i].ToString() == "")
                {
                    iDiscPerFlatInd = 0;
                }
                else if (arrDiscountPerFlat[i].ToString() == "Flat")
                {
                    iDiscPerFlatInd = 1;
                }
                else if (arrDiscountPerFlat[i].ToString() == "Percentage")
                {
                    iDiscPerFlatInd = 2;
                }
                else
                {
                    iDiscPerFlatInd = 0;
                }
                int iEmployeeId = 0;
                if (arrEmployeeId[i].ToString() == "")
                {
                    iEmployeeId = 0;
                }
                else
                {
                    iEmployeeId = Convert.ToInt32(arrEmployeeId[i].ToString());
                }
                double dDiscountPer = 0;
                if (arrDiscountPer[i].ToString() == "")
                {
                    dDiscountPer = 0;
                }
                else
                {
                    dDiscountPer = Convert.ToDouble(arrDiscountPer[i].ToString());
                }
                dtOrderDetail.Rows.Add(

                    Convert.ToInt32(arrItemId[i].ToString()),
                    Convert.ToDouble(arrSalePrice[i].ToString()),
                    0,
                    Convert.ToDouble(arrQty[i].ToString()),
                    Convert.ToDouble(arrGrossAmount[i].ToString()),
                    Convert.ToDouble(arrDiscountValue[i].ToString()),
                    Convert.ToDouble(arrTaxRate[i].ToString()),
                  dDiscountPer,
                       Convert.ToDouble(arrSaleTaxValue[i].ToString()),
                       iEmployeeId, 0, 0, 1,
                       iDiscPerFlatInd, Convert.ToInt32(Session["CompanyId"]), Convert.ToInt32(Session["BranchId"])

                    );
            }
            SaleOrderPOSBL objSaleOrderPOSBL = new SaleOrderPOSBL();
            List<SaleOrderPOSBO> cSaleOrderPOSBO = objSaleOrderPOSBL.SavePOSSaleOrder(objSaleOrderPOSBO, dtOrderDetail);
            Int64 SaleOrderId = cSaleOrderPOSBO[0].Id;
            return RedirectToAction("SaleOrderInvoice", new { id = SaleOrderId });
        }
        public ActionResult SaleOrderInvoice(Int64 id=0)
        {
            SaleOrderPOSBO objSaleOrderPOSBO = new SaleOrderPOSBO();
            objSaleOrderPOSBO.Id = 1;
            SaleOrderPOSBL objSaleOrderPOSBL = new SaleOrderPOSBL();
            return View(objSaleOrderPOSBL.SaleOrderInvoice(objSaleOrderPOSBO));
        }
        public ActionResult DailySaleReport()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "StoreSaleDashboard";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10144;
            SecZoneGateBL objSecZoneGateBL = new SecZoneGateBL();
            DataSet dsLeftMenuSecurity = objSecZoneGateBL.LoadSecLeftMenu(objSecZoneGateBO);
            DataTable dtSecurity = dsLeftMenuSecurity.Tables[2];
            ViewData["dsLoadMenu"] = dsLeftMenuSecurity;
            if (dtSecurity.Rows.Count > 0)
            {
                Session["AddRight"] = dtSecurity.Rows[0]["AddRight"].ToString();
                Session["EditRight"] = dtSecurity.Rows[0]["EditRight"].ToString();
                Session["DeleteRight"] = dtSecurity.Rows[0]["DeleteRight"].ToString();
                Session["ViewRight"] = dtSecurity.Rows[0]["ViewRight"].ToString();
                Session["PrintRight"] = dtSecurity.Rows[0]["PrintRight"].ToString();

                ViewData["leftmenuOpen"] = dtSecurity.Rows[0]["ModuleName"].ToString();
                ViewData["leftmenu"] = dtSecurity.Rows[0]["FormName"].ToString();
            }
            return View();
        }
        [HttpPost]
        public ActionResult DailySaleReportPrint(FormCollection collection)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            string sStartDate = "";
            if (collection["txtStartDate"] == null || collection["txtStartDate"] == "")
            {
                sStartDate = System.DateTime.Now.ToShortDateString();
            }
            else
            {
                sStartDate = collection["txtStartDate"];
            }
            string sEndDate = "";
            if (collection["txtEndDate"] == null || collection["txtEndDate"] == "")
            {
                sEndDate = System.DateTime.Now.ToShortDateString();
            }
            else
            {
                sEndDate = collection["txtEndDate"];
            }
            ViewData["StartDate"] = sStartDate;
            ViewData["EndDate"] = sEndDate;
            SaleOrderPOSBL objSaleOrderPOSBL = new SaleOrderPOSBL();
            return View(objSaleOrderPOSBL.DailySaleReportPrint(Convert.ToDateTime(sStartDate), Convert.ToDateTime(sEndDate)).ToList());
        }
    }
}