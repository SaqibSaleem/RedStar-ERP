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

namespace EnterpriseResourcePlanning.Controllers.ResidentManagement
{
    public class SecResidentController : Controller
    {
        // GET: SecResident
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult SecResidentVerification()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10094;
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
        public ActionResult LoadSecResidentRequest()
        {
            ResSecFormBL objResSecFormBL = new ResSecFormBL();
            return Json(objResSecFormBL.LoadResSecFormRequest(), JsonRequestBehavior.AllowGet);

        }
        public ActionResult SecResidentVerificationUpdate(string id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10093;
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
            ResSecFormBO objResSecFormBO = new ResSecFormBO();
            objResSecFormBO.Id = Convert.ToInt32(id);
            ResSecFormBL objResSecFormBL = new ResSecFormBL();
            DataTable dt = objResSecFormBL.LoadResSecFormUpdateLookup(objResSecFormBO);
            ViewData["ResSecForm"] = dt;
            return View();
        }
        [HttpPost]
        public ActionResult UpdateSecResidentVarification(FormCollection collection)
        {
            ResSecFormBO objResSecFormBO = new ResSecFormBO();
            objResSecFormBO.Id = Convert.ToInt32(collection["hdId"]);
            objResSecFormBO.Status = Convert.ToInt32(collection["Status"]);
            objResSecFormBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            objResSecFormBO.ModifiedDate = System.DateTime.Now;
            ResSecFormBL objResSecFormBL = new ResSecFormBL();
            objResSecFormBL.UpdateResSecFormRequest(objResSecFormBO);
            return RedirectToAction("SecResidentVerification", "SecResident");
        }
    }
}