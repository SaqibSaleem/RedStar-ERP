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
using ResidentsBL;
using ResidentbBO;
namespace EnterpriseResourcePlanning.Controllers.ResidentManagement
{
    public class SportClubController : Controller
    {
        // GET: SportClub
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "SportClub";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 2;
            SecZoneGateBL objSecZoneGateBL = new SecZoneGateBL();
            DataTable dtSecurity = objSecZoneGateBL.LoadSecurityByZoneFormId(objSecZoneGateBO);
            if (dtSecurity.Rows.Count > 0)
            {
                Session["AddRight"] = dtSecurity.Rows[0]["AddRight"].ToString();
                Session["EditRight"] = dtSecurity.Rows[0]["EditRight"].ToString();
                Session["DeleteRight"] = dtSecurity.Rows[0]["DeleteRight"].ToString();
                Session["ViewRight"] = dtSecurity.Rows[0]["ViewRight"].ToString();
                Session["PrintRight"] = dtSecurity.Rows[0]["PrintRight"].ToString();
            }
            return View();
        }
        [HttpGet]
        public ActionResult LoadSportClub()
        {
            SportsClubBL SportsClubBL = new SportsClubBL();
            return Json(SportsClubBL.LoadSportsClub(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadSportClubById(string id)
        {
            SportsClubBO SportsClub = new SportsClubBO();
            SportsClub.Id = Convert.ToInt32(id);
            SportsClubBL SportsClubBL = new SportsClubBL();
            return Json(SportsClubBL.LoadSportsClubById(SportsClub), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteSportClub(string id)
        {
            SportsClubBO SportsClub = new SportsClubBO();
            SportsClub.Id = Convert.ToInt32(id);
            SportsClubBL SportsClubBL = new SportsClubBL();
            return Json(SportsClubBL.DeleteSportsClub(SportsClub), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveSportClub(FormCollection collection)
        {
            SportsClubBO objSportsClub = new SportsClubBO();
            objSportsClub.Code = collection["Code"];
            objSportsClub.Name = collection["Name"];
            objSportsClub.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                objSportsClub.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                objSportsClub.Status = 1;
            }
            objSportsClub.CreatedBy = Convert.ToInt32(Session["UserId"]);
            objSportsClub.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            objSportsClub.CreatedDate = System.DateTime.Now;
            objSportsClub.ModifiedDate = System.DateTime.Now;
            SportsClubBL objSportsClubBL = new SportsClubBL();
            return Json(objSportsClubBL.SaveSportsClub(objSportsClub), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateSportClub(FormCollection collection)
        {
            SportsClubBO objSportsClub = new SportsClubBO();
            objSportsClub.Id = Convert.ToInt32(collection["hdId"]);
            objSportsClub.Code = collection["Code"];
            objSportsClub.Name = collection["Name"];
            objSportsClub.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                objSportsClub.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                objSportsClub.Status = 1;
            }
            objSportsClub.CreatedBy = Convert.ToInt32(Session["UserId"]);
            objSportsClub.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            objSportsClub.CreatedDate = System.DateTime.Now;
            objSportsClub.ModifiedDate = System.DateTime.Now;

            SportsClubBL objSportsClubBL = new SportsClubBL();
            return Json(objSportsClubBL.UpdateSportsClub(objSportsClub), JsonRequestBehavior.AllowGet);
        }
    }
}