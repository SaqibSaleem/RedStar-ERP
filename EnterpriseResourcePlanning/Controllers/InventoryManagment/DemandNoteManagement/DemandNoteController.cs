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


namespace EnterpriseResourcePlanning.Controllers.InventoryManagment.DemandNoteManagement
{
    public class DemandNoteController : Controller
    {
        // GET: DemandNote
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10104;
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
        public ActionResult LoadDemandNote()
        {
            DemandNoteBL DemandNoteBL = new DemandNoteBL();
            return Json(DemandNoteBL.LoadDemandNote(), JsonRequestBehavior.AllowGet);
        }
        public ActionResult AddNewDemandNote()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10104;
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

            DemandNoteBL DemandNoteBL = new DemandNoteBL();
            DataSet dt = DemandNoteBL.LoadDemandNoteLookup();
            ViewData["DemandNoteLookUp"] = dt;

            return View();
        }
        public ActionResult SaveDemandNoteDetail(FormCollection collection)
        {
            DemandNoteBO DemandNoteBO = new DemandNoteBO();
            DemandNoteBO.OrderDate = Convert.ToDateTime(collection["OrderDate"]); //1
            DemandNoteBO.VendorId = Convert.ToInt32(collection["VendorId"]); //2
            DemandNoteBO.VendorName = collection["VendorName"]; //3
            DemandNoteBO.BillNo = collection["BillNo"]; //4
            DemandNoteBO.DiscountId = Convert.ToInt32(collection["DiscountId"]);
            DemandNoteBO.DiscountType = "";// collection["DiscountType"];
            DemandNoteBO.DiscountValue = Convert.ToDecimal(collection["DiscountValue"]);
            DemandNoteBO.OrderTotal = Convert.ToDecimal(collection["txtDiscountTotal"]);
            DemandNoteBO.DiscountTotal = Convert.ToDecimal(collection["TxtdDiscount"]);
            DemandNoteBO.SalesTax = Convert.ToDecimal(collection["txtTaxValue"]);
            DemandNoteBO.FurtherTax = Convert.ToDecimal(collection["txtFurtherTax"]);
            DemandNoteBO.NetAmount = Convert.ToDecimal(collection["txtNetAmount"]);
            DemandNoteBO.YearNo = Convert.ToInt32(collection["YearNo"]);
            DemandNoteBO.MonthNo = Convert.ToInt32(collection["MonthNo"]);
            DemandNoteBO.FinancialYearId = 1;
            DemandNoteBO.FinanicialYearNo = Convert.ToInt32(collection["YearNo"]);
            DemandNoteBO.ReferenceNo = collection["ReferenceNo"];
            DemandNoteBO.Note = collection["Note"];
            DemandNoteBO.ModeOfPayment = collection["ModeOfPayment"];
            DemandNoteBO.JobNo = collection["JobNo"];
            if (collection["Status"] == null)
            {
                DemandNoteBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                DemandNoteBO.Status = 1;
            }
            DemandNoteBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            DemandNoteBO.CreatedDate = System.DateTime.Now;
            DemandNoteBL DemandNoteBL = new DemandNoteBL();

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
            DemandNoteBL objDemandNoteBL = new DemandNoteBL();
            objDemandNoteBL.SaveDemandNoteDetail(DemandNoteBO, dtPurchaseOrderDetail);
            return RedirectToAction("Index", "DemandNote");//View("~/Employee");
        }
        public ActionResult PrintDemandNoteDetails(string id)
        {
            DemandNoteBO objDemandNoteBO = new DemandNoteBO();
            objDemandNoteBO.Id = Convert.ToInt32(id);
            DemandNoteBL objDemandNoteBL = new DemandNoteBL();
            DataSet dsr = objDemandNoteBL.PrintDemandNoteDetails(objDemandNoteBO);
            ViewData["DemandNote"] = dsr;
            return View();
        }
    }
}