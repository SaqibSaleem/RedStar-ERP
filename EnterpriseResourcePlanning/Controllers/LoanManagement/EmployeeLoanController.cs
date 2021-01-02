using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LoanBO;
using HrisBL;
using SecurityBL;
using SecurityBO;
using System.Data;
using LoanBL;
namespace EnterpriseResourcePlanning.Controllers.LoanManagement
{
    public class EmployeeLoanController : Controller
    {
        //GET: EmployeeLoan
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10081;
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
            EmployeeLoanBL objEmployeeLoanBL = new EmployeeLoanBL();
            DataTable deEmployeeLoan = objEmployeeLoanBL.LoadLoanApplication();
            ViewData["EmployeeLoan"] = deEmployeeLoan;
            return View();
        }

        [HttpPost]
        public ActionResult SaveEmployeeLoan(FormCollection collection)
        {
            EmployeeLoanBO objEmployeeLoanBO = new EmployeeLoanBO();

//            EmployeeLoanBO objEmployeeLoanBO = new EmployeeLoanBO();
            objEmployeeLoanBO.LoanTypeId = Convert.ToInt32(collection["LoanTypeId"]);
            objEmployeeLoanBO.LoanTypeName = collection["LoanTypeName"];
            objEmployeeLoanBO.LoanAmount = Convert.ToDouble(collection["LoanAmount"]);
            objEmployeeLoanBO.LoanBalance = Convert.ToDouble(collection["LoanBalance"]);
            objEmployeeLoanBO.LoanDate = Convert.ToDateTime(collection["LoanDate"]);
            objEmployeeLoanBO.EmployeeName = collection["txtEmployeeName"];
            objEmployeeLoanBO.EmployeeId =Convert.ToInt32(collection["cmbEmployee"]);
            if (collection["InstallmentAmount"]=="")
                {
                objEmployeeLoanBO.InstallmentAmount = 0;
            }
            else { 
            objEmployeeLoanBO.InstallmentAmount = Convert.ToDouble(collection["InstallmentAmount"]);
            }
            if(collection["MarkupRate"]=="")
            {
                objEmployeeLoanBO.MarkupRate = 0;
            }
            else
            {
                objEmployeeLoanBO.MarkupRate = Convert.ToDouble(collection["MarkupRate"]);
            }
            if (collection["MarkupAmount"] == "")
            {
                objEmployeeLoanBO.MarkupAmount = 0;
            }
            else {
                objEmployeeLoanBO.MarkupAmount = Convert.ToDouble(collection["MarkupAmount"]);
            }
            if (collection["MarkupBalance"] == "")
            {
                objEmployeeLoanBO.MarkupBalance = 0;
            }
            else {
                objEmployeeLoanBO.MarkupBalance = Convert.ToDouble(collection["MarkupBalance"]);
            }
            if (collection["MarkupInstallment"] == "")
            {
                objEmployeeLoanBO.MarkupInstallment = 0;
            }
            else
            {
                objEmployeeLoanBO.MarkupInstallment = Convert.ToDouble(collection["MarkupInstallment"]);
            }
            if(collection["CompanyContribution"]=="")
            {
                objEmployeeLoanBO.EmployeeContribution = 0;
            }
            else
            {
                objEmployeeLoanBO.EmployeeContribution = Convert.ToDouble(collection["CompanyContribution"]);
            }
            if(collection["CompanyContribution"]=="")
            {
                objEmployeeLoanBO.CompanyContribution = 0;
            }
            else
            {
                objEmployeeLoanBO.CompanyContribution = Convert.ToDouble(collection["CompanyContribution"]);
            }
            
            objEmployeeLoanBO.ZakatType = collection["ZakatType"];
            if (collection["ZakatDeduction"] == "")
            {
                objEmployeeLoanBO.ZakatDeduction = "No";
            }
            else
            {
                objEmployeeLoanBO.ZakatDeduction = collection["ZakatDeduction"];
            }
            
            if (collection["ZakatAmount"] == "")
            {
                objEmployeeLoanBO.ZakatAmount = 0;
            }
            else
            {
                objEmployeeLoanBO.ZakatAmount = Convert.ToDouble(collection["ZakatAmount"]);
            }
            
            if (collection["Status"] == null)
            {
                objEmployeeLoanBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                objEmployeeLoanBO.Status = 1;
            }
            objEmployeeLoanBO.ApplicationType = collection["ApplicationType"];
            if (collection["NoOfInstallment"] == "")
            {
                objEmployeeLoanBO.NoOfInstallment = 0;
            }
            else
            {
                objEmployeeLoanBO.NoOfInstallment = Convert.ToDouble(collection["NoOfInstallment"]);
            }
            if (collection["CashReciveAmt"] == "")
            {
                objEmployeeLoanBO.CashReciveAmt = 0;
            }
            else {
                objEmployeeLoanBO.CashReciveAmt = Convert.ToDouble(collection["CashReciveAmt"]);
            }
            if(collection["AmountRecivedTillDate"]=="")
            {
                objEmployeeLoanBO.AmountRecivedTillDate = 0;
            }
            else
            {
                objEmployeeLoanBO.AmountRecivedTillDate = Convert.ToDouble(collection["AmountRecivedTillDate"]);
            }
            if (collection["OpeningBalanceCurrentYr"] == "")
            {
                objEmployeeLoanBO.OpeningBalanceCurrentYr = 0;
            }
            else
            {
                objEmployeeLoanBO.OpeningBalanceCurrentYr = Convert.ToDouble(collection["OpeningBalanceCurrentYr"]);
            }
            if(collection["AmountRecivedCurrentYr"]=="")
            {
                objEmployeeLoanBO.AmountRecivedCurrentYr = 0;
            }
            else
            {
                objEmployeeLoanBO.AmountRecivedCurrentYr = Convert.ToDouble(collection["AmountRecivedCurrentYr"]);
            }
            
            objEmployeeLoanBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            objEmployeeLoanBO.CreatedDate = System.DateTime.Now;
            EmployeeLoanBL objEmployeeLoanBL = new EmployeeLoanBL();
            objEmployeeLoanBL.SaveEmployeeLoan(objEmployeeLoanBO);
            return RedirectToAction("Index", "EmployeeLoan");

        }
        public ActionResult AddEmployeeLoan()
        {
            //if (Session["UserId"] == null)
            //{
            //    return RedirectToAction("../User");
            //}
            //SecZoneGate objSecZoneGateBO = new SecZoneGate();
            //objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            //objSecZoneGateBO.FormId = 10082;
            //SecZoneGateBL objSecZoneGateBL = new SecZoneGateBL();
            //DataSet dsLeftMenuSecurity = objSecZoneGateBL.LoadSecLeftMenu(objSecZoneGateBO);
            //DataTable dtSecurity = dsLeftMenuSecurity.Tables[2];
            //ViewData["dsLoadMenu"] = dsLeftMenuSecurity;
            //if (dtSecurity.Rows.Count > 0)
            //{
            //    Session["AddRight"] = dtSecurity.Rows[0]["AddRight"].ToString();
            //    Session["EditRight"] = dtSecurity.Rows[0]["EditRight"].ToString();
            //    Session["DeleteRight"] = dtSecurity.Rows[0]["DeleteRight"].ToString();
            //    Session["ViewRight"] = dtSecurity.Rows[0]["ViewRight"].ToString();
            //    Session["PrintRight"] = dtSecurity.Rows[0]["PrintRight"].ToString();

            //    ViewData["leftmenuOpen"] = dtSecurity.Rows[0]["ModuleName"].ToString();
            //    ViewData["leftmenu"] = dtSecurity.Rows[0]["FormName"].ToString();
            //}
            EmployeeLoanBL objEmployeeLoanBL = new EmployeeLoanBL();
            DataSet deEmployeeLoan = objEmployeeLoanBL.LoadEmployeeLoanLookup();
            ViewData["EmployeeLoan"] = deEmployeeLoan;
            return View();
        }
        public ActionResult EditEmployeeLoan(string id)
        {
            EmployeeLoanBO objEmployeeLoanBO = new EmployeeLoanBO();
            objEmployeeLoanBO.Id = Convert.ToInt32(id);
            EmployeeLoanBL objEmployeeLoanBL = new EmployeeLoanBL();
            DataSet dsEmployeeLoanBL = objEmployeeLoanBL.LoadEmployeeLoanById(objEmployeeLoanBO);
            ViewData["EmployeeLoan"] = dsEmployeeLoanBL;
            return View();
        }
        [HttpPost]
        public ActionResult UpdateEmployeeLoan(FormCollection collection)
        {
            EmployeeLoanBO objEmployeeLoanBO = new EmployeeLoanBO();
            objEmployeeLoanBO.Id = Convert.ToInt32(collection["hdId"]);
            objEmployeeLoanBO.LoanTypeId = Convert.ToInt32(collection["LoanTypeId"]);
            objEmployeeLoanBO.LoanTypeName = collection["LoanTypeName"];
            objEmployeeLoanBO.LoanAmount = Convert.ToDouble(collection["LoanAmount"]);
            objEmployeeLoanBO.LoanBalance = Convert.ToDouble(collection["LoanBalance"]);
            objEmployeeLoanBO.LoanDate = Convert.ToDateTime(collection["LoanDate"]);
            objEmployeeLoanBO.InstallmentAmount = Convert.ToDouble(collection["InstallmentAmount"]);
            objEmployeeLoanBO.MarkupRate = Convert.ToDouble(collection["MarkupRate"]);
            objEmployeeLoanBO.MarkupAmount = Convert.ToDouble(collection["MarkupAmount"]);
            objEmployeeLoanBO.MarkupBalance = Convert.ToDouble(collection["MarkupBalance"]);
            objEmployeeLoanBO.MarkupInstallment = Convert.ToDouble(collection["MarkupInstallment"]);
            objEmployeeLoanBO.EmployeeContribution = Convert.ToDouble(collection["CompanyContribution"]);
            objEmployeeLoanBO.CompanyContribution = Convert.ToDouble(collection["CompanyContribution"]);
            objEmployeeLoanBO.ZakatType = collection["ZakatType"];
            objEmployeeLoanBO.ZakatDeduction = collection["ZakatDeduction"];
            objEmployeeLoanBO.ZakatAmount = Convert.ToDouble(collection["ZakatAmount"]);
            if (collection["Status"] == null)
            {
                objEmployeeLoanBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                objEmployeeLoanBO.Status = 1;
            }
            objEmployeeLoanBO.ApplicationType = collection["ApplicationType"];
            objEmployeeLoanBO.NoOfInstallment = Convert.ToDouble(collection["NoOfInstallment"]);
            objEmployeeLoanBO.CashReciveAmt = Convert.ToDouble(collection["CashReciveAmt"]);
            objEmployeeLoanBO.AmountRecivedTillDate = Convert.ToDouble(collection["AmountRecivedTillDate"]);
            objEmployeeLoanBO.OpeningBalanceCurrentYr = Convert.ToDouble(collection["OpeningBalanceCurrentYr"]);
            objEmployeeLoanBO.AmountRecivedCurrentYr = Convert.ToDouble(collection["AmountRecivedCurrentYr"]);
            objEmployeeLoanBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            objEmployeeLoanBO.ModifiedDate = System.DateTime.Now;
            EmployeeLoanBL objEmployeeLoanBL = new EmployeeLoanBL();
            objEmployeeLoanBL.UpdateEmployeeLoan(objEmployeeLoanBO);
            return RedirectToAction("Index", "EmployeeLoan");

        }


    }
}