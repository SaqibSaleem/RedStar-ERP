using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using LoanBL;
using LoanBO;

namespace EnterpriseResourcePlanning.Controllers.LoanManagement
{
    public class LoanCashEntryController : Controller
    {
        // GET: LoanCashEntry
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10086;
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
            LoanCashEntryBL objLoanCashEntryBL = new LoanCashEntryBL();
            DataSet dsLoanCashEntry = objLoanCashEntryBL.LoadLoanCashEntryLookup();
            ViewData["LoanCashEntryInfo"] = dsLoanCashEntry;
            return View();
        }
        [HttpGet]
        public ActionResult LoadLoanCashEntry()
        {
            LoanCashEntryBL LoanCashEntryBL = new LoanCashEntryBL();
            return Json(LoanCashEntryBL.LoadLoanCashEntry(), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveLoanCashEntry(FormCollection collection)
        {
            LoanCashEntryBO LoanCashEntryBO = new LoanCashEntryBO();
            LoanCashEntryBO.LoanAmount = Convert.ToDouble(collection["LoanAmount"]);
            LoanCashEntryBO.LoanBalance = Convert.ToDouble(collection["LoanBalance"]);
            if (collection["LoanDate"].ToString() == "")
            {
                LoanCashEntryBO.LoanDate = System.DateTime.Now;
            }
            else
            {
                LoanCashEntryBO.LoanDate = Convert.ToDateTime(collection["LoanDate"]);
            }
            
            LoanCashEntryBO.InstallmentAmount= Convert.ToDouble(collection["InstallmentAmount"]);
            LoanCashEntryBO.CashAmount= Convert.ToDouble(collection["CashAmount"]);
            LoanCashEntryBO.LaonMarkup = collection["LaonMarkup"];
            if (collection["Status"] == null)
            {
                LoanCashEntryBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                LoanCashEntryBO.Status = 1;
            }
            LoanCashEntryBO.EmployeeId = Convert.ToInt32(collection["EmployeeId"]);
            LoanCashEntryBO.EmployeeName = collection["EmployeeName"];
            LoanCashEntryBO.LoanId = Convert.ToInt32(collection["LoanId"]);
            LoanCashEntryBO.LoanName = collection["LoanName"];
            LoanCashEntryBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            LoanCashEntryBO.CreatedDate = System.DateTime.Now;
            LoanCashEntryBL LoanCashEntryBL = new LoanCashEntryBL();
            return Json(LoanCashEntryBL.SaveLoanCashEntry(LoanCashEntryBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadLoanCashEntryById(string id)
        {
            LoanCashEntryBO LoanCashEntryBO = new LoanCashEntryBO();
            LoanCashEntryBO.Id = Convert.ToInt32(id);

            LoanCashEntryBL LoanCashEntryBL = new LoanCashEntryBL();
            return Json(LoanCashEntryBL.LoadLoanCashEntryById(LoanCashEntryBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteLoanCashEntry(string id)
        {
            LoanCashEntryBO LoanCashEntryBO = new LoanCashEntryBO();
            LoanCashEntryBO.Id = Convert.ToInt32(id);

            LoanCashEntryBL LoanCashEntryBL = new LoanCashEntryBL();
            return Json(LoanCashEntryBL.DeleteLoanCashEntry(LoanCashEntryBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateLoanCashEntry(FormCollection collection)
        {
            LoanCashEntryBO LoanCashEntryBO = new LoanCashEntryBO();
            LoanCashEntryBO.Id = Convert.ToInt32(collection["hdId"]);
            LoanCashEntryBO.LoanAmount = Convert.ToDouble(collection["LoanAmount"]);
            LoanCashEntryBO.LoanBalance = Convert.ToDouble(collection["LoanBalance"]);
            if (collection["LoanDate"].ToString() == "")
            {
                LoanCashEntryBO.LoanDate = System.DateTime.Now;
            }
            else
            {
                LoanCashEntryBO.LoanDate = Convert.ToDateTime(collection["LoanDate"]);
            }
            LoanCashEntryBO.InstallmentAmount = Convert.ToDouble(collection["InstallmentAmount"]);
            LoanCashEntryBO.CashAmount = Convert.ToDouble(collection["CashAmount"]);
            LoanCashEntryBO.LaonMarkup = collection["LaonMarkup"];
            if (collection["Status"] == null)
            {
                LoanCashEntryBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                LoanCashEntryBO.Status = 1;
            }
            LoanCashEntryBO.EmployeeId = Convert.ToInt32(collection["EmployeeId"]);
            LoanCashEntryBO.EmployeeName = collection["EmployeeName"];
            LoanCashEntryBO.LoanId = Convert.ToInt32(collection["LoanId"]);
            LoanCashEntryBO.LoanName = collection["LoanName"];
            LoanCashEntryBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            LoanCashEntryBO.ModifiedDate = System.DateTime.Now;

            LoanCashEntryBL LoanCashEntryBL = new LoanCashEntryBL();
            return Json(LoanCashEntryBL.UpdateLoanCashEntry(LoanCashEntryBO), JsonRequestBehavior.AllowGet);
        }
    }
}