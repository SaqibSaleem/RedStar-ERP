using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using InventoryBL;
using InventoryBO;

namespace EnterpriseResourcePlanning.Controllers.InventoryManagment.TagManagement
{
    public class TagController : Controller
    {
        // GET: Tag
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 90089;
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
        public ActionResult LoadTag()
        {
            TagBL TagBL = new TagBL();
            return Json(TagBL.LoadTag(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadTagById(string id)
        {
            TagBO TagBO = new TagBO();
            TagBO.Id = Convert.ToInt32(id);
            TagBL TagBL = new TagBL();
            return Json(TagBL.LoadTagById(TagBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteTag(string id)
        {
            TagBO TagBO = new TagBO();
            TagBO.Id = Convert.ToInt32(id);
            TagBL TagBL = new TagBL();
            return Json(TagBL.DeleteTag(TagBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveTag(FormCollection collection)
        {
            TagBO TagBO = new TagBO();
            TagBO.Name = collection["Name"];
            TagBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                TagBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                TagBO.Status = 1;
            }
            TagBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            TagBO.CreatedDate = System.DateTime.Now;

            TagBL TagBL = new TagBL();
            return Json(TagBL.SaveTag(TagBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateTag(FormCollection collection)
        {
            TagBO TagBO = new TagBO();
            TagBO.Id = Convert.ToInt32(collection["hdId"]);
            TagBO.Name = collection["Name"];
            TagBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                TagBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                TagBO.Status = 1;
            }
            TagBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            TagBO.ModifiedDate = System.DateTime.Now;

            TagBL TagBL = new TagBL();
            return Json(TagBL.UpdateTag(TagBO), JsonRequestBehavior.AllowGet);

        }
    }
}