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

namespace EnterpriseResourcePlanning.Controllers.ReligionManagement
{
    public class ReligionController : Controller
    {
        // GET: Religion
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User/Login");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "Religion";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10013;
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
        public ActionResult LoadReligion()
        {
            ReligionBL objreligionBL = new ReligionBL();
            return Json(objreligionBL.LoadReligion(), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveReligion(FormCollection collection)
        {
            ReligionBO objreligionBO = new ReligionBO();
            objreligionBO.ReligionName = collection["ReligionName"];
            objreligionBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                objreligionBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                objreligionBO.Status = 1;
            }
            objreligionBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            objreligionBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            objreligionBO.CreatedDate = System.DateTime.Now;
            objreligionBO.ModifiedDate = System.DateTime.Now;
            ReligionBL objreligionBL = new ReligionBL();
            return Json(objreligionBL.SaveReligion(objreligionBO), JsonRequestBehavior.AllowGet);
        }
        public JsonResult DeleteReligion(string id)
        {
            ReligionBO objreligionBO = new ReligionBO();
            objreligionBO.Id = Convert.ToInt32(id);

            ReligionBL objreligionBL = new ReligionBL();
            return Json(objreligionBL.DeleteReligion(objreligionBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public JsonResult LoadReligionById(string id)
        {
            ReligionBO objreligionBO = new ReligionBO();
            objreligionBO.Id = Convert.ToInt32(id);
            ReligionBL objreligionBL = new ReligionBL();
            return Json(objreligionBL.LoadReligionById(objreligionBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public JsonResult UpdateReligion(FormCollection collection)
        {
            ReligionBO objreligionBO = new ReligionBO();
            objreligionBO.Id = Convert.ToInt32(collection["hdId"]);
            objreligionBO.ReligionName = collection["ReligionName"];
            objreligionBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                objreligionBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                objreligionBO.Status = 1;
            }
            objreligionBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            objreligionBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            objreligionBO.CreatedDate = System.DateTime.Now;
            objreligionBO.ModifiedDate = System.DateTime.Now;

            ReligionBL objreligionBL = new ReligionBL();
            return Json(objreligionBL.UpdateReligion(objreligionBO), JsonRequestBehavior.AllowGet);
        }
    }
}