using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SecurityBO;
using SecurityBL;
using System.Data;
using ComplaintBL;
using ComplaintBO;
namespace EnterpriseResourcePlanning.Controllers.ComplaintManagement
{
    public class CmsCategoryController : Controller
    {
        // GET: CmsCategory
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User/Login");
            }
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
        public ActionResult LoadCmsCategory()
        {
            CmsCategoryBL cmsCategoryBL = new CmsCategoryBL();
            return Json(cmsCategoryBL.LoadCmsCategory(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadCmsCategoryById(string id)
        {
            CmsCategoryBO cmsCategoryBO = new CmsCategoryBO();
            cmsCategoryBO.Id = Convert.ToInt32(id);
            CmsCategoryBL cmsCategoryBL = new CmsCategoryBL();
            return Json(cmsCategoryBL.LoadCmsCategoryById(cmsCategoryBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteCmsCategory(string id)
        {
            CmsCategoryBO cmsCategoryBO = new CmsCategoryBO();
            cmsCategoryBO.Id = Convert.ToInt32(id);
            CmsCategoryBL cmsCategoryBL = new CmsCategoryBL();
            return Json(cmsCategoryBL.DeleteCmsCategory(cmsCategoryBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveCmsCategory(FormCollection collection)
        {
            CmsCategoryBO CmsCategoryBO = new CmsCategoryBO();
            CmsCategoryBO.Name = collection["Name"];
            CmsCategoryBO.Code = collection["Code"];
            CmsCategoryBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                CmsCategoryBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                CmsCategoryBO.Status = 1;
            }
            CmsCategoryBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            CmsCategoryBO.CreatedDate = System.DateTime.Now;

            CmsCategoryBL CmsCategoryBL = new CmsCategoryBL();
            return Json(CmsCategoryBL.SaveCmsCategory(CmsCategoryBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateCmsCategory(FormCollection collection)
        {
            CmsCategoryBO CmsCategoryBO = new CmsCategoryBO();
            CmsCategoryBO.Id = Convert.ToInt32(collection["hdId"]);
            CmsCategoryBO.Name = collection["Name"];
            CmsCategoryBO.Code = collection["Code"];
            CmsCategoryBO.Description = collection["Description"];
            if (collection["Status"] == null)
            {
                CmsCategoryBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                CmsCategoryBO.Status = 1;
            }
            CmsCategoryBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            CmsCategoryBO.ModifiedDate = System.DateTime.Now;

            CmsCategoryBL CmsCategoryBL = new CmsCategoryBL();
            return Json(CmsCategoryBL.UpdateCmsCategory(CmsCategoryBO), JsonRequestBehavior.AllowGet);
        }
    }
}