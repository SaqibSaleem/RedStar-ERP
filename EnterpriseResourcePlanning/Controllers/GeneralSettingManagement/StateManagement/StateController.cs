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

namespace EnterpriseResourcePlanning.Controllers.GeneralSettingManagement.StateManagement
{
    public class StateController : Controller
    {
        // GET: State
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User/Login");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10030;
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

            CountryBL objcountryBL = new CountryBL();
            DataTable dtCountry = objcountryBL.LoadActiveCountries();
            ViewData["CountryInfo"] = dtCountry;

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
        public ActionResult LoadState()
        {
            StateBL stateBL = new StateBL();
            return Json(stateBL.LoadState(), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveState(FormCollection collection)
        {
            StateBO stateBO = new StateBO();
            stateBO.Code = collection["Code"];
            stateBO.Name = collection["Name"];
            if (collection["Status"] == null)
            {
                stateBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                stateBO.Status = 1;
            }
            stateBO.CountryId = Convert.ToInt32(collection["cmbCountry"]);
            stateBO.CountryName = collection["CountryName"];
            stateBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            stateBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            stateBO.CreatedDate = System.DateTime.Now;
            stateBO.ModifiedDate = System.DateTime.Now;

            StateBL stateBL = new StateBL();
            return Json(stateBL.SaveState(stateBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadStateBOById(string id)
        {
            StateBO stateBO = new StateBO();
            stateBO.Id = Convert.ToInt32(id);

            StateBL stateBL = new StateBL();
            return Json(stateBL.LoadStateBOById(stateBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteStateBO(string id)
        {
            StateBO stateBO = new StateBO();
            stateBO.Id = Convert.ToInt32(id);

            StateBL stateBL = new StateBL();
            return Json(stateBL.DeleteStateBO(stateBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateStateBO(FormCollection collection)
        {
            StateBO stateBO = new StateBO();
            stateBO.Id = Convert.ToInt32(collection["hdId"]);
            stateBO.Code = collection["Code"];
            stateBO.Name = collection["Name"];
            if (collection["Status"] == null)
            {
                stateBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                stateBO.Status = 1;
            }
            stateBO.CountryId = Convert.ToInt32(collection["cmbCountry"]);
            stateBO.CountryName = collection["CountryName"];
            stateBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            stateBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            stateBO.CreatedDate = System.DateTime.Now;
            stateBO.ModifiedDate = System.DateTime.Now;

            StateBL stateBL = new StateBL();
            return Json(stateBL.UpdateStateBO(stateBO), JsonRequestBehavior.AllowGet);
        }


    }
}