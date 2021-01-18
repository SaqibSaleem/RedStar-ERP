using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ResidentbBO;
using ResidentsBL;
using SecurityBO;
using SecurityBL;
using System.Data;
using ComplaintBL;
using ComplaintBO;

namespace EnterpriseResourcePlanning.Controllers.ResidentManagement
{
    public class ResidentComplainController : Controller
    {
        // GET: ResidentComplain
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10097;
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
        public ActionResult LoadResidentComplaintRequest()
        {
            ResidentComplaintRegisterBL objResidentComplaintRegisterBL = new ResidentComplaintRegisterBL();
            return Json(objResidentComplaintRegisterBL.LoadResidentComplaintRequest(), JsonRequestBehavior.AllowGet);

        }
        public ActionResult ResidentComplainVerificationUpdate(string id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10097;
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
            ResidentComplaintRegisterBO objResidentComplaintRegisterBO = new ResidentComplaintRegisterBO();
            objResidentComplaintRegisterBO.Id = Convert.ToInt32(id);
            ResidentComplaintRegisterBL objResidentComplaintRegisterBL = new ResidentComplaintRegisterBL();
            DataTable dt = objResidentComplaintRegisterBL.LoadResidentComplaintUpdateLookup(objResidentComplaintRegisterBO);
            ViewData["ResidentComplaint"] = dt;
            return View();
        }
        [HttpPost]
        public ActionResult UpdateResidentComplainVarification(FormCollection collection)
        {
            ResidentComplaintRegisterBO objResidentComplaintRegisterBO = new ResidentComplaintRegisterBO();
            objResidentComplaintRegisterBO.Id = Convert.ToInt32(collection["hdId"]);
            objResidentComplaintRegisterBO.Status = Convert.ToInt32(collection["Status"]);
            objResidentComplaintRegisterBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            objResidentComplaintRegisterBO.ModifiedDate = System.DateTime.Now;
            ResidentComplaintRegisterBL objResidentComplaintRegisterBL = new ResidentComplaintRegisterBL();
            objResidentComplaintRegisterBL.UpdateResidentComplaintRequest(objResidentComplaintRegisterBO);
            return RedirectToAction("Index", "ResidentComplain");
        }
    }
}