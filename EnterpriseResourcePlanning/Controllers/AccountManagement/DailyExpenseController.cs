using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using AccountBO;
using AccountBL;

namespace EnterpriseResourcePlanning.Controllers.AccountManagement
{
    public class DailyExpenseController : Controller
    {
        // GET: DailyExpense
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 60085;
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


            DailyExpenseBL objDailyExpenseBL = new DailyExpenseBL();
            DataTable dtDailyExpense = objDailyExpenseBL.LoadActiveDailyExpense();
            ViewData["DailyExpense"] = dtDailyExpense;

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
        public ActionResult LoadDailyExpense()
        {
            DailyExpenseBL DailyExpenseBL = new DailyExpenseBL();
            return Json(DailyExpenseBL.LoadDailyExpense(), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveDailyExpense(FormCollection collection)
        {
            DailyExpenseBO DailyExpenseBO = new DailyExpenseBO();
            DailyExpenseBO.Amount = Convert.ToDouble(collection["Amount"]);
            DailyExpenseBO.Quantity =Convert.ToDouble(collection["Quantity"]);
            if (collection["Status"] == null)
            {
                DailyExpenseBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                DailyExpenseBO.Status = 1;
            }
            DailyExpenseBO.ExpenseDate = Convert.ToDateTime(collection["ExpenseDate"]);
            DailyExpenseBO.ExpenseId = Convert.ToInt32(collection["ExpenseId"]);
            DailyExpenseBO.ExpenseName = collection["ExpenseName"];
            DailyExpenseBO.Description = collection["Description"];
            DailyExpenseBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            DailyExpenseBO.CreatedDate = System.DateTime.Now;
            DailyExpenseBL DailyExpenseBL = new DailyExpenseBL();
            return Json(DailyExpenseBL.SaveDailyExpense(DailyExpenseBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadDailyExpenseById(string id)
        {
            DailyExpenseBO DailyExpenseBO = new DailyExpenseBO();
            DailyExpenseBO.Id = Convert.ToInt32(id);

            DailyExpenseBL DailyExpenseBL = new DailyExpenseBL();
            return Json(DailyExpenseBL.LoadDailyExpenseById(DailyExpenseBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteDailyExpense(string id)
        {
            DailyExpenseBO DailyExpenseBO = new DailyExpenseBO();
            DailyExpenseBO.Id = Convert.ToInt32(id);

            DailyExpenseBL DailyExpenseBL = new DailyExpenseBL();
            return Json(DailyExpenseBL.DeleteDailyExpense(DailyExpenseBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateDailyExpense(FormCollection collection)
        {
            DailyExpenseBO DailyExpenseBO = new DailyExpenseBO();
            DailyExpenseBO.Id = Convert.ToInt32(collection["hdId"]);
            DailyExpenseBO.Amount = Convert.ToDouble(collection["Amount"]);
            DailyExpenseBO.Quantity = Convert.ToDouble(collection["Quantity"]);
            if (collection["Status"] == null)
            {
                DailyExpenseBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                DailyExpenseBO.Status = 1;
            }
            DailyExpenseBO.ExpenseDate = Convert.ToDateTime(collection["ExpenseDate"]);
            DailyExpenseBO.ExpenseId = Convert.ToInt32(collection["ExpenseId"]);
            DailyExpenseBO.ExpenseName = collection["ExpenseName"];
            DailyExpenseBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            DailyExpenseBO.Description = collection["Description"];
            DailyExpenseBO.ModifiedDate = System.DateTime.Now;

            DailyExpenseBL DailyExpenseBL = new DailyExpenseBL();
            return Json(DailyExpenseBL.UpdateDailyExpense(DailyExpenseBO), JsonRequestBehavior.AllowGet);
        }
        public ActionResult PrintDailyExpense(string id)
        {
            DailyExpenseBO objDailyExpenseBO = new DailyExpenseBO();
            objDailyExpenseBO.Id = Convert.ToInt32(id);
            DailyExpenseBL objDailyExpenseBL = new DailyExpenseBL();
            DataSet dtDailyExpense = objDailyExpenseBL.PrintDailyExpense(objDailyExpenseBO);
            ViewData["DailyExpenseInfo"] = dtDailyExpense;
            return View();
        }
    }
}