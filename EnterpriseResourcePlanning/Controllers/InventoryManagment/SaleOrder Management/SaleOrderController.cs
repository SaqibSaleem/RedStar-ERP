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
        public ActionResult SaveSaleOrderDetail(FormCollection collection)
        {
            SaleOrderBO SaleOrderBO = new SaleOrderBO();
            SaleOrderBO.OrderDate = Convert.ToDateTime(collection["OrderDate"]); //1
            SaleOrderBO.CustomerId = Convert.ToInt32(collection["CustomerId"]); //2
            SaleOrderBO.CustomerName = collection["CustomerName"]; //3
            SaleOrderBO.BillNo = collection["BillNo"]; //4
            SaleOrderBO.YearNo = Convert.ToDateTime(collection["OrderDate"]).Year;
            SaleOrderBO.MonthNo = Convert.ToDateTime(collection["OrderDate"]).Month;
            SaleOrderBO.Note = collection["Note"];
            SaleOrderBO.WarehouseId =Convert.ToInt32(collection["WarehouseId"]);
            SaleOrderBO.WarehouseName = collection["WarehouseName"];
            SaleOrderBO.LocalExport = collection["LocalExport"];
            SaleOrderBO.FinancialYearId = 1;
            SaleOrderBO.FinanicialYearNo = 2021;

            if (collection["Status"] == null)
            {
                SaleOrderBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                SaleOrderBO.Status = 1;
            }
            SaleOrderBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            SaleOrderBO.CreatedDate = System.DateTime.Now;
            SaleOrderBL SaleOrderBL = new SaleOrderBL();

            DataTable dtSaleOrderDetail = new DataTable();
            dtSaleOrderDetail.Columns.Add("ItemId", typeof(int));
            dtSaleOrderDetail.Columns.Add("Quantity", typeof(double));
            dtSaleOrderDetail.Columns.Add("Price", typeof(double));
            dtSaleOrderDetail.Columns.Add("TotalPrice", typeof(double));
            dtSaleOrderDetail.Columns.Add("Discount", typeof(double));
            dtSaleOrderDetail.Columns.Add("TotalAmount", typeof(int));
            dtSaleOrderDetail.Columns.Add("NetAmount", typeof(int));

            string[] arrItemId = collection["txtdItemId[]"].Split(',');
            string[] arrQty = collection["txtdQty[]"].Split(',');
            string[] arrPrice = collection["txtItemPrice[]"].Split(',');
            string[] arrDiscount = collection["TxtDiscount[]"].Split(',');
            string[] arrTotal = collection["txtTotal[]"].Split(',');
            string[] arrNetAmount = collection["txtNetAmount[]"].Split(',');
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
                dtSaleOrderDetail.Rows.Add(

                    Convert.ToInt32(arrItemId[i].ToString()),
                    Convert.ToDouble(arrQty[i].ToString()),
                    Convert.ToDouble(arrPrice[i].ToString()),
                    dDiscount, 1,
                    Convert.ToDouble(arrTotal[i].ToString()),
                    Convert.ToDouble(arrNetAmount[i].ToString())

                    );
            }
            SaleOrderBL objSaleOrderBL = new SaleOrderBL();
            objSaleOrderBL.SaveSaleOrderDetail(SaleOrderBO, dtSaleOrderDetail);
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
    }
}