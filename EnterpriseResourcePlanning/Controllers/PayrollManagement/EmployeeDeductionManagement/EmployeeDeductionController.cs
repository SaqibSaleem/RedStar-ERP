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

namespace EnterpriseResourcePlanning.Controllers.PayrollManagement.EmployeeDeductionManagement
{
    public class EmployeeDeductionController : Controller
    {
        // GET: EmployeeDeduction
        public ActionResult Index(string id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10085;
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

            EmployeeDeductionBL objEmployeeDeductionBL = new EmployeeDeductionBL();
            DataSet dsEmployeeDeduction = objEmployeeDeductionBL.LoadEmployeeDeduction();
            ViewData["EmployeeDeduction"] = dsEmployeeDeduction;

            return View();
        }
        public ActionResult LoadEmployeeDeductionDetailsById(string id)
        {
            EmployeeDeductionBO objEmployeeDeductionBO = new EmployeeDeductionBO();
            objEmployeeDeductionBO.EmployeeId = Convert.ToInt32(id);
            EmployeeDeductionBL objEmployeeDeductionBL = new EmployeeDeductionBL();
            return Json(objEmployeeDeductionBL.LoadEmployeeDeductionDetailsById(objEmployeeDeductionBO), JsonRequestBehavior.AllowGet);
        }
        public ActionResult UpdateEmployeeDeduction(FormCollection collection)
        {
            DataTable dtEmployeeDeduction = new DataTable();
            dtEmployeeDeduction.Columns.Add("DeductionAmount", typeof(double));
            dtEmployeeDeduction.Columns.Add("EmployeeDeductionId", typeof(int));
            string[] arrDeductionAmount = collection["txtDeductionAmount[]"].Split(',');
            string[] arrEmployeeDeductionId = collection["txtEmployeeDeductionId[]"].Split(',');
            for (int i = 0; i < arrEmployeeDeductionId.Length; i++)
            {
                dtEmployeeDeduction.Rows.Add(
                    Convert.ToDouble(arrDeductionAmount[i].ToString()),
                    Convert.ToInt32(arrEmployeeDeductionId[i].ToString()));
            }
            EmployeeDeductionBL objEmployeeDeductionBL = new EmployeeDeductionBL();
            objEmployeeDeductionBL.UpdateEmployeeDeduction(dtEmployeeDeduction);
            return RedirectToAction("Index", "EmployeeDeduction");

        }

        public ActionResult EmployeeDeductionMobile()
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
            EmployeeDeductionBL objEmployeeDeductionBL = new EmployeeDeductionBL();
            DataSet dsEmployeeDeduction = objEmployeeDeductionBL.LoadEmployeeDeduction();
            ViewData["EmployeeDeduction"] = dsEmployeeDeduction;
            return View();
        }
    }
}