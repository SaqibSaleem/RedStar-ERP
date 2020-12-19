using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using GeneralSettingBO;
using GeneralSettingBL;

namespace EnterpriseResourcePlanning.Controllers.GeneralSettingManagement.FinancialYearManagement
{
    public class FinancialYearController : Controller
    {
        // GET: FinancialYear
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10071;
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
        public ActionResult LoadFinancialYear()
        {
            FinancialYearBL financialYearBL = new FinancialYearBL();
            return Json(financialYearBL.LoadFinancialYear(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteFinancialYear(string id)
        {
            FinancialYearBO objFinancialYearBO = new FinancialYearBO();
            objFinancialYearBO.Id = Convert.ToInt32(id);

            FinancialYearBL objFinancialYearBL = new FinancialYearBL();
            return Json(objFinancialYearBL.DeleteFinancialYear(objFinancialYearBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadFinancialYearById(string id)
        {
            FinancialYearBO objFinancialYearBO = new FinancialYearBO();
            objFinancialYearBO.Id = Convert.ToInt32(id);
            FinancialYearBL objFinancialYearBL = new FinancialYearBL();
            return Json(objFinancialYearBL.LoadFinancialYearById(objFinancialYearBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveFinancialYear(FormCollection collection)
        {
            FinancialYearBO objFinancialYearBO = new FinancialYearBO();
            objFinancialYearBO.YearNo = Convert.ToInt32(collection["YearNo"]);
            objFinancialYearBO.StartDate = Convert.ToDateTime(collection["StartDate"]);
            objFinancialYearBO.EndDate = Convert.ToDateTime(collection["EndDate"]);

            if (collection["Status"] == null)
            {
                objFinancialYearBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                objFinancialYearBO.Status = 1;
            }
            objFinancialYearBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            objFinancialYearBO.CreatedDate = System.DateTime.Now;
            FinancialYearBL objFinancialYearBL = new FinancialYearBL();
            return Json(objFinancialYearBL.SaveFinancialYear(objFinancialYearBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateFinancialYear(FormCollection collection)
        {
            FinancialYearBO objFinancialYearBO = new FinancialYearBO();
            objFinancialYearBO.Id = Convert.ToInt32(collection["hdId"]);
            objFinancialYearBO.YearNo = Convert.ToInt32(collection["YearNo"]);
            objFinancialYearBO.StartDate = Convert.ToDateTime(collection["StartDate"]);
            objFinancialYearBO.EndDate = Convert.ToDateTime(collection["EndDate"]);
            if (collection["Status"] == null)
            {
                objFinancialYearBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                objFinancialYearBO.Status = 1;
            }
            objFinancialYearBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            objFinancialYearBO.ModifiedDate = System.DateTime.Now;

            FinancialYearBL objFinancialYearBL = new FinancialYearBL();
            return Json(objFinancialYearBL.UpdateFinancialYear(objFinancialYearBO), JsonRequestBehavior.AllowGet);
        }
    }
}