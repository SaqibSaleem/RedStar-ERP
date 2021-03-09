using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CmsBL;
using CmsBO;
using SecurityBO;
using SecurityBL;
namespace EnterpriseResourcePlanning.Controllers.Setting
{
    public class ECommContentTypeController : Controller
    {
        // GET: ECommContentType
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
            objSecZoneGateBO.FormId = 10108;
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
        public JsonResult LoadECommContentType()
        {
            ECommContentTypeBL objECommContentTypeBL = new ECommContentTypeBL();
            return Json(objECommContentTypeBL.LoadECommContentType(), JsonRequestBehavior.AllowGet);
           
        }
        [HttpPost]
        public JsonResult SaveECommContentType(FormCollection collection)
        {
            ECommContentTypeBO ECommContentTypeBO = new ECommContentTypeBO();
            ECommContentTypeBO.Code = collection["Code"];
            ECommContentTypeBO.Name = collection["Name"];
            ECommContentTypeBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                ECommContentTypeBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                ECommContentTypeBO.Status = 1;
            }
            ECommContentTypeBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            ECommContentTypeBO.CreatedDate = System.DateTime.Now;
            ECommContentTypeBL objECommContentTypeBL = new ECommContentTypeBL();

            return Json(objECommContentTypeBL.SaveECommContentType(ECommContentTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public JsonResult EditECommContentType(string id)
        {
            ECommContentTypeBO ECommContentTypeBO = new ECommContentTypeBO();
            ECommContentTypeBO.Id = Convert.ToInt32(id);
            ECommContentTypeBL objECommContentTypeBL = new ECommContentTypeBL();
            return Json(objECommContentTypeBL.LoadECommContentTypeById(ECommContentTypeBO), JsonRequestBehavior.AllowGet);

        }
        [HttpGet]
        public JsonResult DeleteECommContentType(string id)
        {
            ECommContentTypeBO ECommContentTypeBO = new ECommContentTypeBO();
            ECommContentTypeBO.Id = Convert.ToInt32(id);
            ECommContentTypeBL objECommContentTypeBL = new ECommContentTypeBL();
            return Json(objECommContentTypeBL.DeleteECommContentType(ECommContentTypeBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateECommContentType(FormCollection collection)
        {
            ECommContentTypeBO ECommContentTypeBO = new ECommContentTypeBO();
            ECommContentTypeBO.Id = Convert.ToInt32(collection["hdId"]);
            ECommContentTypeBO.Code = collection["Code"];
            ECommContentTypeBO.Name = collection["Name"];
            ECommContentTypeBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                ECommContentTypeBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                ECommContentTypeBO.Status = 1;
            }

            ECommContentTypeBO.ModifiedBy =Convert.ToInt32(Session["UserId"]);
            ECommContentTypeBO.ModifiedDate = System.DateTime.Now;
            ECommContentTypeBL objECommContentTypeBL = new ECommContentTypeBL();
            return Json(objECommContentTypeBL.UpdateECommContentType(ECommContentTypeBO), JsonRequestBehavior.AllowGet);
        }
    }
}