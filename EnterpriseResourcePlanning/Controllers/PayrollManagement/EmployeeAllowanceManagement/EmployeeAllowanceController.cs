using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using PayrollBL;
using PayrollBO;

namespace EnterpriseResourcePlanning.Controllers.PayrollManagement.EmployeeAllowanceManagement
{
    public class EmployeeAllowanceController : Controller
    {
        // GET: EmployeeAllowance
        public ActionResult Index(string id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10072;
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

            EmployeeAllowanceBL objEmployeeAllowanceBL = new EmployeeAllowanceBL();
            DataSet dsEmployeeAllowanceBL = objEmployeeAllowanceBL.LoadEmployeeAllowance();
            ViewData["EmployeeAllowance"] = dsEmployeeAllowanceBL;

            return View();
        }
        public ActionResult LoadEmployeeAllowanceDetailsById(string id)
        {
            EmployeeAllowanceBO objEmployeeAllowanceBO = new EmployeeAllowanceBO();
            objEmployeeAllowanceBO.EmployeeId = Convert.ToInt32(id);
            EmployeeAllowanceBL objEmployeeAllowanceBL = new EmployeeAllowanceBL();
            return Json(objEmployeeAllowanceBL.LoadEmployeeAllowanceDetailsById(objEmployeeAllowanceBO), JsonRequestBehavior.AllowGet);
        }
        public ActionResult UpdateEmployeeAllowance(FormCollection collection)
        {
            DataTable dtEmployeeAllowance = new DataTable();

            dtEmployeeAllowance.Columns.Add("EmployeeAllowanceId", typeof(int));
            dtEmployeeAllowance.Columns.Add("AllowanceCode", typeof(string));
            dtEmployeeAllowance.Columns.Add("AllowanceName", typeof(string));
            dtEmployeeAllowance.Columns.Add("AllowanceAmount", typeof(double));
            dtEmployeeAllowance.Columns.Add("EmployeeId", typeof(int));
            string[] arrAllowanceCode = collection["txtAllowanceCode[]"].Split(',');
            string[] arrAllowanceName = collection["txtAllowanceName[]"].Split(',');
            string[] arrAllowanceAmount = collection["txtAllowanceAmount[]"].Split(',');
            string[] arrEmployeeAllowanceId = collection["txtEmployeeAllowanceId[]"].Split(',');
            string[] arrEmployeeId = collection["txtEmployeeId[]"].Split(',');
            for (int i = 0; i < arrAllowanceCode.Length; i++)
            {
                dtEmployeeAllowance.Rows.Add(
                   Convert.ToInt32(arrEmployeeAllowanceId[i].ToString()),
                    arrAllowanceCode[i].ToString(),
                    arrAllowanceName[i].ToString(),
                    Convert.ToDouble(arrAllowanceAmount[i].ToString()),

                    Convert.ToInt32(arrEmployeeId[i].ToString()));
            }
            EmployeeAllowanceBL objEmployeeAllowanceBL = new EmployeeAllowanceBL();
            objEmployeeAllowanceBL.UpdateEmployeeAllowance(dtEmployeeAllowance);
            return RedirectToAction("Index", "EmployeeAllowance");
        }
        public ActionResult PayrollMobileView()
        {
            return View();
        }
        public ActionResult EmployeeAllowanceMobile()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10037;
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
            EmployeeAllowanceBL objEmployeeAllowanceBL = new EmployeeAllowanceBL();
            DataSet dsEmployeeAllowanceBL = objEmployeeAllowanceBL.LoadEmployeeAllowance();
            ViewData["EmployeeAllowance"] = dsEmployeeAllowanceBL;
            return View();
        }
    }
}