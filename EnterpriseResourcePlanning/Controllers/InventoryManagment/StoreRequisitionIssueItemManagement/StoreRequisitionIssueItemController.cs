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
namespace EnterpriseResourcePlanning.Controllers.InventoryManagment.StoreRequisitionIssueItemManagement
{
    public class StoreRequisitionIssueItemController : Controller
    {
        // GET: StoreRequisitionIssueItem
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10072;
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
        public ActionResult LoadStoreRequisitionIssueItem()
        {
            StoreRequisitionIssueItemBL StoreRequisitionIssueItemBL = new StoreRequisitionIssueItemBL();
            return Json(StoreRequisitionIssueItemBL.LoadStoreRequisitionIssueItem(), JsonRequestBehavior.AllowGet);
        }
        public ActionResult AddNewStoreRequisitionItemIssue()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10072;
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
            StoreRequisitionIssueItemBL objStoreRequisitionIssueItemBL = new StoreRequisitionIssueItemBL();
            DataSet dtStoreRequisitionIssueItem = objStoreRequisitionIssueItemBL.LoadStoreRequisitionIssueItemLookup();
            ViewData["StoreRequisitionIssueItem"] = dtStoreRequisitionIssueItem;
            return View();
        }
        public ActionResult SaveStoreRequisitionDetail(FormCollection collection)
        {
            StoreRequisitionIssueItemBO StoreRequisitionIssueItemBO = new StoreRequisitionIssueItemBO();
            StoreRequisitionIssueItemBO.OrderDate = System.DateTime.Now;
            StoreRequisitionIssueItemBO.EmployeeId = Convert.ToInt32(collection["EmployeeId"]);
            StoreRequisitionIssueItemBO.FullName = collection["FullName"];
            StoreRequisitionIssueItemBO.RequistionId = Convert.ToInt32(collection["RequistionId"]);
            StoreRequisitionIssueItemBO.RequistionNo = collection["RequistionNo"];
            StoreRequisitionIssueItemBO.BillNo = collection["BillNo"];
            StoreRequisitionIssueItemBO.JobNo = collection["JobNo"];
            StoreRequisitionIssueItemBO.Note = collection["Note"];
            StoreRequisitionIssueItemBO.DiscountId = 1;
            StoreRequisitionIssueItemBO.DiscountType = collection["DiscountType"];
            StoreRequisitionIssueItemBO.DiscountValue = Convert.ToDecimal(collection["DiscountValue"]);
            StoreRequisitionIssueItemBO.OrderTotal = Convert.ToDecimal(collection["OrderTotal"]);
            StoreRequisitionIssueItemBO.DiscountTotal = Convert.ToDecimal(collection["DiscountTotal"]);
            StoreRequisitionIssueItemBO.SalesTax = Convert.ToDecimal(collection["SalesTax"]);
            StoreRequisitionIssueItemBO.FurtherTax = Convert.ToDecimal(collection["FurtherTax"]);
            StoreRequisitionIssueItemBO.NetAmount = Convert.ToDecimal(collection["NetAmount"]);
            StoreRequisitionIssueItemBO.YearNo = -1;
            StoreRequisitionIssueItemBO.MonthNo = -1;
            StoreRequisitionIssueItemBO.FinancialYearId = -1;
            StoreRequisitionIssueItemBO.FinanicialYearNo = -1;
            StoreRequisitionIssueItemBO.OrderDueDate = System.DateTime.Now;
            StoreRequisitionIssueItemBO.TotalQty = Convert.ToDouble(collection["TotalQty"]);
            if (collection["Status"] == null)
            {
                StoreRequisitionIssueItemBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                StoreRequisitionIssueItemBO.Status = 1;
            }
            StoreRequisitionIssueItemBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            StoreRequisitionIssueItemBO.CreatedDate = System.DateTime.Now;
            StoreRequisitionIssueItemBL StoreRequisitionIssueItemBL = new StoreRequisitionIssueItemBL();

            DataTable dtStoreRequisitionIssueDetail = new DataTable();
            dtStoreRequisitionIssueDetail.Columns.Add("ItemId", typeof(int));
            dtStoreRequisitionIssueDetail.Columns.Add("ItemName", typeof(string));
            dtStoreRequisitionIssueDetail.Columns.Add("Quantity", typeof(double));


            string[] arrItemId = collection["txtItemId[]"].Split(',');
            string[] arrItemName = collection["txtItemName[]"].Split(',');
            string[] arrQty = collection["txtQty[]"].Split(',');

            for (int i = 0; i < arrItemId.Length; i++)
            {

                dtStoreRequisitionIssueDetail.Rows.Add(

                    Convert.ToInt32(arrItemId[i].ToString()),
                    arrItemName[i].ToString(),
                    Convert.ToDouble(arrQty[i].ToString())
                    );
            }
            StoreRequisitionIssueItemBL objStoreRequisitionIssueItemBL = new StoreRequisitionIssueItemBL();
            objStoreRequisitionIssueItemBL.SaveStoreRequisitionIssueItemDetail(StoreRequisitionIssueItemBO, dtStoreRequisitionIssueDetail);
            return RedirectToAction("Index", "StoreRequisitionIssueItem");//View("~/Employee");
        }
        public ActionResult LoadIssueItemDetailPrintById(string id)
        {
            StoreRequisitionIssueItemBO objStoreRequisitionIssueItemBO = new StoreRequisitionIssueItemBO();
            objStoreRequisitionIssueItemBO.Id = Convert.ToInt32(id);
            StoreRequisitionIssueItemBL objStoreRequisitionIssueItemBL = new StoreRequisitionIssueItemBL();
            DataSet dsStoreRequisitionIssueItemBL = objStoreRequisitionIssueItemBL.LoadIssueItemDetailPrintById(objStoreRequisitionIssueItemBO);
            ViewData["IssueItemPrint"] = dsStoreRequisitionIssueItemBL;
            return View();
        }
    }
}