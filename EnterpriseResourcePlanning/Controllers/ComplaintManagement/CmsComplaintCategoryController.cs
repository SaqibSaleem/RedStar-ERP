using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ComplaintBL;
using ComplaintBO;
using SecurityBO;
using SecurityBL;
using System.Data;

namespace EnterpriseResourcePlanning.Controllers.ComplaintManagement
{
    public class CmsComplaintCategoryController : Controller
    {
        // GET: CmsComplaintCategory
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10050;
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
        public ActionResult LoadCmsComplaintCategory()
        {
            CmsComplaintCategoryBL cmsComplaintCategoryBL = new CmsComplaintCategoryBL();
            return Json(cmsComplaintCategoryBL.LoadCmsComplaintCategory(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadCmsComplaintCategoryById(string id)
        {
            CmsComplaintCategoryBO cmsComplaintCategoryBO = new CmsComplaintCategoryBO();
            cmsComplaintCategoryBO.Id = Convert.ToInt32(id);
            CmsComplaintCategoryBL cmsComplaintCategoryBL = new CmsComplaintCategoryBL();
            return Json(cmsComplaintCategoryBL.LoadCmsComplaintCategoryById(cmsComplaintCategoryBO), JsonRequestBehavior.AllowGet);

        }
        [HttpGet]
        public ActionResult DeleteCmsComplaintCategory(string id)
        {
            CmsComplaintCategoryBO cmsComplaintCategoryBO = new CmsComplaintCategoryBO();
            cmsComplaintCategoryBO.Id = Convert.ToInt32(id);
            CmsComplaintCategoryBL cmsComplaintCategoryBL = new CmsComplaintCategoryBL();
            return Json(cmsComplaintCategoryBL.DeleteCmsComplaintCategory(cmsComplaintCategoryBO), JsonRequestBehavior.AllowGet);

        }
        [HttpPost]
        public ActionResult SaveCmsComplaintCategory(FormCollection collection)
        {
            CmsComplaintCategoryBO CmsComplaintCategoryBO = new CmsComplaintCategoryBO();
            CmsComplaintCategoryBO.Name = collection["Name"];
            CmsComplaintCategoryBO.Code = collection["Code"];
            CmsComplaintCategoryBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                CmsComplaintCategoryBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                CmsComplaintCategoryBO.Status = 1;
            }
            CmsComplaintCategoryBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            CmsComplaintCategoryBO.CreatedDate = System.DateTime.Now;

            CmsComplaintCategoryBL CmsComplaintCategoryBL = new CmsComplaintCategoryBL();
            return Json(CmsComplaintCategoryBL.SaveCmsComplaintCategory(CmsComplaintCategoryBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateCmsComplaintCategory(FormCollection collection)
        {
            CmsComplaintCategoryBO CmsComplaintCategoryBO = new CmsComplaintCategoryBO();
            CmsComplaintCategoryBO.Id = Convert.ToInt32(collection["hdId"]);
            CmsComplaintCategoryBO.Name = collection["Name"];
            CmsComplaintCategoryBO.Code = collection["Code"];
            CmsComplaintCategoryBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                CmsComplaintCategoryBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                CmsComplaintCategoryBO.Status = 1;
            }
            CmsComplaintCategoryBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            CmsComplaintCategoryBO.ModifiedDate = System.DateTime.Now;

            CmsComplaintCategoryBL CmsComplaintCategoryBL = new CmsComplaintCategoryBL();
            return Json(CmsComplaintCategoryBL.UpdateCmsComplaintCategory(CmsComplaintCategoryBO), JsonRequestBehavior.AllowGet);
        }
    }
}