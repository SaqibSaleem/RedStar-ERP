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

namespace EnterpriseResourcePlanning.Controllers.InventoryManagment.StoreRequisitionManagement
{
    public class StoreRequisitionController : Controller
    {
        // GET: StoreRequisition
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10068;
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
        public ActionResult LoadStoreRequisition()
        {
            StoreRequisitionBL storeRequisitionBL = new StoreRequisitionBL();
            return Json(storeRequisitionBL.LoadStoreRequisition(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadStoreRequisitionById(string id)
        {
            StoreRequisitionBO StoreRequisitionBO = new StoreRequisitionBO();
            StoreRequisitionBO.Id = Convert.ToInt32(id);

            StoreRequisitionBL StoreRequisitionBL = new StoreRequisitionBL();
            return Json(StoreRequisitionBL.LoadStoreRequisitionById(StoreRequisitionBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadStoreRequisitionDetailById(string id)
        {
            StoreRequisitionBO StoreRequisitionBO = new StoreRequisitionBO();
            StoreRequisitionBO.Id = Convert.ToInt32(id);

            StoreRequisitionBL StoreRequisitionBL = new StoreRequisitionBL();
            return Json(StoreRequisitionBL.LoadStoreRequisitionDetailById(StoreRequisitionBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult PrintStoreRequistion(string id)
        {
            StoreRequisitionBO StoreRequisitionBO = new StoreRequisitionBO();
            StoreRequisitionBO.Id = Convert.ToInt32(id);

            StoreRequisitionBL StoreRequisitionBL = new StoreRequisitionBL();
            DataSet ds = StoreRequisitionBL.LoadStoreRequisitionDetailPrintById(StoreRequisitionBO);

            ViewData["PrintStoreReq"] = ds;
            return View();
            //return Json(StoreRequisitionBL.LoadStoreRequisitionDetailPrintById(StoreRequisitionBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteStoreRequisition(string id)
        {
            StoreRequisitionBO StoreRequisitionBO = new StoreRequisitionBO();
            StoreRequisitionBO.Id = Convert.ToInt32(id);

            StoreRequisitionBL StoreRequisitionBL = new StoreRequisitionBL();
            return Json(StoreRequisitionBL.DeleteStoreRequisition(StoreRequisitionBO), JsonRequestBehavior.AllowGet);
        }
        public ActionResult AddNewStoreRequisition()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10069;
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
            // Store Requisition LookUp
            StoreRequisitionBL storeRequisitionBL = new StoreRequisitionBL();
            DataSet dtstoreRequisition = storeRequisitionBL.LoadStoreRequisitionLookup();
            ViewData["StoreRequisition"] = dtstoreRequisition;
            return View();
        }
        public ActionResult SaveStoreRequisitionDetail(FormCollection collection)
        {
            StoreRequisitionBO StoreRequisitionBO = new StoreRequisitionBO();
            StoreRequisitionBO.OrderDate = Convert.ToDateTime(collection["OrderDate"]);
            StoreRequisitionBO.EmployeeId = Convert.ToInt32(collection["EmployeeId"]);
            StoreRequisitionBO.FullName = collection["FullName"];
            StoreRequisitionBO.BillNo = collection["BillNo"];
            StoreRequisitionBO.DiscountId = Convert.ToInt32(collection["DiscountId"]);
            StoreRequisitionBO.DiscountType = collection["DiscountType"];
            StoreRequisitionBO.DiscountValue = Convert.ToDecimal(collection["DiscountValue"]);
            StoreRequisitionBO.OrderTotal = Convert.ToDecimal(collection["txtGrandTotal"]);
            StoreRequisitionBO.DiscountTotal = Convert.ToDecimal(collection["txtDiscountTotal"]);
            StoreRequisitionBO.SalesTax = Convert.ToDecimal(collection["txtTaxValue"]);
            StoreRequisitionBO.FurtherTax = Convert.ToDecimal(collection["txtFurtherTax"]);
            StoreRequisitionBO.NetAmount = Convert.ToDecimal(collection["txtNetAmount"]);
            StoreRequisitionBO.DepartmentId= Convert.ToInt32(collection["DepartmentId"]);
            StoreRequisitionBO.DepartmentName = collection["DepartmentName"];
            StoreRequisitionBO.YearNo = -1;
            StoreRequisitionBO.MonthNo = -1;
            StoreRequisitionBO.FinancialYearId = -1;
            StoreRequisitionBO.FinanicialYearNo = -1;
            StoreRequisitionBO.TotalQty = Convert.ToDouble(collection["txtTotalQty"]);
            if (collection["Status"] == null)
            {
                StoreRequisitionBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                StoreRequisitionBO.Status = 1;
            }
            StoreRequisitionBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            StoreRequisitionBO.CreatedDate = System.DateTime.Now;
            StoreRequisitionBL StoreRequisitionBL = new StoreRequisitionBL();

            DataTable dtStoreRequisitionDetail = new DataTable();
            dtStoreRequisitionDetail.Columns.Add("ItemId", typeof(int));
            dtStoreRequisitionDetail.Columns.Add("Quantity", typeof(double));
            dtStoreRequisitionDetail.Columns.Add("Price", typeof(double));
            dtStoreRequisitionDetail.Columns.Add("TotalPrice", typeof(double));
            dtStoreRequisitionDetail.Columns.Add("Discount", typeof(double));
            dtStoreRequisitionDetail.Columns.Add("TotalAmount", typeof(int));
            dtStoreRequisitionDetail.Columns.Add("NetAmount", typeof(int));

            string[] arrItemId = collection["txtdItemId[]"].Split(',');
            string[] arrQty = collection["txtdQty[]"].Split(',');
            string[] arrPrice = collection["txtItemPrice[]"].Split(',');
            string[] arrDiscount = collection["TxtDiscount[]"].Split(',');
            string[] arrTotal = collection["txtTotal[]"].Split(',');
            string[] arrNetAmount = collection["txtNetAmount[]"].Split(',');
            for (int i = 0; i < arrItemId.Length; i++)
            {
                double dDiscount = 0;
                double dTotal = 0;
                double dNetAmount = 0;
                if (arrDiscount[i].ToString() == "")
                {
                    dDiscount = 0;
                }
                else
                {
                    dDiscount = Convert.ToDouble(arrDiscount[i].ToString());
                }
                if (arrTotal[i].ToString() == "")
                {
                    dTotal = 0;
                }
                else
                {
                    dTotal = Convert.ToDouble(arrTotal[i].ToString());
                }
                if (arrNetAmount[i].ToString() == "")
                {
                    dNetAmount = 0;
                }
                else
                {
                    dNetAmount = Convert.ToDouble(arrNetAmount[i].ToString());
                }

                dtStoreRequisitionDetail.Rows.Add(

                    Convert.ToInt32(arrItemId[i].ToString()),
                    Convert.ToDouble(arrQty[i].ToString()),
                    Convert.ToDouble(arrPrice[i].ToString()),
                    dDiscount, 1,
                    dTotal,
                   dNetAmount

                    );
            }
            StoreRequisitionBL objStoreRequisitionBL = new StoreRequisitionBL();
            objStoreRequisitionBL.SaveStoreRequisitionDetail(StoreRequisitionBO, dtStoreRequisitionDetail);
            return RedirectToAction("Index", "StoreRequisition");//View("~/Employee");
        }
        [HttpGet]
        public ActionResult LoadStoreRequisitionDetailsById(string id)
        {
            StoreRequisitionDetailBO objStoreRequisitionDetailBO = new StoreRequisitionDetailBO();
            objStoreRequisitionDetailBO.StoreRequisitionId = Convert.ToInt32(id);

            StoreRequisitionBL StoreRequisitionBL = new StoreRequisitionBL();
            return Json(StoreRequisitionBL.LoadStoreRequisitionDetailsById(objStoreRequisitionDetailBO), JsonRequestBehavior.AllowGet);
        }
        public ActionResult EditStoreRequisition(string id)
        {
            StoreRequisitionBO objStoreRequisitionBO = new StoreRequisitionBO();
            objStoreRequisitionBO.Id = Convert.ToInt32(id);
            StoreRequisitionBL storeRequisitionBL = new StoreRequisitionBL();
            DataSet dsStoreRequisition = storeRequisitionBL.LoadStoreRequisitionEditById(objStoreRequisitionBO);
            ViewData["StoreRequisitionEdit"] = dsStoreRequisition;
            return View();
        }
        [HttpPost]
        public ActionResult UpdateStoreRequisition(FormCollection collection)
        {
            StoreRequisitionBO StoreRequisitionBO = new StoreRequisitionBO();
            StoreRequisitionBO.OrderDate = Convert.ToDateTime(collection["OrderDate"]);
            StoreRequisitionBO.EmployeeId = Convert.ToInt32(collection["EmployeeId"]);
            StoreRequisitionBO.FullName = collection["FullName"];
            StoreRequisitionBO.BillNo = collection["BillNo"];
            StoreRequisitionBO.DiscountId = Convert.ToInt32(collection["DiscountId"]);
            StoreRequisitionBO.DiscountType = collection["DiscountType"];
            StoreRequisitionBO.DiscountValue = Convert.ToDecimal(collection["DiscountValue"]);
            StoreRequisitionBO.OrderTotal = Convert.ToDecimal(collection["txtGrandTotal"]);
            StoreRequisitionBO.DiscountTotal = Convert.ToDecimal(collection["txtDiscountTotal"]);
            StoreRequisitionBO.SalesTax = Convert.ToDecimal(collection["txtTaxValue"]);
            StoreRequisitionBO.FurtherTax = Convert.ToDecimal(collection["txtFurtherTax"]);
            StoreRequisitionBO.NetAmount = Convert.ToDecimal(collection["txtNetAmount"]);
            StoreRequisitionBO.YearNo = -1;
            StoreRequisitionBO.MonthNo = -1;
            StoreRequisitionBO.FinancialYearId = -1;
            StoreRequisitionBO.FinanicialYearNo = -1;
            StoreRequisitionBO.TotalQty = Convert.ToDouble(collection["txtTotalQty"]);
            if (collection["Status"] == null)
            {
                StoreRequisitionBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                StoreRequisitionBO.Status = 1;
            }
            StoreRequisitionBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            StoreRequisitionBO.CreatedDate = System.DateTime.Now;
            StoreRequisitionBL StoreRequisitionBL = new StoreRequisitionBL();

            DataTable dtStoreRequisitionDetail = new DataTable();
            dtStoreRequisitionDetail.Columns.Add("ItemId", typeof(int));
            dtStoreRequisitionDetail.Columns.Add("Quantity", typeof(double));
            dtStoreRequisitionDetail.Columns.Add("Price", typeof(double));
            dtStoreRequisitionDetail.Columns.Add("TotalPrice", typeof(double));
            dtStoreRequisitionDetail.Columns.Add("Discount", typeof(double));
            dtStoreRequisitionDetail.Columns.Add("TotalAmount", typeof(int));
            dtStoreRequisitionDetail.Columns.Add("NetAmount", typeof(int));

            string[] arrItemId = collection["txtdItemId[]"].Split(',');
            string[] arrQty = collection["txtdQty[]"].Split(',');
            string[] arrPrice = collection["txtItemPrice[]"].Split(',');
            string[] arrDiscount = collection["TxtDiscount[]"].Split(',');
            string[] arrTotal = collection["txtTotal[]"].Split(',');
            string[] arrNetAmount = collection["txtNetAmount[]"].Split(',');
            for (int i = 0; i < arrItemId.Length; i++)
            {
                double dDiscount = 0;
                double dTotal = 0;
                double dNetAmount = 0;
                if (arrDiscount[i].ToString() == "")
                {
                    dDiscount = 0;
                }
                else
                {
                    dDiscount = Convert.ToDouble(arrDiscount[i].ToString());
                }
                if (arrTotal[i].ToString() == "")
                {
                    dTotal = 0;
                }
                else
                {
                    dTotal = Convert.ToDouble(arrTotal[i].ToString());
                }
                if (arrNetAmount[i].ToString() == "")
                {
                    dNetAmount = 0;
                }
                else
                {
                    dNetAmount = Convert.ToDouble(arrNetAmount[i].ToString());
                }

                dtStoreRequisitionDetail.Rows.Add(

                    Convert.ToInt32(arrItemId[i].ToString()),
                    Convert.ToDouble(arrQty[i].ToString()),
                    Convert.ToDouble(arrPrice[i].ToString()),
                    dDiscount, 1,
                    dTotal,
                   dNetAmount

                    );
            }
            StoreRequisitionBL objStoreRequisitionBL = new StoreRequisitionBL();
            objStoreRequisitionBL.SaveStoreRequisitionDetail(StoreRequisitionBO, dtStoreRequisitionDetail);
            return RedirectToAction("Index", "StoreRequisition");//View("~/Employee");
        }

        public ActionResult StoreRequisitionMobile()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10037;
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
        public ActionResult StoreRequisitionMobileDetails(string id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10037;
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
            StoreRequisitionBO objStoreRequisitionBO = new StoreRequisitionBO();
            objStoreRequisitionBO.Id = Convert.ToInt32(id);
            StoreRequisitionBL objStoreRequisitionBL = new StoreRequisitionBL();
            DataSet dsStoreRequisition = objStoreRequisitionBL.LoadStoreRequisitionMobileByIdLookup(objStoreRequisitionBO);
            ViewData["StoreRequisitionDetails"] = dsStoreRequisition;
            return View();
        }

    }
}