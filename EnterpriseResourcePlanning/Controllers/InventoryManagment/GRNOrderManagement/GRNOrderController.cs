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
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "GRNOrder";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10088;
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
        public ActionResult LoadGRNOrder()
        {
            GRNOrderBL objGRNOrderBL = new GRNOrderBL();
            return Json(objGRNOrderBL.LoadGRNOrder(), JsonRequestBehavior.AllowGet);
        }
        public ActionResult AddNewGRNOrder(string id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10088;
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
            GRNOrderBL objGRNOrderBL = new GRNOrderBL();
            DataSet dsGRNOrder = objGRNOrderBL.LoadGRNOrderLookup();
            ViewData["GRNOrderInfo"] = dsGRNOrder;
            ViewData["OStatus"] = id;
            return View();
        }
        public ActionResult EditGRNOrder(string id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10088;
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
            GRNOrderBO objGRNOrderBO = new GRNOrderBO();
            objGRNOrderBO.Id = Convert.ToInt32(id);
            // GRN Order LookUp
            GRNOrderBL objGRNOrderBL = new GRNOrderBL();
            DataSet dsGRNOrder = objGRNOrderBL.LoadGRNOrderLookupForEdit(objGRNOrderBO);
            ViewData["GRNOrderInfo"] = dsGRNOrder;
            return View();
        }
        public ActionResult SaveGRNOrderDetail(FormCollection collection)
        {
            GRNOrderBO GRNOrderBO = new GRNOrderBO();
            GRNOrderBO.OrderDate = Convert.ToDateTime(collection["OrderDate"]); //1
            GRNOrderBO.OrderStatus =Convert.ToInt32(collection["OStatus"]);

            if (GRNOrderBO.OrderStatus == 1)
            {
                if (collection["VendorId"] == null)
                {
                    GRNOrderBO.VendorId = 0;
                    GRNOrderBO.VendorName = "";
                    GRNOrderBO.CustomerId = 0; //2
                    GRNOrderBO.CustomerName = "N/A"; //3
                }
                else
                {
                    GRNOrderBO.VendorId = Convert.ToInt32(collection["VendorId"]); //2
                    GRNOrderBO.VendorName = collection["VendorName"]; //3
                    GRNOrderBO.CustomerId = 0; //2
                    GRNOrderBO.CustomerName = "N/A"; //3
                }
            }
            else if (GRNOrderBO.OrderStatus == 2)
            {
                if (collection["CustomerId"] == null)
                {
                    GRNOrderBO.VendorId = 0;
                    GRNOrderBO.VendorName = "";
                    GRNOrderBO.CustomerId = 0; //2
                    GRNOrderBO.CustomerName = "N/A"; //3
                }
                else
                {
                    GRNOrderBO.VendorId = Convert.ToInt32(collection["CustomerId"]); //2
                    GRNOrderBO.VendorName = collection["CustomerName"]; //3
                    GRNOrderBO.CustomerId = Convert.ToInt32(collection["CustomerId"]); //2
                    GRNOrderBO.CustomerName = collection["CustomerName"]; //3

                }
            }
            GRNOrderBO.PurchaseOrderNo = collection["PurchaseOrderNo"]; //3
            if (collection["PurchaseOrderId"] == null|| collection["PurchaseOrderId"]=="")
            {
                GRNOrderBO.PurchaseOrderId = 0;
            }
            else
            {
                GRNOrderBO.PurchaseOrderId = Convert.ToInt32(collection["PurchaseOrderId"]); //2
            }
              
            GRNOrderBO.BillNo = collection["BillNo"]; //4
            GRNOrderBO.YearNo = Convert.ToDateTime(collection["OrderDate"]).Year;
            GRNOrderBO.MonthNo = Convert.ToDateTime(collection["OrderDate"]).Month;
            GRNOrderBO.FinancialYearId = 1;
            GRNOrderBO.FinanicialYearNo = 2021;
            if (collection["DemandNoteId"] == null || collection["DemandNoteId"]=="")
            {
                GRNOrderBO.DemandNoteNo = "";
                GRNOrderBO.DemandNoteId = 0;
            }
            else
            { 
            GRNOrderBO.DemandNoteNo = collection["DemandNoteNo"];
            GRNOrderBO.DemandNoteId = Convert.ToInt32(collection["DemandNoteId"]);
            }


            if (collection["cmbWareHouse"] == null || collection["cmbWareHouse"] == "")
            {
                GRNOrderBO.WareHouseName = "";
                GRNOrderBO.WareHoueId = 0;
            }
            else
            {
                GRNOrderBO.WareHouseName = collection["Warehouse"];
                GRNOrderBO.WareHoueId = Convert.ToInt32(collection["cmbWareHouse"]);
            }

            GRNOrderBO.Note = collection["Note"];
            GRNOrderBO.ModeOfPayment = collection["ModeOfPayment"];
            GRNOrderBO.ReferenceNo = collection["ReferenceNo"];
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
            GRNOrderBO.IsReturn = Convert.ToInt32(collection["IsReturn"]);
            GRNOrderBL GRNOrderBL = new GRNOrderBL();

            DataTable dtGRNOrderDetail = new DataTable();
            dtGRNOrderDetail.Columns.Add("ItemId", typeof(int));
            dtGRNOrderDetail.Columns.Add("Quantity", typeof(double));
            dtGRNOrderDetail.Columns.Add("Price", typeof(double));
            dtGRNOrderDetail.Columns.Add("TotalPrice", typeof(double));
            dtGRNOrderDetail.Columns.Add("Discount", typeof(double));
            dtGRNOrderDetail.Columns.Add("TotalAmount", typeof(int));
            dtGRNOrderDetail.Columns.Add("NetAmount", typeof(int));
            dtGRNOrderDetail.Columns.Add("TaxRate", typeof(double));
            dtGRNOrderDetail.Columns.Add("TaxValue", typeof(double));
            if (collection["txtdItemId[]"] != null)
            {
                string[] arrItemId = collection["txtdItemId[]"].Split(',');

                string[] arrQty = collection["txtdQty[]"].Split(',');
                string[] arrPrice = collection["txtItemPrice[]"].Split(',');
                string[] arrDiscount = collection["TxtDiscount[]"].Split(',');
                string[] arrTotal = collection["txtTotal[]"].Split(',');
                string[] arrNetAmount = collection["txtNetAmount[]"].Split(',');
                string[] arrTaxRate =collection["txtTaxRate[]"].Split(',');
                string[] arrTaxValue = collection["txtTaxValue[]"].Split(',');
                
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
                    double dDetailDiscount = 0;
                    if(arrDiscount[i].ToString()=="")
                    {
                        dDetailDiscount = 0;
                        
                    }
                    else
                    {
                        dDetailDiscount = Convert.ToDouble(arrDiscount[i].ToString());
                    }
                    double dQty = Convert.ToDouble(arrQty[i].ToString());
                    if (GRNOrderBO.IsReturn == 1)
                    {
                        dQty = dQty * -1;
                    }
                    dtGRNOrderDetail.Rows.Add(
                      
                        Convert.ToInt32(arrItemId[i].ToString()),
                      dQty,
                        Convert.ToDouble(arrPrice[i].ToString()),
                          Convert.ToDouble(arrTotal[i].ToString()),
                       dDetailDiscount, Convert.ToDouble(arrTotal[i].ToString()),
                         Convert.ToDouble(arrNetAmount[i].ToString()),
                         Convert.ToDouble(arrTaxRate[i].ToString()),
                         Convert.ToDouble(arrTaxValue[i].ToString())

                        );
                }
            }

            DataTable dtGrnExpenseDetail = new DataTable();
            dtGrnExpenseDetail.Columns.Add("ExpenseId", typeof(int));
            dtGrnExpenseDetail.Columns.Add("ExpenseName", typeof(string));
            dtGrnExpenseDetail.Columns.Add("Amount", typeof(double));
            if (collection["trtxtdExpenseId[]"] != null)
            {
                string[] arrExpenseId = collection["trtxtdExpenseId[]"].Split(',');
                string[] arrExpenseName = collection["trtxtExpenseName[]"].Split(',');
                string[] arrExpenseAmount = collection["trtxtExpenseAmount[]"].Split(',');
                for (int i = 0; i < arrExpenseId.Length; i++)
                {
                    dtGrnExpenseDetail.Rows.Add(Convert.ToInt32(arrExpenseId[i].ToString()),
                        arrExpenseName[i].ToString(),
                        Convert.ToDouble(arrExpenseAmount[i].ToString()));
                }
            }
            GRNOrderBL objGRNOrderBL = new GRNOrderBL();
            objGRNOrderBL.SaveGRNOrderDetail(GRNOrderBO, dtGRNOrderDetail, dtGrnExpenseDetail);
            return RedirectToAction("Index", "GRNOrder");
        }
        public ActionResult UpdateGRNOrderDetail(FormCollection collection)
        {
            GRNOrderBO GRNOrderBO = new GRNOrderBO();
            GRNOrderBO.Id= Convert.ToInt32(collection["hdOrderId"]);
            GRNOrderBO.OrderDate = Convert.ToDateTime(collection["OrderDate"]); //1
            if (collection["VendorId"] == null)
            {
                GRNOrderBO.VendorId = 0;
                GRNOrderBO.VendorName = "";
            }
            else
            {
                GRNOrderBO.VendorId = Convert.ToInt32(collection["VendorId"]); //2
                GRNOrderBO.VendorName = collection["VendorName"]; //3
            }
            GRNOrderBO.PurchaseOrderNo = collection["PurchaseOrderNo"]; //3
            if (collection["PurchaseOrderId"] == null || collection["PurchaseOrderId"] == "")
            {
                GRNOrderBO.PurchaseOrderId = 0;
            }
            else
            {
                GRNOrderBO.PurchaseOrderId = Convert.ToInt32(collection["PurchaseOrderId"]); //2
            }

            GRNOrderBO.BillNo = collection["BillNo"]; //4
            GRNOrderBO.YearNo = Convert.ToDateTime(collection["OrderDate"]).Year;
            GRNOrderBO.MonthNo = Convert.ToDateTime(collection["OrderDate"]).Month;
            GRNOrderBO.FinancialYearId = 1;
            GRNOrderBO.FinanicialYearNo = 2021;
            if (collection["DemandNoteId"] == null || collection["DemandNoteId"] == "")
            {
                GRNOrderBO.DemandNoteNo = "";
                GRNOrderBO.DemandNoteId = 0;
            }
            else
            {
                GRNOrderBO.DemandNoteNo = collection["DemandNoteNo"];
                GRNOrderBO.DemandNoteId = Convert.ToInt32(collection["DemandNoteId"]);
            }


            if (collection["cmbWareHouse"] == null || collection["cmbWareHouse"] == "")
            {
                GRNOrderBO.WareHouseName = "";
                GRNOrderBO.WareHoueId = 0;
            }
            else
            {
                GRNOrderBO.WareHouseName = collection["Warehouse"];
                GRNOrderBO.WareHoueId = Convert.ToInt32(collection["cmbWareHouse"]);
            }

            GRNOrderBO.Note = collection["Note"];
            GRNOrderBO.ModeOfPayment = collection["ModeOfPayment"];
            GRNOrderBO.ReferenceNo = collection["ReferenceNo"];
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
            dtGRNOrderDetail.Columns.Add("GRNDetailId", typeof(int));
            dtGRNOrderDetail.Columns.Add("ItemId", typeof(int));
            dtGRNOrderDetail.Columns.Add("Quantity", typeof(double));
            dtGRNOrderDetail.Columns.Add("Price", typeof(double));
            dtGRNOrderDetail.Columns.Add("TotalPrice", typeof(double));
            dtGRNOrderDetail.Columns.Add("Discount", typeof(double));
            dtGRNOrderDetail.Columns.Add("TotalAmount", typeof(int));
            dtGRNOrderDetail.Columns.Add("NetAmount", typeof(int));
            if (collection["txtdItemId[]"] != null)
            {
                string[] arrGRNDetailId = collection["hdDetailId[]"].Split(',');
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
                    double dDetailDiscount = 0;
                    if (arrDiscount[i].ToString() == "")
                    {
                        dDetailDiscount = 0;

                    }
                    else
                    {
                        dDetailDiscount = Convert.ToDouble(arrDiscount[i].ToString());
                    }
                    dtGRNOrderDetail.Rows.Add(
                          Convert.ToInt32(arrGRNDetailId[i].ToString()),
                        Convert.ToInt32(arrItemId[i].ToString()),
                        Convert.ToDouble(arrQty[i].ToString()),
                        Convert.ToDouble(arrPrice[i].ToString()),
                       dDetailDiscount, 1,
                        Convert.ToDouble(arrTotal[i].ToString()),
                        Convert.ToDouble(arrNetAmount[i].ToString())

                        );
                }
            }
            GRNOrderBL objGRNOrderBL = new GRNOrderBL();
            objGRNOrderBL.UpdateGRNOrderDetail(GRNOrderBO, dtGRNOrderDetail);
            return RedirectToAction("Index", "GRNOrder");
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
        [HttpGet]
        public ActionResult DeleteGRNOrder(string id)
        {
            GRNOrderBO GrnOrderBo = new GRNOrderBO();
            GrnOrderBo.Id = Convert.ToInt32(id);

            GRNOrderBL PurchaseOrderBL = new GRNOrderBL();
            return Json(PurchaseOrderBL.DeleteGRNOrder(GrnOrderBo), JsonRequestBehavior.AllowGet);
        }
        public ActionResult ReturnGRNOrder()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10088;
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
            GRNOrderBL objGRNOrderBL = new GRNOrderBL();
            DataSet dsGRNOrder = objGRNOrderBL.LoadGRNOrderLookup();
            ViewData["GRNOrderInfo"] = dsGRNOrder;
            return View();
        }
    }
}