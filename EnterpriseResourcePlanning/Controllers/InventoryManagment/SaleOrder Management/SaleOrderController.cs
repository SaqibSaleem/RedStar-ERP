using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using InventoryBL;
using InventoryBO;

namespace EnterpriseResourcePlanning.Controllers.InventoryManagment.SaleOrder_Management
{
    public class SaleOrderController : Controller
    {
        // GET: SaleOrder
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "SaleOrder";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10094;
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
        [HttpGet]
        public ActionResult LoadSaleOrder()
        {
            SaleOrderBL objSaleOrderBL = new SaleOrderBL();
            return Json(objSaleOrderBL.LoadSaleOrder(), JsonRequestBehavior.AllowGet);
        }
        public ActionResult AddNewSaleOrder()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10094;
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
            // GRN Order LookUp
            SaleOrderBL objSaleOrderBL = new SaleOrderBL();
            DataSet dsSaleOrder = objSaleOrderBL.LoadSaleOrderLookup();
            ViewData["SaleOrderInfo"] = dsSaleOrder;
            return View();
        }
        public ActionResult AddNewVendorSaleOrder()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10094;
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
            // GRN Order LookUp
            SaleOrderBL objSaleOrderBL = new SaleOrderBL();
            DataSet dsSaleOrder = objSaleOrderBL.LoadSaleOrderLookupVendor();
            ViewData["SaleOrderInfo"] = dsSaleOrder;
            return View();
        }
        public ActionResult ReturnSaleOrder()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10094;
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
            // GRN Order LookUp
            SaleOrderBL objSaleOrderBL = new SaleOrderBL();
            DataSet dsSaleOrder = objSaleOrderBL.LoadSaleOrderLookup();
            ViewData["SaleOrderInfo"] = dsSaleOrder;
            return View();
        }
        public ActionResult SaveSaleOrderDetail(FormCollection collection)
        {
            SaleOrderBO saleOrderBO = new SaleOrderBO();
            saleOrderBO.OrderDate = Convert.ToDateTime(collection["OrderDate"]); //1
            saleOrderBO.CustomerId = Convert.ToInt32(collection["CustomerId"]); //2
            saleOrderBO.CustomerName = collection["CustomerName"]; //3
            saleOrderBO.BillNo = collection["BillNo"]; //4
            saleOrderBO.YearNo = Convert.ToDateTime(collection["OrderDate"]).Year;
            saleOrderBO.MonthNo = Convert.ToDateTime(collection["OrderDate"]).Month;
            saleOrderBO.Note = collection["Note"];
            if (collection["WarehouseId"] == "")
            {
                saleOrderBO.WarehouseId = 0;
            }
            else
            {
                saleOrderBO.WarehouseId = Convert.ToInt32(collection["WarehouseId"]);
            }
            saleOrderBO.WarehouseName = collection["WarehouseName"];
            saleOrderBO.LocalExport = collection["LocalExport"];
            saleOrderBO.FinancialYearId = 1;
            saleOrderBO.FinanicialYearNo = System.DateTime.Now.Year;
           
            saleOrderBO.DiscountType = "Per";
            saleOrderBO.DiscountValue = Convert.ToDecimal(collection["txtDiscountValue"]);
            saleOrderBO.OrderTotal = Convert.ToDecimal(collection["txtGrandTotal"]);
            saleOrderBO.DiscountTotal = Convert.ToDecimal(collection["txtDiscountTotal"]);
            saleOrderBO.SalesTax = Convert.ToDecimal(collection["txtTaxValue"]); 
            saleOrderBO.FurtherTax = Convert.ToDecimal(collection["txtGrandTaxValue"]);
            saleOrderBO.NetAmount = Convert.ToDecimal(collection["txtNetAmount"]);
            if (collection["Status"] == null)
            {
                saleOrderBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                saleOrderBO.Status = 1;
            }
            if (collection["chkTaxableInvoice"] == null)
            {
                saleOrderBO.IsTaxable = 0;
            }
            else if (collection["chkTaxableInvoice"] == "on")
            {
                saleOrderBO.IsTaxable = 1;
            }
            saleOrderBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            saleOrderBO.CreatedDate = System.DateTime.Now;
            saleOrderBO.IsReturn = Convert.ToInt32(collection["IsReturn"]);
            saleOrderBO.SaleOrderStatus = Convert.ToInt32(collection["SaleOrderStatus"]);
            SaleOrderBL SaleOrderBL = new SaleOrderBL();

            DataTable dtSaleOrderDetail = new DataTable();
            dtSaleOrderDetail.Columns.Add("ItemId", typeof(int));
            dtSaleOrderDetail.Columns.Add("Quantity", typeof(double));
            dtSaleOrderDetail.Columns.Add("Price", typeof(double));
            dtSaleOrderDetail.Columns.Add("TotalPrice", typeof(double));
            dtSaleOrderDetail.Columns.Add("Discount", typeof(double));
            dtSaleOrderDetail.Columns.Add("DiscountValue", typeof(double));
            dtSaleOrderDetail.Columns.Add("TotalAmount", typeof(int));
            dtSaleOrderDetail.Columns.Add("NetAmount", typeof(int));
            dtSaleOrderDetail.Columns.Add("TaxValue", typeof(int));
            string[] arrItemId = collection["txtdItemId[]"].Split(',');
            string[] arrQty = collection["txtdQty[]"].Split(',');
            string[] arrPrice = collection["txtItemPrice[]"].Split(',');
            string[] arrDiscount = collection["TxtDiscount[]"].Split(',');
            string[] arrDiscountVal = collection["TxtDiscountValue[]"].Split(',');
            string[] arrTotal = collection["txtTotal[]"].Split(',');
            string[] arrNetAmount = collection["txtNetAmount[]"].Split(',');
            string[] arrTaxValue = collection["txtTaxValue[]"].Split(',');
            for (int i = 0; i < arrItemId.Length; i++)
            {
                double dDiscount = 0;
                if(arrDiscount[i]=="")
                {
                    dDiscount = 0;
                }
                else
                {
                    dDiscount = Convert.ToDouble(arrDiscount[i]);
                }
                double dDiscountValue = 0;
                if (arrDiscountVal[i] == "")
                {
                    dDiscountValue = 0;
                }
                else
                {
                    dDiscountValue = Convert.ToDouble(arrDiscountVal[i]);
                }
                double dQty =Convert.ToDouble( arrQty[i].ToString());
                if(saleOrderBO.IsReturn==1)
                {
                    dQty = dQty * -1;
                }
                dtSaleOrderDetail.Rows.Add(

                    Convert.ToInt32(arrItemId[i].ToString()),
                   dQty,
                    Convert.ToDouble(arrPrice[i].ToString()),
                     Convert.ToDouble(arrPrice[i].ToString()),
                    dDiscount, dDiscountValue,
                    Convert.ToDouble(arrTotal[i].ToString()),
                    Convert.ToDouble(arrNetAmount[i].ToString()),
                    Convert.ToDouble(arrTaxValue[i].ToString())

                    );
            }
            SaleOrderBL objSaleOrderBL = new SaleOrderBL();
            objSaleOrderBL.SaveSaleOrderDetail(saleOrderBO, dtSaleOrderDetail);
            return RedirectToAction("Index", "SaleOrder");
        }
        public ActionResult PrintSaleOrderDetails(string id)
        {
            SaleOrderBO objSaleOrderBO = new SaleOrderBO();
            objSaleOrderBO.Id = Convert.ToInt32(id);
            SaleOrderBL objSaleOrderBL = new SaleOrderBL();
            DataSet dsGRNOrder = objSaleOrderBL.PrintSaleOrderDetails(objSaleOrderBO);
            ViewData["dsSaleOrder"] = dsGRNOrder;
            return View();
        }

        public ActionResult LoadSaleOrderForRemoteByCustomerId(SaleOrderBO pObjSaleOrderBO)
        {
            SaleOrderBL objSaleOrderBL = new SaleOrderBL();
            return Json(objSaleOrderBL.LoadSaleOrderForRemoteByCustomerId(pObjSaleOrderBO), JsonRequestBehavior.AllowGet);
        }
        public ActionResult UpdateSaleOrderForRemoteByCustomerId(SaleOrderBO pObjSaleOrderBO)
        {
            SaleOrderBL objSaleOrderBL = new SaleOrderBL();
            return Json(objSaleOrderBL.UpdateSaleOrderForRemoteByCustomerId(pObjSaleOrderBO), JsonRequestBehavior.AllowGet);
        }
        public ActionResult EditSaleOrder(string id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10094;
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

            SaleOrderBO objSaleOrderBO = new SaleOrderBO();
            objSaleOrderBO.Id = Convert.ToInt32(id);
            SaleOrderBL objSaleOrderBL = new SaleOrderBL();
            DataSet ds = objSaleOrderBL.LoadPSaleOrderLookupForEdit(objSaleOrderBO);
            ViewData["SaleOrderInfo"] = ds;
            return View();
        }
        public ActionResult LoadSaleOrderDetailBySaleOrderId(string id)
        {
            SaleOrderBL objSaleOrderBL = new SaleOrderBL();
         
            return Json(objSaleOrderBL.LoadSaleOrderDetailBySaleOrderId(Convert.ToInt32(id)), JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetDiscountValue(int itemId,int CustomerId)
        {
            SaleOrderBO objSaleOrderBO = new SaleOrderBO();
            objSaleOrderBO.Id = itemId;
            objSaleOrderBO.CustomerId = CustomerId; /*Convert.ToInt32(collection["CustomerId"]);*/
            SaleOrderBL objSaleOrderBL = new SaleOrderBL();
           
            return Json(objSaleOrderBL.GetDiscountValue(objSaleOrderBO), JsonRequestBehavior.AllowGet);
        }
    }
}