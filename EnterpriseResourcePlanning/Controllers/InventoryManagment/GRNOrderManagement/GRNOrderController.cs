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


namespace EnterpriseResourcePlanning.Controllers.InventoryManagment.GRNOrderManagement
{
    public class GRNOrderController : Controller
    {
        // GET: GRNOrder
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User/Login");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 70084;
            SecZoneGateBL objSecZoneGateBL = new SecZoneGateBL();
            DataTable dtSecurity = objSecZoneGateBL.LoadSecurityByZoneFormId(objSecZoneGateBO);
            if (dtSecurity.Rows.Count > 0)
            {
                Session["AddRight"] = dtSecurity.Rows[0]["AddRight"].ToString();
                Session["EditRight"] = dtSecurity.Rows[0]["EditRight"].ToString();
                Session["DeleteRight"] = dtSecurity.Rows[0]["DeleteRight"].ToString();
                Session["ViewRight"] = dtSecurity.Rows[0]["ViewRight"].ToString();
                Session["PrintRight"] = dtSecurity.Rows[0]["PrintRight"].ToString();
            }
            ViewData["leftmenuDashboard"] = "";
            ViewData["leftmenuAttendance"] = "";
            ViewData["leftmenuAttendanceOpen"] = "";
            ViewData["leftmenuHRIS"] = "active";
            ViewData["leftmenuHRISOpen"] = "menu-open";
            ViewData["leftmenuPAYROLL"] = "";
            ViewData["leftmenuLOAN"] = "";
            ViewData["leftmenuINVENTORY"] = "";
            ViewData["leftmenuCosting"] = "";
            ViewData["leftmenuVisitor"] = "";
            ViewData["leftmenuSecurity"] = "";

            ViewData["leftmenuHRISDep"] = "active";
            ViewData["leftmenuAttLeaveType"] = "";

            return View();
        }
        [HttpGet]
        public ActionResult LoadGRNOrder()
        {
            GRNOrderBL objGRNOrderBL = new GRNOrderBL();
            return Json(objGRNOrderBL.LoadGRNOrder(), JsonRequestBehavior.AllowGet);
        }
        public ActionResult AddNewGRNOrder()
        {
            // GRN Order LookUp
            GRNOrderBL objGRNOrderBL = new GRNOrderBL();
            DataSet dsGRNOrder = objGRNOrderBL.LoadGRNOrderLookup();
            ViewData["GRNOrderInfo"] = dsGRNOrder;
            return View();
        }
        public ActionResult SaveGRNOrderDetail(FormCollection collection)
        {
            GRNOrderBO GRNOrderBO = new GRNOrderBO();
            GRNOrderBO.OrderDate = Convert.ToDateTime(collection["OrderDate"]); //1
            GRNOrderBO.VendorId = Convert.ToInt32(collection["VendorId"]); //2
            GRNOrderBO.PurchaseOrderNo = collection["PurchaseOrderNo"]; //3
            GRNOrderBO.PurchaseOrderId = Convert.ToInt32(collection["PurchaseOrderId"]); //2
            GRNOrderBO.VendorName = collection["VendorName"]; //3
            GRNOrderBO.BillNo = collection["BillNo"]; //4
            GRNOrderBO.YearNo = Convert.ToInt32(collection["YearNo"]);
            GRNOrderBO.MonthNo = Convert.ToInt32(collection["MonthNo"]);
            GRNOrderBO.FinancialYearId = 1;
            GRNOrderBO.FinanicialYearNo = 2021;

            if (collection["Status"] == null)
            {
                GRNOrderBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                GRNOrderBO.Status = 1;
            }
            GRNOrderBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            GRNOrderBO.CreatedDate = System.DateTime.Now;
            GRNOrderBL GRNOrderBL = new GRNOrderBL();

            DataTable dtGRNOrderDetail = new DataTable();
            dtGRNOrderDetail.Columns.Add("ItemId", typeof(int));
            dtGRNOrderDetail.Columns.Add("Quantity", typeof(double));
            dtGRNOrderDetail.Columns.Add("Price", typeof(double));
            dtGRNOrderDetail.Columns.Add("TotalPrice", typeof(double));
            dtGRNOrderDetail.Columns.Add("Discount", typeof(double));
            dtGRNOrderDetail.Columns.Add("TotalAmount", typeof(int));
            dtGRNOrderDetail.Columns.Add("NetAmount", typeof(int));

            string[] arrItemId = collection["txtdItemId[]"].Split(',');
            string[] arrQty = collection["txtdQty[]"].Split(',');
            string[] arrPrice = collection["txtItemPrice[]"].Split(',');
            string[] arrDiscount = collection["TxtDiscount[]"].Split(',');
            string[] arrTotal = collection["txtTotal[]"].Split(',');
            string[] arrNetAmount = collection["txtNetAmount[]"].Split(',');
            for (int i = 0; i < arrItemId.Length; i++)
            {
                dtGRNOrderDetail.Rows.Add(

                    Convert.ToInt32(arrItemId[i].ToString()),
                    Convert.ToDouble(arrQty[i].ToString()),
                    Convert.ToDouble(arrPrice[i].ToString()),
                    Convert.ToDouble(arrDiscount[i].ToString()), 1,
                    Convert.ToDouble(arrTotal[i].ToString()),
                    Convert.ToDouble(arrNetAmount[i].ToString())

                    );
            }
            GRNOrderBL objGRNOrderBL = new GRNOrderBL();
            objGRNOrderBL.SaveGRNOrderDetail(GRNOrderBO, dtGRNOrderDetail);
            return View();
        }
        public ActionResult PrintGRNOrderDetails(string id)
        {
            GRNOrderBO objGRNOrderBO = new GRNOrderBO();
            objGRNOrderBO.Id = Convert.ToInt32(id);
            GRNOrderBL objGRNOrderBL = new GRNOrderBL();
            DataSet dsGRNOrder = objGRNOrderBL.PrintGRNOrderDetails(objGRNOrderBO);
            ViewData["dsGRNOrder"] = dsGRNOrder;
            return View();
        }
    }
}