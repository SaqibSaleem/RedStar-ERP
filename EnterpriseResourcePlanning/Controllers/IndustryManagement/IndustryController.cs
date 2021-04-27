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

namespace EnterpriseResourcePlanning.Controllers.IndustryManagement
{
    public class IndustryController : Controller
    {
        // GET: Industry
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User/Login");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "Industry";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10017;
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
        public ActionResult LoadIndustry()
        {
            IndustryBL objindustryBL = new IndustryBL();
            return Json(objindustryBL.LoadIndustry(), JsonRequestBehavior.AllowGet);

        }
        [HttpPost]
        public ActionResult SaveIndustry(FormCollection collection)
        {
            IndustryBO objindustryBO = new IndustryBO();
            objindustryBO.IndustryName = collection["IndustryName"];
            objindustryBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                objindustryBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                objindustryBO.Status = 1;
            }
            objindustryBO.CreatedDate = System.DateTime.Now;
            objindustryBO.ModifiedDate = System.DateTime.Now;
            objindustryBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            objindustryBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);

            IndustryBL objindustryBL = new IndustryBL();
            return Json(objindustryBL.SaveIndustry(objindustryBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateIndustry(FormCollection collection)
        {
            IndustryBO objindustryBO = new IndustryBO();
            objindustryBO.Id = Convert.ToInt32(collection["hdId"]);
            objindustryBO.IndustryName = collection["IndustryName"];
            objindustryBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                objindustryBO.Status = 0;

            }
            else if (collection["Status"].ToString() == "on")
            {
                objindustryBO.Status = 1;
            }
            objindustryBO.CreatedDate = System.DateTime.Now;
            objindustryBO.ModifiedDate = System.DateTime.Now;
            objindustryBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            objindustryBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);

            IndustryBL objindustryBL = new IndustryBL();
            return Json(objindustryBL.UpdateIndustry(objindustryBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadIndustryById(string id)
        {
            IndustryBO objindustryBO = new IndustryBO();
            objindustryBO.Id = Convert.ToInt32(id);

            IndustryBL objindustryBL = new IndustryBL();
            return Json(objindustryBL.LoadIndustryById(objindustryBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteIndustry(string id)
        {
            IndustryBO objindustryBO = new IndustryBO();
            objindustryBO.Id = Convert.ToInt32(id);

            IndustryBL objindustryBL = new IndustryBL();
            return Json(objindustryBL.DeleteIndustry(objindustryBO), JsonRequestBehavior.AllowGet);

        }
    }

}