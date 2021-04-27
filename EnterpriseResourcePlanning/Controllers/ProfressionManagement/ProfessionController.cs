using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using HrisBL;
using HrisBO;
namespace EnterpriseResourcePlanning.Controllers.ProfressionManagement
{
    public class ProfessionController : Controller
    {
        // GET: Profession
        // GET: Profession
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "Profession";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10056;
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
        public ActionResult LoadProfession()
        {
            ProfessionBL professionBL = new ProfessionBL();
            return Json(professionBL.LoadProfession(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadProfessionById(string id)
        {
            ProfessionBO professionBO = new ProfessionBO();
            professionBO.Id = Convert.ToInt32(id);
            ProfessionBL professionBL = new ProfessionBL();
            return Json(professionBL.LoadProfessionById(professionBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteProfession(string id)
        {
            ProfessionBO professionBO = new ProfessionBO();
            professionBO.Id = Convert.ToInt32(id);
            ProfessionBL professionBL = new ProfessionBL();
            return Json(professionBL.DeleteProfession(professionBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveProfession(FormCollection collection)
        {
            ProfessionBO professionBO = new ProfessionBO();
            professionBO.ProfessionName = collection["ProfessionName"];
            professionBO.Description = collection["Description"];
            professionBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            professionBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            professionBO.CreatedDate = System.DateTime.Now;
            professionBO.ModifiedDate = System.DateTime.Now; ;
            if (collection["Status"] == null)
            {
                professionBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                professionBO.Status = 1;
            }
            ProfessionBL professionBL = new ProfessionBL();
            return Json(professionBL.SaveProfession(professionBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateProfession(FormCollection collection)
        {
            ProfessionBO professionBO = new ProfessionBO();
            professionBO.Id = Convert.ToInt32(collection["hdId"]);
            professionBO.ProfessionName = collection["ProfessionName"];
            professionBO.Description = collection["Description"];
            professionBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            professionBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            professionBO.CreatedDate = System.DateTime.Now;
            professionBO.ModifiedDate = System.DateTime.Now; ;
            if (collection["Status"] == null)
            {
                professionBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                professionBO.Status = 1;
            }
            ProfessionBL professionBL = new ProfessionBL();
            return Json(professionBL.UpdateProfession(professionBO), JsonRequestBehavior.AllowGet);
        }
    }
}