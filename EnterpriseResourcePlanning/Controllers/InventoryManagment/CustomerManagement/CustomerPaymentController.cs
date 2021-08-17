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


namespace EnterpriseResourcePlanning.Controllers.InventoryManagment.CustomerManagement
{
    public class CustomerPaymentController : Controller
    {
        // GET: CustomerPayment
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10118;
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

            CustomerPaymentBL objCustomerPaymentBL = new CustomerPaymentBL();

            return View(objCustomerPaymentBL.LoadCustomerPaymentLookup().ToList());
        }
        [HttpGet]
        public ActionResult LoadCustomerPayment()
        {
            CustomerPaymentBL CustomerPaymentBL = new CustomerPaymentBL();
            return Json(CustomerPaymentBL.LoadCustomerPayment(), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveCustomerPayment(FormCollection collection)
        {
            CustomerPaymentBO CustomerPaymentBO = new CustomerPaymentBO();
            CustomerPaymentBO.Amount = Convert.ToDouble(collection["Amount"]);
            if (collection["Status"] == null)
            {
                CustomerPaymentBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                CustomerPaymentBO.Status = 1;
            }
            if (collection["ChkDate"].ToString() == null || collection["ChkDate"].ToString() == "" )
            {
                CustomerPaymentBO.ChkDate = System.DateTime.Now;
            }
            else
            {
                CustomerPaymentBO.ChkDate = Convert.ToDateTime(collection["ChkDate"]);
            }
            if (collection["ChkCashDate"].ToString() == null || collection["ChkCashDate"].ToString() == "")
            {
                CustomerPaymentBO.ChkCashDate = System.DateTime.Now;
            }
            else
            {
                CustomerPaymentBO.ChkCashDate = Convert.ToDateTime(collection["ChkCashDate"]);
            }
            if (collection["PaymentDate"].ToString() == null || collection["PaymentDate"].ToString() == "")
            {
                CustomerPaymentBO.PaymentDate = System.DateTime.Now;
            }
            else
            {
                CustomerPaymentBO.PaymentDate = Convert.ToDateTime(collection["PaymentDate"]);
            }
            if (collection["CustomerInvoiceId"] == null || collection["CustomerInvoiceId"] == "")
            {
                CustomerPaymentBO.CustomerInvoiceId = -1;
            }
            else
            {
                CustomerPaymentBO.CustomerInvoiceId = Convert.ToInt32(collection["CustomerInvoiceId"]);
            }
            CustomerPaymentBO.CustomerInvoiceNo = collection["CustomerInvoiceNo"];
            CustomerPaymentBO.CustomerId = Convert.ToInt32(collection["CustomerId"]);
            CustomerPaymentBO.CustomerName = collection["CustomerName"];
            CustomerPaymentBO.PaymentTypeId = Convert.ToInt32(collection["PaymentTypeId"]);
            CustomerPaymentBO.PaymentTypeName = collection["PaymentTypeName"];
            CustomerPaymentBO.BankId = Convert.ToInt32(collection["BankId"]);
            CustomerPaymentBO.BankName = collection["BankName"];
            CustomerPaymentBO.BankBranch = collection["BankBranch"];
            CustomerPaymentBO.PaymentNote = collection["PaymentNote"];
            CustomerPaymentBO.ChkNo = collection["ChkNo"];
            CustomerPaymentBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            CustomerPaymentBO.CreatedDate = System.DateTime.Now;
            CustomerPaymentBL CustomerPaymentBL = new CustomerPaymentBL();
            return Json(CustomerPaymentBL.SaveCustomerPayment(CustomerPaymentBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadCustomerPaymentById(string id)
        {
            CustomerPaymentBO CustomerPaymentBO = new CustomerPaymentBO();
            CustomerPaymentBO.Id = Convert.ToInt32(id);

            CustomerPaymentBL CustomerPaymentBL = new CustomerPaymentBL();
            return Json(CustomerPaymentBL.LoadCustomerPaymentById(CustomerPaymentBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteCustomerPayment(string id)
        {
            CustomerPaymentBO CustomerPaymentBO = new CustomerPaymentBO();
            CustomerPaymentBO.Id = Convert.ToInt32(id);

            CustomerPaymentBL CustomerPaymentBL = new CustomerPaymentBL();
            return Json(CustomerPaymentBL.DeleteCustomerPayment(CustomerPaymentBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateCustomerPayment(FormCollection collection)
        {
            CustomerPaymentBO CustomerPaymentBO = new CustomerPaymentBO();
            CustomerPaymentBO.Id = Convert.ToInt32(collection["hdId"]);
            CustomerPaymentBO.Amount = Convert.ToDouble(collection["Amount"]);
            if (collection["Status"] == null)
            {
                CustomerPaymentBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                CustomerPaymentBO.Status = 1;
            }
            if (collection["ChkDate"].ToString() == null || collection["ChkDate"].ToString() == "")
            {
                CustomerPaymentBO.ChkDate = System.DateTime.Now;
            }
            else
            {
                CustomerPaymentBO.ChkDate = Convert.ToDateTime(collection["ChkDate"]);
            }
            if (collection["ChkCashDate"].ToString() == null || collection["ChkCashDate"].ToString() == "")
            {
                CustomerPaymentBO.ChkCashDate = System.DateTime.Now;
            }
            else
            {
                CustomerPaymentBO.ChkCashDate = Convert.ToDateTime(collection["ChkCashDate"]);
            }
            if (collection["PaymentDate"].ToString() == null || collection["PaymentDate"].ToString() == "")
            {
                CustomerPaymentBO.PaymentDate = System.DateTime.Now;
            }
            else
            {
                CustomerPaymentBO.PaymentDate = Convert.ToDateTime(collection["PaymentDate"]);
            }

            CustomerPaymentBO.CustomerInvoiceId = Convert.ToInt32(collection["CustomerInvoiceId"]);
            CustomerPaymentBO.CustomerInvoiceNo = collection["CustomerInvoiceNo"];
            CustomerPaymentBO.CustomerId = Convert.ToInt32(collection["CustomerId"]);
            CustomerPaymentBO.CustomerName = collection["CustomerName"];
            CustomerPaymentBO.PaymentTypeId = Convert.ToInt32(collection["PaymentTypeId"]);
            CustomerPaymentBO.PaymentTypeName = collection["PaymentTypeName"];
            CustomerPaymentBO.BankId = Convert.ToInt32(collection["BankId"]);
            CustomerPaymentBO.BankName = collection["BankName"];
            CustomerPaymentBO.BankBranch = collection["BankBranch"];
            CustomerPaymentBO.PaymentNote = collection["PaymentNote"];
            CustomerPaymentBO.ChkNo = collection["ChkNo"];
            CustomerPaymentBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            CustomerPaymentBO.ModifiedDate = System.DateTime.Now;

            CustomerPaymentBL CustomerPaymentBL = new CustomerPaymentBL();
            return Json(CustomerPaymentBL.UpdateCustomerPayment(CustomerPaymentBO), JsonRequestBehavior.AllowGet);
        }
        public ActionResult LoadCustomerPaymentPrint(string id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            CustomerPaymentBO objCustomerPaymentBO = new CustomerPaymentBO();
            objCustomerPaymentBO.Id = Convert.ToInt32(id);

             CustomerPaymentBL objCustomerPaymentBL = new CustomerPaymentBL();

            return View(objCustomerPaymentBL.LoadCustomerPaymentPrint(objCustomerPaymentBO).ToList());
        }
    }
}