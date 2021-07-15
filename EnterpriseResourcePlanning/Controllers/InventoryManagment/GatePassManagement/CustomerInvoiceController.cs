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

namespace EnterpriseResourcePlanning.Controllers.InventoryManagment.GatePassManagement
{
    public class CustomerInvoiceController : Controller
    {
        // GET: CustomerInvoice
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10117;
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
        public ActionResult LoadCustomerInvoice()
        {
            CustomerInvoiceBL objCustomerInvoiceBL = new CustomerInvoiceBL();
            return Json(objCustomerInvoiceBL.LoadCustomerInvoice(), JsonRequestBehavior.AllowGet);
        }
        public ActionResult InvoiceDetails(string id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10117;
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
            CustomerInvoiceMaster objCustomerInvoiceMaster = new CustomerInvoiceMaster();
            objCustomerInvoiceMaster.Id = Convert.ToInt32(id);
            CustomerInvoiceBL objCustomerInvoiceBL = new CustomerInvoiceBL();
            return View(objCustomerInvoiceBL.GetCustomerInvoiceDetails(objCustomerInvoiceMaster).ToList());
        }
        [HttpPost]
        public ActionResult UpdateCustomerInvoice(FormCollection collection)
        {
            CustomerInvoiceMaster CustomerInvoiceMaster = new CustomerInvoiceMaster();
            CustomerInvoiceMaster.Id = Convert.ToInt32(collection["Id"]);
            CustomerInvoiceMaster.CustomerId= Convert.ToInt32(collection["CustomerId"]);
            CustomerInvoiceMaster.Status = Convert.ToInt32(collection["Status"]);
            CustomerInvoiceMaster.BookingDate = Convert.ToDateTime(collection["dteBookingDate"]);
            
            CustomerInvoiceMaster.DiscountValue = Convert.ToDouble(collection["txtDCalDiscount"]);
            CustomerInvoiceMaster.GrossAmount = Convert.ToDouble(collection["txtCalGrossTotal"]);
            //CustomerInvoiceMaster.NetAmount = CustomerInvoiceMaster.GrossAmount - CustomerInvoiceMaster.DiscountValue;// Convert.ToDouble(collection["txtNetAmount"]);
            DataTable dtCustomerInvDetail = new DataTable();
            dtCustomerInvDetail.Columns.Add("Id",typeof(Int64));
            dtCustomerInvDetail.Columns.Add("Price", typeof(double));
            dtCustomerInvDetail.Columns.Add("Quantity", typeof(double));
            dtCustomerInvDetail.Columns.Add("TotalAmount", typeof(double));
            dtCustomerInvDetail.Columns.Add("Discount", typeof(double));
            dtCustomerInvDetail.Columns.Add("NetAmount", typeof(double));

            string[] arrRecordId = collection["hdRecordId[]"].Split(',');
            string[] arrItemSalePrice = collection["hdItemSalePrice[]"].Split(',');
            string[] arrItemQuantity = collection["hdItemQty[]"].Split(',');
            string[] arrItemGrossAmount= collection["ItemGrossAmount[]"].Split(',');
            string[] arrItemDiscountAmount = collection["ItemDiscountAmount[]"].Split(',');
            string[] arrItemNetAmount = collection["hdNetAmount[]"].Split(',');

            for (int i = 0; i < arrRecordId.Length; i++)
            {
                dtCustomerInvDetail.Rows.Add(
                    Convert.ToInt64(arrRecordId[i]),
                    Convert.ToDouble(arrItemSalePrice[i]),
                    Convert.ToDouble(arrItemQuantity[i]),
                    Convert.ToDouble(arrItemGrossAmount[i]),
                    Convert.ToDouble(arrItemDiscountAmount[i]),
                    Convert.ToDouble(arrItemNetAmount[i]));
            }
            CustomerInvoiceBL CustomerInvoiceBL = new CustomerInvoiceBL();
            CustomerInvoiceBL.SaveCustomerInvoiceStatus(CustomerInvoiceMaster, dtCustomerInvDetail);
            return RedirectToAction("Index", "CustomerInvoice");

        }
        public ActionResult CustomerInvoicePrint(string id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            CustomerInvoiceMaster objCustomerInvoiceMaster = new CustomerInvoiceMaster();
            objCustomerInvoiceMaster.Id = Convert.ToInt32(id);
            CustomerInvoiceBL objCustomerInvoiceBL = new CustomerInvoiceBL();
            return View(objCustomerInvoiceBL.CustomerInvoicePrint(objCustomerInvoiceMaster).ToList());
        }

    }
}