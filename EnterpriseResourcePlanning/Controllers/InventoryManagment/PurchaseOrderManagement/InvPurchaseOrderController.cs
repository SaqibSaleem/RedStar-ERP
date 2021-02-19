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

namespace EnterpriseResourcePlanning.Controllers.InventoryManagment.PurchaseOrderManagement
{
    public class InvPurchaseOrderController : Controller
    {
        // GET: InvPurchaseOrder
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10086;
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
        public ActionResult LoadPurchaseOrder()
        {
            PurchaseOrderBL purchaseOrderBL = new PurchaseOrderBL();
            return Json(purchaseOrderBL.LoadPurchaseOrder(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadPurchaseOrderById(string id)
        {
            PurchaseOrderBO PurchaseOrderBO = new PurchaseOrderBO();
            PurchaseOrderBO.Id = Convert.ToInt32(id);

            PurchaseOrderBL PurchaseOrderBL = new PurchaseOrderBL();
            return Json(PurchaseOrderBL.LoadPurchaseOrderById(PurchaseOrderBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeletePurchaseOrder(string id)
        {
            PurchaseOrderBO PurchaseOrderBO = new PurchaseOrderBO();
            PurchaseOrderBO.Id = Convert.ToInt32(id);

            PurchaseOrderBL PurchaseOrderBL = new PurchaseOrderBL();
            return Json(PurchaseOrderBL.DeletePurchaseOrder(PurchaseOrderBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SavePurchaseOrder(FormCollection collection)
        {
            PurchaseOrderBO PurchaseOrderBO = new PurchaseOrderBO();
            PurchaseOrderBO.OrderDate = Convert.ToDateTime(collection["OrderDate"]);
            PurchaseOrderBO.VendorId = Convert.ToInt32(collection["VendorId"]);
            PurchaseOrderBO.VendorName = collection["VendorName"];
            PurchaseOrderBO.BillNo = collection["BillNo"];
            //PurchaseOrderBO.DiscountId = Convert.ToInt32(collection["DiscountId"]);
            //PurchaseOrderBO.DiscountType = collection["DiscountType"];
            //PurchaseOrderBO.DiscountValue = Convert.ToDecimal(collection["DiscountValue"]);
            //PurchaseOrderBO.OrderTotal = Convert.ToDecimal(collection["OrderTotal"]);
            //PurchaseOrderBO.DiscountTotal = Convert.ToDecimal(collection["DiscountTotal"]);
            //PurchaseOrderBO.SalesTax = Convert.ToDecimal(collection["SalesTax"]);
            //PurchaseOrderBO.FurtherTax = Convert.ToDecimal(collection["FurtherTax"]);
            //PurchaseOrderBO.NetAmount = Convert.ToDecimal(collection["NetAmount"]);
            PurchaseOrderBO.YearNo = Convert.ToInt32(collection["YearNo"]);
            PurchaseOrderBO.MonthNo = Convert.ToInt32(collection["MonthNo"]);
            PurchaseOrderBO.FinancialYearId = Convert.ToInt32(collection["FinancialYearId"]);
            PurchaseOrderBO.FinanicialYearNo = Convert.ToInt32(collection["FinanicialYearNo"]);

            if (collection["Status"] == null)
            {
                PurchaseOrderBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                PurchaseOrderBO.Status = 1;
            }
            PurchaseOrderBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            PurchaseOrderBO.CreatedDate = System.DateTime.Now;
            PurchaseOrderBL PurchaseOrderBL = new PurchaseOrderBL();
            return Json(PurchaseOrderBL.SavePurchaseOrder(PurchaseOrderBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdatePurchaseOrder(FormCollection collection)
        {
            PurchaseOrderBO PurchaseOrderBO = new PurchaseOrderBO();
            PurchaseOrderBO.Id = Convert.ToInt32(collection["hdId"]);
            PurchaseOrderBO.OrderDate = Convert.ToDateTime(collection["OrderDate"]);
            PurchaseOrderBO.VendorId = Convert.ToInt32(collection["VendorId"]);
            PurchaseOrderBO.VendorName = collection["VendorName"];
            PurchaseOrderBO.BillNo = collection["BillNo"];
            //PurchaseOrderBO.DiscountId = Convert.ToInt32(collection["DiscountId"]);
            //PurchaseOrderBO.DiscountType = collection["DiscountType"];
            //PurchaseOrderBO.DiscountValue = Convert.ToDecimal(collection["DiscountValue"]);
            //PurchaseOrderBO.OrderTotal = Convert.ToDecimal(collection["OrderTotal"]);
            //PurchaseOrderBO.DiscountTotal = Convert.ToDecimal(collection["DiscountTotal"]);
            //PurchaseOrderBO.SalesTax = Convert.ToDecimal(collection["SalesTax"]);
            //PurchaseOrderBO.FurtherTax = Convert.ToDecimal(collection["FurtherTax"]);
            //PurchaseOrderBO.NetAmount = Convert.ToDecimal(collection["NetAmount"]);
            PurchaseOrderBO.YearNo = Convert.ToInt32(collection["YearNo"]);
            PurchaseOrderBO.MonthNo = Convert.ToInt32(collection["MonthNo"]);
            PurchaseOrderBO.FinancialYearId = Convert.ToInt32(collection["FinancialYearId"]);
            PurchaseOrderBO.FinanicialYearNo = Convert.ToInt32(collection["FinanicialYearNo"]);
            if (collection["Status"] == null)
            {
                PurchaseOrderBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                PurchaseOrderBO.Status = 1;
            }
            PurchaseOrderBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            PurchaseOrderBO.ModifiedDate = System.DateTime.Now;

            PurchaseOrderBL PurchaseOrderBL = new PurchaseOrderBL();
            return Json(PurchaseOrderBL.UpdatePurchaseOrder(PurchaseOrderBO), JsonRequestBehavior.AllowGet);
        }
        public ActionResult SavePurchaseOrderDetail(FormCollection collection)
        {
            PurchaseOrderBO PurchaseOrderBO = new PurchaseOrderBO();
            PurchaseOrderBO.OrderDate = Convert.ToDateTime(collection["OrderDate"]); //1
            PurchaseOrderBO.VendorId = Convert.ToInt32(collection["VendorId"]); //2
            PurchaseOrderBO.VendorName = collection["VendorName"]; //3
            PurchaseOrderBO.BillNo = collection["BillNo"]; //4
            PurchaseOrderBO.DiscountId = Convert.ToInt32(collection["DiscountId"]);
            PurchaseOrderBO.DiscountType = "";// collection["DiscountType"];
            PurchaseOrderBO.DiscountValue = Convert.ToDecimal(collection["DiscountValue"]);
            PurchaseOrderBO.OrderTotal = Convert.ToDecimal(collection["txtDiscountTotal"]);
            PurchaseOrderBO.DiscountTotal = Convert.ToDecimal(collection["TxtdDiscount"]);
            PurchaseOrderBO.SalesTax = Convert.ToDecimal(collection["txtTaxValue"]);
            PurchaseOrderBO.FurtherTax = Convert.ToDecimal(collection["txtFurtherTax"]);
            PurchaseOrderBO.NetAmount = Convert.ToDecimal(collection["txtNetAmount"]);
            PurchaseOrderBO.YearNo = Convert.ToInt32(collection["YearNo"]);
            PurchaseOrderBO.MonthNo = Convert.ToInt32(collection["MonthNo"]);
            PurchaseOrderBO.FinancialYearId =1;
            PurchaseOrderBO.FinanicialYearNo = Convert.ToInt32(collection["YearNo"]);
            PurchaseOrderBO.ReferenceNo = collection["ReferenceNo"];
            PurchaseOrderBO.Note = collection["Note"];
            PurchaseOrderBO.ModeOfPayment = collection["ModeOfPayment"];
            PurchaseOrderBO.JobNo = collection["JobNo"];
            if (collection["Status"] == null)
            {
                PurchaseOrderBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                PurchaseOrderBO.Status = 1;
            }
            PurchaseOrderBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            PurchaseOrderBO.CreatedDate = System.DateTime.Now;
            PurchaseOrderBL PurchaseOrderBL = new PurchaseOrderBL();

            DataTable dtPurchaseOrderDetail = new DataTable();
            dtPurchaseOrderDetail.Columns.Add("ItemId", typeof(int));
            dtPurchaseOrderDetail.Columns.Add("Quantity", typeof(double));
            dtPurchaseOrderDetail.Columns.Add("Price", typeof(double));
            dtPurchaseOrderDetail.Columns.Add("TotalPrice", typeof(double));
            dtPurchaseOrderDetail.Columns.Add("Discount", typeof(double));
            dtPurchaseOrderDetail.Columns.Add("TotalAmount", typeof(int));
            dtPurchaseOrderDetail.Columns.Add("NetAmount", typeof(int));

            string[] arrItemId = collection["txtdItemId[]"].Split(',');
            string[] arrQty = collection["txtdQty[]"].Split(',');
            string[] arrPrice = collection["txtItemPrice[]"].Split(',');
            string[] arrDiscount = collection["TxtDiscount[]"].Split(',');
            string[] arrTotal = collection["txtTotal[]"].Split(',');
            string[] arrNetAmount = collection["txtNetAmount[]"].Split(',');
            for (int i = 0; i < arrItemId.Length; i++)
            {
                double dDiscount = 0;
                if (arrDiscount[i].ToString() == "")
                {
                    dDiscount = 0;
                }
                else
                {
                    dDiscount = Convert.ToDouble(arrDiscount[i].ToString());
                }
                dtPurchaseOrderDetail.Rows.Add(

                    Convert.ToInt32(arrItemId[i].ToString()),
                    Convert.ToDouble(arrQty[i].ToString()),
                    Convert.ToDouble(arrPrice[i].ToString()),

                dDiscount, 1,
                    Convert.ToDouble(arrTotal[i].ToString()),
                    Convert.ToDouble(arrNetAmount[i].ToString())

                    );
            }
            PurchaseOrderBL objPurchaseOrderBL = new PurchaseOrderBL();
            objPurchaseOrderBL.SavePurchaseOrderDetail(PurchaseOrderBO, dtPurchaseOrderDetail);
            return RedirectToAction("Index", "InvPurchaseOrder");//View("~/Employee");
        }
        public ActionResult AddNewPurchaseOrder()
        {
            if(Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10086;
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


            // Purchase Order LookUp
            PurchaseOrderBL purchaseOrderBL = new PurchaseOrderBL();
            DataSet dtPurchaseOrder = purchaseOrderBL.LoadPurchaseOrderLookup();
            ViewData["PurchaseOrderLookUp"] = dtPurchaseOrder;

            return View();
        }
        public ActionResult PrintPurchaseOrderDetails(string id)
        {
            PurchaseOrderBO objPurchaseOrderBO = new PurchaseOrderBO();
            objPurchaseOrderBO.Id = Convert.ToInt32(id);
            PurchaseOrderBL objPurchaseOrderBL = new PurchaseOrderBL();
            DataSet dsPurchaseOrder = objPurchaseOrderBL.PrintPurchaseOrderDetails(objPurchaseOrderBO);
            ViewData["PurchaseOrder"] = dsPurchaseOrder;
            return View();
        }
    }
}