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
    public class CmsComplaintSubCategoryController : Controller
    {
        // GET: CmsComplaintSubCategory
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10051;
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

            CmsComplaintCategoryBL cmsComplaintCategory = new CmsComplaintCategoryBL();
            DataTable dtCmsComplaintCategory = cmsComplaintCategory.LoadCmsComplaintCategories();
            ViewData["ComplaintCategory"] = dtCmsComplaintCategory;

           
            return View();
        }
        [HttpGet]
        public ActionResult LoadComplaint_Sub_Category()
        {
            Cms_Complaint_Sub_CategoryBL cms_Complaint_Sub_CategoryBL = new Cms_Complaint_Sub_CategoryBL();
            return Json(cms_Complaint_Sub_CategoryBL.LoadComplaint_Sub_Category(), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult LoadComplaint_Sub_CategoryById(string id)
        {
            Cms_Complaint_Sub_CategoryBO cms_Complaint_Sub_CategoryBO = new Cms_Complaint_Sub_CategoryBO();
            cms_Complaint_Sub_CategoryBO.Id = Convert.ToInt32(id);
            Cms_Complaint_Sub_CategoryBL cms_Complaint_Sub_CategoryBL = new Cms_Complaint_Sub_CategoryBL();
            return Json(cms_Complaint_Sub_CategoryBL.LoadComplaint_Sub_CategoryById(cms_Complaint_Sub_CategoryBO), JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult DeleteComplaint_Sub_Category(string id)
        {
            Cms_Complaint_Sub_CategoryBO cms_Complaint_Sub_CategoryBO = new Cms_Complaint_Sub_CategoryBO();
            cms_Complaint_Sub_CategoryBO.Id = Convert.ToInt32(id);
            Cms_Complaint_Sub_CategoryBL cms_Complaint_Sub_CategoryBL = new Cms_Complaint_Sub_CategoryBL();
            return Json(cms_Complaint_Sub_CategoryBL.DeleteComplaint_Sub_Category(cms_Complaint_Sub_CategoryBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveComplaint_Sub_Category(FormCollection collection)
        {
            Cms_Complaint_Sub_CategoryBO cms_Complaint_Sub_CategoryBO = new Cms_Complaint_Sub_CategoryBO();
            cms_Complaint_Sub_CategoryBO.Code = collection["Code"];
            cms_Complaint_Sub_CategoryBO.Name = collection["Name"];
            if (collection["Status"] == null)
            {
                cms_Complaint_Sub_CategoryBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                cms_Complaint_Sub_CategoryBO.Status = 1;
            }
            cms_Complaint_Sub_CategoryBO.CategoryId = Convert.ToInt32(collection["cmbCategory"]);
            cms_Complaint_Sub_CategoryBO.CategoryName = collection["CategoryName"];
            cms_Complaint_Sub_CategoryBO.CreatedBy = Convert.ToInt32(Session["UserId"]);
            cms_Complaint_Sub_CategoryBO.Description = collection["Description"];
            cms_Complaint_Sub_CategoryBO.CreatedDate = System.DateTime.Now;

            Cms_Complaint_Sub_CategoryBL Cms_Complaint_Sub_CategoryBL = new Cms_Complaint_Sub_CategoryBL();
            return Json(Cms_Complaint_Sub_CategoryBL.SaveComplaint_Sub_Category(cms_Complaint_Sub_CategoryBO), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateComplaint_Sub_Category(FormCollection collection)
        {
            Cms_Complaint_Sub_CategoryBO Cms_Complaint_Sub_CategoryBO = new Cms_Complaint_Sub_CategoryBO();
            Cms_Complaint_Sub_CategoryBO.Id = Convert.ToInt32(collection["hdId"]);
            Cms_Complaint_Sub_CategoryBO.Code = collection["Code"];
            Cms_Complaint_Sub_CategoryBO.Name = collection["Name"];
            if (collection["Status"] == null)
            {
                Cms_Complaint_Sub_CategoryBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                Cms_Complaint_Sub_CategoryBO.Status = 1;
            }
            Cms_Complaint_Sub_CategoryBO.Description = collection["Description"];
            Cms_Complaint_Sub_CategoryBO.CategoryId = Convert.ToInt32(collection["cmbCategory"]);
            Cms_Complaint_Sub_CategoryBO.CategoryName = collection["CategoryName"];
            Cms_Complaint_Sub_CategoryBO.ModifiedBy = Convert.ToInt32(Session["UserId"]);
            Cms_Complaint_Sub_CategoryBO.ModifiedDate = System.DateTime.Now;

            Cms_Complaint_Sub_CategoryBL Cms_Complaint_Sub_CategoryBL = new Cms_Complaint_Sub_CategoryBL();
            return Json(Cms_Complaint_Sub_CategoryBL.UpdateComplaint_Sub_Category(Cms_Complaint_Sub_CategoryBO), JsonRequestBehavior.AllowGet);
        }
    }
}