using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using CmsBO;
using CmsBL;

namespace EnterpriseResourcePlanning.Controllers.Setting
{
    public class ECommContentController : Controller
    {
        // GET: ECommContent
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            HttpCookie cookie = new HttpCookie("StoredURLFromLastSession");
            cookie["LastVisited"] = "Item";
            cookie.Expires = DateTime.Now.AddDays(1);
            Response.Cookies.Add(cookie);
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10109;//140094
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
            ECommContentBL objECommContentBL = new ECommContentBL();
            DataSet ds = objECommContentBL.LoadECommContentLookup();
            ViewData["EContent"] = ds;

            return View();
        }
        [HttpGet]
        public ActionResult LoadECommContent()
        {
            ECommContentBL ECommContentBL = new ECommContentBL();
            return Json(ECommContentBL.LoadECommContent(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet, ValidateInput(false)]
        public ActionResult LoadECommContentById(string id)
        {
            ECommContentBO ECommContentBO = new ECommContentBO();
            ECommContentBO.Id = Convert.ToInt32(id);
            ECommContentBL ECommContentBL = new ECommContentBL();
            return Json(ECommContentBL.LoadECommContentById(ECommContentBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet, ValidateInput(false)]
        public ActionResult DeleteECommContent(string id)
        {
            ECommContentBO ECommContentBO = new ECommContentBO();
            ECommContentBO.Id = Convert.ToInt32(id);
            ECommContentBL ECommContentBL = new ECommContentBL();
            return Json(ECommContentBL.DeleteECommContent(ECommContentBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult SaveECommContent(FormCollection collection)
        {
            ECommContentBO ECommContentBO = new ECommContentBO();
            ECommContentBO.Code = collection["Code"];
            ECommContentBO.Name = collection["Name"];
            ECommContentBO.Description = collection["Description"];

            ECommContentBO.ContentTypeId = Convert.ToInt32(collection["ContentTypeId"]);
            ECommContentBO.ContentTypeName = collection["ContentTypeName"];
            if (collection["Status"] == null)
            {
                ECommContentBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                ECommContentBO.Status = 1;
            }
            ECommContentBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            ECommContentBO.CreatedDate = System.DateTime.Now;

            ECommContentBL ECommContentBL = new ECommContentBL();
            return Json(ECommContentBL.SaveECommContent(ECommContentBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult UpdateECommContent(FormCollection collection)
        {
            ECommContentBO ECommContentBO = new ECommContentBO();
            ECommContentBO.Id = Convert.ToInt32(collection["hdId"]);
            ECommContentBO.Code = collection["Code"];
            ECommContentBO.Name = collection["Name"];
            ECommContentBO.Description = collection["Description"];

            ECommContentBO.ContentTypeId = Convert.ToInt32(collection["ContentTypeId"]);
            ECommContentBO.ContentTypeName = collection["ContentTypeName"];
            if (collection["Status"] == null)
            {
                ECommContentBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                ECommContentBO.Status = 1;
            }
            ECommContentBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            ECommContentBO.ModifiedDate = System.DateTime.Now;

            ECommContentBL ECommContentBL = new ECommContentBL();
            return Json(ECommContentBL.UpdateECommContent(ECommContentBO), JsonRequestBehavior.AllowGet);
        }
    }
}