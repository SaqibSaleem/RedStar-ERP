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
using System.IO;
using System.Web.Http.Cors;

namespace EnterpriseResourcePlanning.Controllers.InventoryManagment.CategoryManagement
{
    public class InvCategoryController : Controller
    {
        // GET: InvCategory
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("../User/Login");
            }
            SecZoneGate objSecZoneGateBO = new SecZoneGate();
            objSecZoneGateBO.ZoneId = Convert.ToInt32(Session["ZoneId"]);
            objSecZoneGateBO.FormId = 10005;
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
            CategoryBL objCategoryBL = new CategoryBL();
            CategoryBO objCategoryBO = new CategoryBO();
            objCategoryBO.Status = 1;
           DataTable dtCategory= objCategoryBL.LoadDtCategoryStatus(objCategoryBO);
            ViewData["CategoryInfo"] = dtCategory;
            return View();
        }
        [HttpPost]
        public JsonResult SaveCategory(FormCollection collection)
        {
            CategoryBO objCategoryBO = new CategoryBO();
            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                string fname;
                fname = file.FileName;
                fname = Path.Combine(Server.MapPath("~/CategoryPicture/"), fname);
                var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                file.SaveAs(fname);
                objCategoryBO.Picture = baseUrl + "CategoryPicture/" + file.FileName;
            }
            else
            {
                objCategoryBO.Picture = "NoUpdate";
            }
            objCategoryBO.ParentCategoryId=Convert.ToInt32( collection["cmbParentCategory"]);
            objCategoryBO.ParentCategoryName = collection["txtParentCategory"];
            objCategoryBO.Code = collection["Code"];
            objCategoryBO.Name = collection["Name"];
            objCategoryBO.Description = collection["Description"];

            if (collection["Status"] == null)
            {
                objCategoryBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                objCategoryBO.Status = 1;
            }
            if (collection["AvailableForECom"] == null)
            {
                objCategoryBO.AvailableForECom = 0;
            }
            else if (collection["AvailableForECom"].ToString() == "on")
            {
                objCategoryBO.AvailableForECom = 1;
            }
            objCategoryBO.CreatedBy = Convert.ToInt32(Session["UserId"]); ;
            objCategoryBO.CreatedDate = System.DateTime.Now;
            objCategoryBO.ModifiedBy = Convert.ToInt32(Session["UserId"]); ;
            objCategoryBO.ModifiedDate = System.DateTime.Now;
            CategoryBL objCategoryBL = new CategoryBL();


            return Json(objCategoryBL.SaveCategory(objCategoryBO), JsonRequestBehavior.AllowGet);

        }
        public JsonResult LoadData()
        {

            CategoryBL objCategoryBL = new CategoryBL();
            return Json(objCategoryBL.LoadCategory(), JsonRequestBehavior.AllowGet);

        }
        [HttpGet]
        public JsonResult DeleteCategory(string id)
        {

            CategoryBO objCategoryBO = new CategoryBO();
            objCategoryBO.Id = Convert.ToInt32(id);
            CategoryBL objCategoryBL = new CategoryBL();
            //BrandBL objBrandBL = new BrandBL();
            return Json(objCategoryBL.DeleteCategory(objCategoryBO), JsonRequestBehavior.AllowGet);

        }
        [HttpGet]
        public JsonResult EditCategory(string id)
        {

            CategoryBO objCategoryBO = new CategoryBO();
            objCategoryBO.Id = Convert.ToInt32(id);
            CategoryBL objCategoryBL = new CategoryBL();
            return Json(objCategoryBL.LoadCategoryById(objCategoryBO), JsonRequestBehavior.AllowGet);

        }
        [HttpPost]
        public JsonResult UpdateCategory(FormCollection collection)
        {
            CategoryBO objCategoryBO = new CategoryBO();
            HttpFileCollectionBase files = Request.Files;
            if (files.Count > 0)
            {
                HttpPostedFileBase file = files[0];
                string fname;
                fname = file.FileName;
                fname = Path.Combine(Server.MapPath("~/CategoryPicture/"), fname);
                var baseUrl = string.Format("{0}://{1}{2}", Request.Url.Scheme, Request.Url.Authority, Url.Content("~"));
                file.SaveAs(fname);
                objCategoryBO.Picture = baseUrl + "CategoryPicture/" + file.FileName;
            }
            else
            {
                objCategoryBO.Picture = "NoUpdate";
            }
            if (collection["AvailableForECom"] == null)
            {
                objCategoryBO.AvailableForECom = 0;
            }
            else if (collection["AvailableForECom"].ToString() == "on")
            {
                objCategoryBO.AvailableForECom = 1;
            }
            objCategoryBO.ParentCategoryId = Convert.ToInt32(collection["cmbParentCategory"]);
            objCategoryBO.ParentCategoryName = collection["txtParentCategory"];
            objCategoryBO.Code = collection["Code"];
            objCategoryBO.Name = collection["Name"];
            objCategoryBO.Description = collection["Description"];
            objCategoryBO.Id = Convert.ToInt32(collection["hdId"]);
            if (collection["Status"] == null)
            {
                objCategoryBO.Status = 0;
            }
            else if (collection["Status"].ToString() == "on")
            {
                objCategoryBO.Status = 1;
            }
            objCategoryBO.CreatedBy = Convert.ToInt32(Session["UserId"]); ;
            objCategoryBO.CreatedDate = System.DateTime.Now;
            objCategoryBO.ModifiedBy = Convert.ToInt32(Session["UserId"]); ;
            objCategoryBO.ModifiedDate = System.DateTime.Now;
            CategoryBL objCategoryBL = new CategoryBL();


            return Json(objCategoryBL.UpdateCategory(objCategoryBO), JsonRequestBehavior.AllowGet);

        }
        [EnableCors(origins: "*", headers: "*", methods: "*")]
        public ActionResult LoadCategoryForMobileApp()
        {
            CategoryBL objCategoryBL = new CategoryBL();
            return Json(objCategoryBL.LoadCategoryForMobileApp(), JsonRequestBehavior.AllowGet);
        }
    }
}