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
    public class ExpenseController : Controller
    {
        // GET: Expense
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10089;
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
        public ActionResult LoadExpense()
        {
            ExpenseBL ExpenseBL = new ExpenseBL();
            return Json(ExpenseBL.LoadExpense(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadExpenseById(string id)
        {
            ExpenseBO ExpenseBO = new ExpenseBO();
            ExpenseBO.Id = Convert.ToInt32(id);
            ExpenseBL ExpenseBL = new ExpenseBL();
            return Json(ExpenseBL.LoadExpenseById(ExpenseBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteExpense(string id)
        {
            ExpenseBO ExpenseBO = new ExpenseBO();
            ExpenseBO.Id = Convert.ToInt32(id);
            ExpenseBL ExpenseBL = new ExpenseBL();
            return Json(ExpenseBL.DeleteExpense(ExpenseBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveExpense(FormCollection collection)
        {
            ExpenseBO ExpenseBO = new ExpenseBO();
            ExpenseBO.ExpenseName = collection["ExpenseName"];
            ExpenseBO.Code = collection["Code"];
            ExpenseBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                ExpenseBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                ExpenseBO.Status = 1;
            }
            ExpenseBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            ExpenseBO.CreatedDate = System.DateTime.Now;

            ExpenseBL ExpenseBL = new ExpenseBL();
            return Json(ExpenseBL.SaveExpense(ExpenseBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateExpense(FormCollection collection)
        {
            ExpenseBO ExpenseBO = new ExpenseBO();
            ExpenseBO.Id = Convert.ToInt32(collection["hdId"]);
            ExpenseBO.ExpenseName = collection["ExpenseName"];
            ExpenseBO.Code = collection["Code"];
            ExpenseBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                ExpenseBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                ExpenseBO.Status = 1;
            }
            ExpenseBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            ExpenseBO.ModifiedDate = System.DateTime.Now;

            ExpenseBL ExpenseBL = new ExpenseBL();
            return Json(ExpenseBL.UpdateExpense(ExpenseBO), JsonRequestBehavior.AllowGet);

        }
    }
}