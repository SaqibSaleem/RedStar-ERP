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
    public class ResidentDomesticStaffController : Controller
    {
        // GET: ResidentDomesticStaff
        public ActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public ActionResult CheckDomesticStickerNumber(FormCollection collection)
        {
            ResidentDomesticStaffBL objResidentDomesticStaffBL = new ResidentDomesticStaffBL();
            ResidentDomesticStaffBO objResidentDomesticStaffBO = new ResidentDomesticStaffBO();
            objResidentDomesticStaffBO.SecCardNo = collection["StickerNo"];
            objResidentDomesticStaffBO.Status =Convert.ToInt32(collection["Status"]);
            return Json(objResidentDomesticStaffBL.CheckStickerCNCIC(objResidentDomesticStaffBO), JsonRequestBehavior.AllowGet);
         
        }
        public ActionResult DomesticStaffVerification()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "ResidentDomesticStaff/DomesticStaffVerification";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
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
            return View();
        }
        [HttpGet]
        public ActionResult LoadDomesticStaffRequest()
        {
            ResidentDomesticStaffBL objResidentDomesticStaff = new ResidentDomesticStaffBL();
            return Json(objResidentDomesticStaff.LoadDomesticStaffRequest(), JsonRequestBehavior.AllowGet);
        }
        public ActionResult DomesticStaffVerificationUpdate(string id)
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
            ResidentDomesticStaffBO objResidentDomesticStaffBO = new ResidentDomesticStaffBO();
            objResidentDomesticStaffBO.Id = Convert.ToInt32(id);
            ResidentDomesticStaffBL objResidentDomesticStaffBL = new ResidentDomesticStaffBL();
            DataSet dtResidentDomesticStaffInfo = objResidentDomesticStaffBL.LoadResidenDomesticStaffUpdateLookupDT(objResidentDomesticStaffBO);
            ViewData["ResidentDomesticStaffVerify"] = dtResidentDomesticStaffInfo;
            return View();
        }
        [HttpPost]
        public ActionResult UpdateResidentDomesticStaffVarification(FormCollection collection)
        {
            ResidentDomesticStaffBO objResidentDomesticStaffBO = new ResidentDomesticStaffBO();
            objResidentDomesticStaffBO.Id = Convert.ToInt32(collection["hdId"]);
            objResidentDomesticStaffBO.CardExpiryDate = Convert.ToDateTime(collection["txtDomesticStaffSecExpiry"]);
            objResidentDomesticStaffBO.SecCardNo = collection["SecCardNo"];
            objResidentDomesticStaffBO.Status = Convert.ToInt32(collection["Status"]);
            objResidentDomesticStaffBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            objResidentDomesticStaffBO.ModifiedDate = System.DateTime.Now;

            if (collection["txtRemarks"] == null || collection["txtRemarks"] == "")
            {
                objResidentDomesticStaffBO.RemarksStatus = 0;
                objResidentDomesticStaffBO.Remarks = "";
            }
            else
            {
                objResidentDomesticStaffBO.RemarksStatus = 1;
                objResidentDomesticStaffBO.Remarks = collection["txtRemarks"];

            }

            ResidentDomesticStaffBL objResidentDomesticStaffBL = new ResidentDomesticStaffBL();
            objResidentDomesticStaffBL.UpdateStaffVerification(objResidentDomesticStaffBO);
            return RedirectToAction("DomesticStaffVerification", "ResidentDomesticStaff");
        }
    }
}