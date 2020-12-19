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
    public class CmsContentController : Controller
    {
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10073;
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
            ContentBL contentBL = new ContentBL();
            DataSet dtContent = contentBL.LoadContentLookup();
            ViewData["Content"] = dtContent;

            return View();
        }
        [HttpGet]
        public ActionResult LoadContent()
        {
            ContentBL ContentBL = new ContentBL();
            return Json(ContentBL.LoadContent(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet, ValidateInput(false)]
        public ActionResult LoadContentById(string id)
        {
            ContentBO ContentBO = new ContentBO();
            ContentBO.Id = Convert.ToInt32(id);
            ContentBL ContentBL = new ContentBL();
            return Json(ContentBL.LoadContentById(ContentBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet, ValidateInput(false)]
        public ActionResult DeleteContent(string id)
        {
            ContentBO ContentBO = new ContentBO();
            ContentBO.Id = Convert.ToInt32(id);
            ContentBL ContentBL = new ContentBL();
            return Json(ContentBL.DeleteContent(ContentBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult SaveContent(FormCollection collection)
        {
            ContentBO ContentBO = new ContentBO();
            ContentBO.Code = collection["Code"];
            ContentBO.Name = collection["Name"];
            ContentBO.Description = collection["Description"];

            ContentBO.CmsTypeId = Convert.ToInt32(collection["CmsTypeId"]);
            ContentBO.CmsName = collection["CmsName"];
            if (collection["Status"] == null)
            {
                ContentBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                ContentBO.Status = 1;
            }
            ContentBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            ContentBO.CreatedDate = System.DateTime.Now;

            ContentBL ContentBL = new ContentBL();
            return Json(ContentBL.SaveContent(ContentBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult UpdateContent(FormCollection collection)
        {
            ContentBO ContentBO = new ContentBO();
            ContentBO.Id = Convert.ToInt32(collection["hdId"]);
            ContentBO.Code = collection["Code"];
            ContentBO.Name = collection["Name"];
            ContentBO.Description = collection["Description"];

            ContentBO.CmsTypeId = Convert.ToInt32(collection["CmsTypeId"]);
            ContentBO.CmsName = collection["CmsName"];
            if (collection["Status"] == null)
            {
                ContentBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                ContentBO.Status = 1;
            }
            ContentBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            ContentBO.ModifiedDate = System.DateTime.Now;

            ContentBL ContentBL = new ContentBL();
            return Json(ContentBL.UpdateContent(ContentBO), JsonRequestBehavior.AllowGet);
        }
    }
}