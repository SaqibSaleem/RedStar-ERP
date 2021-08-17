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
    public class CustomerController : Controller
    {
        // GET: Customer
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10092;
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

            CustomerBL objCustomerBL = new CustomerBL();
            DataSet ds = objCustomerBL.LoadActiveCustomer();
            ViewData["Customer"] = ds;
            return View();
        }
        [HttpGet]
        public ActionResult LoadCustomer()
        {
            CustomerBL CustomerBL = new CustomerBL();
            return Json(CustomerBL.LoadCustomer(), JsonRequestBehavior.AllowGet);
        }
        public ActionResult AddCustomer()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10092;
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

            CustomerBL objCustomerBL = new CustomerBL();
            DataSet ds = objCustomerBL.LoadActiveCustomer();
            ViewData["Customer"] = ds;
            return View();
        }
        [HttpPost]
        public ActionResult SaveCustomer(FormCollection collection)
        {
            CustomerBO CustomerBO = new CustomerBO();
            if (collection["OpeningBalance"] == "")
            {
                CustomerBO.OpeningBalance = 0;
            }
            else
            {
                CustomerBO.OpeningBalance = Convert.ToDouble(collection["OpeningBalance"]);
            }
            if (collection["Status"] == null)
            {
                CustomerBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                CustomerBO.Status = 1;
            }
            CustomerBO.CustomerTypeId = Convert.ToInt32(collection["CustomerTypeId"]);
            CustomerBO.CustomerTypeName = collection["CustomerTypeName"];
            CustomerBO.KeyAccountManagerId = Convert.ToInt32(collection["KeyAccountManagerId"]);
            CustomerBO.KeyAccountManagerName = collection["KeyAccountManagerName"];
            CustomerBO.CustomerCode = collection["CustomerCode"];
            CustomerBO.ContactPerson = collection["ContactPerson"];
            CustomerBO.CustomerName = collection["CustomerName"];
            CustomerBO.MobileNo = collection["MobileNo"];
            CustomerBO.PhoneNo = collection["PhoneNo"];
            CustomerBO.EmailAddress = collection["EmailAddress"];
            CustomerBO.TempAddress = collection["TempAddress"];
            CustomerBO.PermanentAddress = collection["PermanentAddress"];
            CustomerBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            CustomerBO.CreatedDate = System.DateTime.Now;
            if (collection["DiscountValue"] == "")
            {
                CustomerBO.DiscountValue = 0;
            }
            else
            {

                CustomerBO.DiscountValue = Convert.ToDouble(collection["DiscountValue"]);
            }
            if (collection["CreditLimit"] == "")
            {
                CustomerBO.CreditLimit = 0;
            }
            else
            {
                CustomerBO.CreditLimit = Convert.ToDouble(collection["CreditLimit"]);
            }
            if (collection["chkTaxStatus"] == null)
            {
                CustomerBO.TaxStaus = 0;
            }
            else
            {
                CustomerBO.TaxStaus = 1;
            }
            CustomerBO.ChartOfAccountId = Convert.ToInt32(collection["ChartOfAccountId"]);
            DataTable dtCustomerDiscount = new DataTable();
            dtCustomerDiscount.Columns.Add("CategoryId", typeof(int));
            dtCustomerDiscount.Columns.Add("Discount", typeof(int));

            string[] arrCategoryId = collection["txtCategoryId[]"].Split(',');
            string[] arrDiscount = collection["txtDiscount[]"].Split(',');
           
            for (int i = 0; i < arrCategoryId.Length; i++)
            {
                int dDiscount = 0;
                if (arrDiscount[i] == "")
                {
                    dDiscount = 0;
                }
                else
                {
                    dDiscount = Convert.ToInt32(arrDiscount[i]);
                }
               
                dtCustomerDiscount.Rows.Add(

                    Convert.ToInt32(arrCategoryId[i].ToString()),
                    Convert.ToDouble(arrDiscount[i].ToString())

                    );
            }
            CustomerBL CustomerBL = new CustomerBL();
            CustomerBL.SaveCustomer(CustomerBO,dtCustomerDiscount);
            return RedirectToAction("Index", "Customer");
        }
        [HttpGet]
        public ActionResult LoadCustomerById(string id)
        {
            CustomerBO CustomerBO = new CustomerBO();
            CustomerBO.Id = Convert.ToInt32(id);

            CustomerBL CustomerBL = new CustomerBL();
            return Json(CustomerBL.LoadCustomerById(CustomerBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteCustomer(string id)
        {
            CustomerBO CustomerBO = new CustomerBO();
            CustomerBO.Id = Convert.ToInt32(id);

            CustomerBL CustomerBL = new CustomerBL();
            return Json(CustomerBL.DeleteCustomer(CustomerBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateCustomer(FormCollection collection)
        {
            CustomerBO CustomerBO = new CustomerBO();
            CustomerBO.Id = Convert.ToInt32(collection["hdOrderId"]);
            CustomerBO.OpeningBalance = Convert.ToDouble(collection["OpeningBalance"]);
            if (collection["Status"] == null)
            {
                CustomerBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                CustomerBO.Status = 1;
            }
            CustomerBO.CustomerTypeId = Convert.ToInt32(collection["CustomerTypeId"]);
            CustomerBO.CustomerTypeName = collection["CustomerTypeName"];
            CustomerBO.KeyAccountManagerId = Convert.ToInt32(collection["KeyAccountManagerId"]);
            CustomerBO.KeyAccountManagerName = collection["KeyAccountManagerName"];
            CustomerBO.CustomerCode = collection["CustomerCode"];
            CustomerBO.ContactPerson = collection["ContactPerson"];
            CustomerBO.CustomerName = collection["CustomerName"];
            CustomerBO.MobileNo = collection["MobileNo"];
            CustomerBO.PhoneNo = collection["PhoneNo"];
            CustomerBO.EmailAddress = collection["EmailAddress"];
            CustomerBO.TempAddress = collection["TempAddress"];
            CustomerBO.PermanentAddress = collection["PermanentAddress"];
            CustomerBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            CustomerBO.ModifiedDate = System.DateTime.Now;
            CustomerBO.DiscountValue = Convert.ToDouble(collection["DiscountValue"]);
            CustomerBO.CreditLimit = Convert.ToDouble(collection["CreditLimit"]);
            if (collection["chkTaxStatus"] == null)
            {
                CustomerBO.TaxStaus = 0;
            }
            else
            {
                CustomerBO.TaxStaus = 1;
            }
            CustomerBO.ChartOfAccountId = Convert.ToInt32(collection["cmbChartOfAccount"]);
            
            DataTable dtCustomerDiscount = new DataTable();
            dtCustomerDiscount.Columns.Add("Id", typeof(int));
            dtCustomerDiscount.Columns.Add("CategoryId", typeof(int));
            dtCustomerDiscount.Columns.Add("Discount", typeof(int));
          

            string[] arrCategoryId = collection["txtCategoryId[]"].Split(',');
            string[] arrDiscount = collection["txtDiscount[]"].Split(',');
            string[] arrId = collection["hdDetailId[]"].Split(',');

            for (int i = 0; i < arrCategoryId.Length; i++)
            {
                double dDiscount = 0;
                if (arrDiscount[i] == "")
                {
                    dDiscount = 0;
                }
                else
                {
                    dDiscount = Convert.ToDouble(arrDiscount[i]);
                }

                dtCustomerDiscount.Rows.Add(
                       Convert.ToDouble(arrId[i].ToString()),
                    Convert.ToInt32(arrCategoryId[i].ToString()),
                    Convert.ToDouble(arrDiscount[i].ToString()));
            }
            CustomerBL CustomerBL = new CustomerBL();
            CustomerBL.UpdateCustomer(CustomerBO, dtCustomerDiscount);
            return RedirectToAction("Index", "Customer");
        }
        public ActionResult LoadCustomerByType(CustomerBO pObjCustomerBO)
        {
            CustomerBL CustomerBL = new CustomerBL();
            return Json(CustomerBL.LoadCustomersByTypeForStore(pObjCustomerBO), JsonRequestBehavior.AllowGet);
        }
        public ActionResult CustomerLedgar()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10119;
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
        public ActionResult CustomerLedgarReport(FormCollection collection)
        {
            CustomerLedgerEntries objCustomerLedgerEntries = new CustomerLedgerEntries();
            objCustomerLedgerEntries.MonthNo = Convert.ToInt32(collection["MonthNo"]);
            objCustomerLedgerEntries.YearNo = Convert.ToInt32(collection["YearNo"]);
            if (collection["chkAllCustomer"] != null)
            {
                if (collection["chkAllCustomer"].ToString() == "on")
                {
                    Session["YearNo"] = objCustomerLedgerEntries.YearNo;
                    Session["MonthNo"] = objCustomerLedgerEntries.MonthNo;
                    if(collection["cmbAccountManager"]==null || collection["cmbAccountManager"]=="")
                    {
                        Session["AcocuntMgrId"] = 0;
                    }
                    else
                    {
                        Session["AcocuntMgrId"] = Convert.ToInt32(collection["cmbAccountManager"]);
                    }
                    
                    return RedirectToAction("AllCustomerLedgarReport", new { MonthNo = objCustomerLedgerEntries.MonthNo, YearNo = objCustomerLedgerEntries.YearNo });
                }
            }
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10119;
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

          
            objCustomerLedgerEntries.CustomerId = Convert.ToInt32(collection["CustomerId"]);
            
            CustomerPaymentBL objCustomerPaymentBL = new CustomerPaymentBL();
            return View(objCustomerPaymentBL.GetCustomerLedger(objCustomerLedgerEntries));
            // CustomerInvoices


        }
        public ActionResult EditCustomer(string id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10092;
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

            CustomerBO objCustomerBO = new CustomerBO();
            objCustomerBO.Id = Convert.ToInt32(id);
            CustomerBL objCustomerBL = new CustomerBL();
            DataSet ds = objCustomerBL.LoadCustomerForEdit(objCustomerBO);
            ViewData["Customer"] = ds;
            return View();
        }
        public ActionResult CustomerCashRegister()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10126;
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
        public ActionResult DeleteCustomerDiscountCategory(string id)
        {
            CustomerBO CustomerBO = new CustomerBO();
            CustomerBO.Id = Convert.ToInt32(id);

            CustomerBL CustomerBL = new CustomerBL();
            return Json(CustomerBL.DeleteCustomerDiscountCategory(CustomerBO), JsonRequestBehavior.AllowGet);
        }
        public ActionResult AllCustomerLedgarReport(int MonthNo,int YearNo)
        {
            CustomerLedgerEntries objCustomerLedgerEntries = new CustomerLedgerEntries();
         
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10119;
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

            
            objCustomerLedgerEntries.MonthNo = Convert.ToInt32(Session["MonthNo"]);
            objCustomerLedgerEntries.YearNo = Convert.ToInt32(Session["YearNo"]);
            CustomerPaymentBL objCustomerPaymentBL = new CustomerPaymentBL();
            return View(objCustomerPaymentBL.LoadAllCustomerLedgerPrint(objCustomerLedgerEntries,Convert.ToInt32(Session["AcocuntMgrId"])));
            // CustomerInvoices


        }
        public ActionResult LoadCustomerByCode(string id)
        {
            CustomerBO objCustomerBO = new CustomerBO();
            objCustomerBO.CustomerCode = id;
            CustomerBL CustomerBL = new CustomerBL();
            return Json(CustomerBL.LoadCustomerByCode(objCustomerBO), JsonRequestBehavior.AllowGet);
        }
    }
}