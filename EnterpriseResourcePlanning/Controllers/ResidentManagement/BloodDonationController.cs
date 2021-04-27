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
    public class BloodDonationController : Controller
    {
        // GET: BloodDonation
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "BloodDonation";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10096;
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
        public ActionResult LoadBloodDonationRequest()
        {
            BloodDonationBL objResidentDomesticStaff = new BloodDonationBL();
            return Json(objResidentDomesticStaff.LoadBloodDonationRequest(), JsonRequestBehavior.AllowGet);
        }
        public ActionResult BloodDonationVerificationUpdate(string id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10096;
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
            BloodDonationBO objBloodDonationBO = new BloodDonationBO();
            objBloodDonationBO.Id = Convert.ToInt32(id);
            BloodDonationBL objBloodDonationBL = new BloodDonationBL();
            DataTable dtResidentDomesticStaffInfo = objBloodDonationBL.LoadBloodDonationUpdateLookup(objBloodDonationBO);
            ViewData["BloodDonation"] = dtResidentDomesticStaffInfo;
            return View();
        }
        [HttpPost]
        public ActionResult UpdateBloodDonationVarification(FormCollection collection)
        {
            BloodDonationBO objBloodDonationBO = new BloodDonationBO();
            objBloodDonationBO.Id = Convert.ToInt32(collection["hdId"]);
            objBloodDonationBO.Status = Convert.ToInt32(collection["Status"]);
            objBloodDonationBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            objBloodDonationBO.ModifiedDate = System.DateTime.Now;
            BloodDonationBL objBloodDonationBL = new BloodDonationBL();
            objBloodDonationBL.UpdateBloodDonationVerification(objBloodDonationBO);
            return RedirectToAction("Index", "BloodDonation");
        }
    }
}